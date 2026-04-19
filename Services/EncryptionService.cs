using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;

namespace SecureAIApp.Services
{
    public class EncryptionService
    {
        // ────────────────────────────────────────────────
        // CONSTANTS
        // ────────────────────────────────────────────────
        private const int KeySize    = 256;   // AES-256
        private const int BlockSize  = 128;   // AES block
        private const int Iterations = 100_000; // PBKDF2 iterations
        private const int SaltSize   = 16;    // bytes
        private const int IVSize     = 16;    // bytes

        // ────────────────────────────────────────────────
        // STRING ENCRYPTION (for Notes content)
        // ────────────────────────────────────────────────

        /// <summary>
        /// Encrypts a plain text string using AES-256-CBC + PBKDF2.
        /// Returns Base64-encoded string: [salt(16)][iv(16)][ciphertext]
        /// </summary>
        public string EncryptString(string plainText, string password)
        {
            if (string.IsNullOrEmpty(plainText))
                throw new ArgumentException("Plain text cannot be empty.");
            if (string.IsNullOrEmpty(password))
                throw new ArgumentException("Password cannot be empty.");

            byte[] salt = GenerateRandomBytes(SaltSize);
            byte[] iv   = GenerateRandomBytes(IVSize);
            byte[] key  = DeriveKey(password, salt);

            byte[] plainBytes   = Encoding.UTF8.GetBytes(plainText);
            byte[] cipherBytes  = AesEncrypt(plainBytes, key, iv);

            // Combine: salt + iv + ciphertext
            byte[] combined = new byte[SaltSize + IVSize + cipherBytes.Length];
            Buffer.BlockCopy(salt,        0, combined, 0,                  SaltSize);
            Buffer.BlockCopy(iv,          0, combined, SaltSize,           IVSize);
            Buffer.BlockCopy(cipherBytes, 0, combined, SaltSize + IVSize,  cipherBytes.Length);

            return Convert.ToBase64String(combined);
        }

        /// <summary>
        /// Decrypts a Base64-encoded AES-256 string back to plain text.
        /// </summary>
        public string DecryptString(string cipherBase64, string password)
        {
            if (string.IsNullOrEmpty(cipherBase64))
                throw new ArgumentException("Cipher text cannot be empty.");
            if (string.IsNullOrEmpty(password))
                throw new ArgumentException("Password cannot be empty.");

            byte[] combined = Convert.FromBase64String(cipherBase64);

            if (combined.Length < SaltSize + IVSize)
                throw new CryptographicException("Invalid encrypted data format.");

            byte[] salt        = new byte[SaltSize];
            byte[] iv          = new byte[IVSize];
            byte[] cipherBytes = new byte[combined.Length - SaltSize - IVSize];

            Buffer.BlockCopy(combined, 0,                  salt,        0, SaltSize);
            Buffer.BlockCopy(combined, SaltSize,           iv,          0, IVSize);
            Buffer.BlockCopy(combined, SaltSize + IVSize,  cipherBytes, 0, cipherBytes.Length);

            byte[] key         = DeriveKey(password, salt);
            byte[] plainBytes  = AesDecrypt(cipherBytes, key, iv);

            return Encoding.UTF8.GetString(plainBytes);
        }

        // ────────────────────────────────────────────────
        // FILE ENCRYPTION (for Encrypt File / Decrypt File menu options)
        // ────────────────────────────────────────────────

        /// <summary>
        /// Encrypts a file. Output saved as [originalName].enc
        /// </summary>
        public void EncryptFile(string inputPath, string password)
        {
            ValidateFilePath(inputPath);

            byte[] plainBytes  = File.ReadAllBytes(inputPath);
            byte[] salt        = GenerateRandomBytes(SaltSize);
            byte[] iv          = GenerateRandomBytes(IVSize);
            byte[] key         = DeriveKey(password, salt);
            byte[] cipherBytes = AesEncrypt(plainBytes, key, iv);

            // Store original filename length + name so decrypt can restore it
            byte[] originalNameBytes = Encoding.UTF8.GetBytes(
                                          Path.GetFileName(inputPath));
            byte[] nameLenBytes      = BitConverter.GetBytes(
                                          originalNameBytes.Length); // 4 bytes

            string outputPath = inputPath + ".enc";

            using FileStream fs = new FileStream(outputPath, FileMode.Create);
            fs.Write(salt,              0, SaltSize);
            fs.Write(iv,                0, IVSize);
            fs.Write(nameLenBytes,      0, 4);
            fs.Write(originalNameBytes, 0, originalNameBytes.Length);
            fs.Write(cipherBytes,       0, cipherBytes.Length);

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"\n✅ File encrypted successfully!");
            Console.WriteLine($"   Output: {outputPath}");
            Console.ResetColor();
        }

        /// <summary>
        /// Decrypts a .enc file and restores the original file.
        /// </summary>
        public void DecryptFile(string encPath, string password)
        {
            ValidateFilePath(encPath);

            if (!encPath.EndsWith(".enc", StringComparison.OrdinalIgnoreCase))
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("❌ File must have .enc extension.");
                Console.ResetColor();
                return;
            }

            using FileStream fs = new FileStream(encPath, FileMode.Open);

            byte[] salt       = ReadBytes(fs, SaltSize);
            byte[] iv         = ReadBytes(fs, IVSize);
            byte[] nameLenBuf = ReadBytes(fs, 4);
            int    nameLen    = BitConverter.ToInt32(nameLenBuf, 0);
            byte[] nameBuf    = ReadBytes(fs, nameLen);
            string origName   = Encoding.UTF8.GetString(nameBuf);

            byte[] cipherBytes = ReadRemainingBytes(fs);

            byte[] key        = DeriveKey(password, salt);
            byte[] plainBytes;

            try
            {
                plainBytes = AesDecrypt(cipherBytes, key, iv);
            }
            catch (CryptographicException)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("❌ Decryption failed. Wrong password or corrupted file.");
                Console.ResetColor();
                return;
            }

            string outputDir  = Path.GetDirectoryName(encPath) ?? ".";
            string outputPath = Path.Combine(outputDir, "decrypted_" + origName);

            File.WriteAllBytes(outputPath, plainBytes);

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"\n✅ File decrypted successfully!");
            Console.WriteLine($"   Output: {outputPath}");
            Console.ResetColor();
        }

        // ────────────────────────────────────────────────
        // NOTE ENCRYPTION HELPERS (called by NotesService)
        // ────────────────────────────────────────────────

        public string EncryptNote(string content, string password)
            => EncryptString(content, password);

        public string DecryptNote(string encryptedContent, string password)
            => DecryptString(encryptedContent, password);

        // ────────────────────────────────────────────────
        // PRIVATE HELPERS
        // ────────────────────────────────────────────────

        private byte[] DeriveKey(string password, byte[] salt)
        {
            using var pbkdf2 = new Rfc2898DeriveBytes(
                password,
                salt,
                Iterations,
                HashAlgorithmName.SHA256);

            return pbkdf2.GetBytes(KeySize / 8); // 32 bytes
        }

        private byte[] AesEncrypt(byte[] data, byte[] key, byte[] iv)
        {
            using Aes aes        = Aes.Create();
            aes.KeySize          = KeySize;
            aes.BlockSize        = BlockSize;
            aes.Mode             = CipherMode.CBC;
            aes.Padding          = PaddingMode.PKCS7;
            aes.Key              = key;
            aes.IV               = iv;

            using var ms         = new MemoryStream();
            using var cs         = new CryptoStream(ms,
                                       aes.CreateEncryptor(),
                                       CryptoStreamMode.Write);
            cs.Write(data, 0, data.Length);
            cs.FlushFinalBlock();
            return ms.ToArray();
        }

        private byte[] AesDecrypt(byte[] data, byte[] key, byte[] iv)
        {
            using Aes aes        = Aes.Create();
            aes.KeySize          = KeySize;
            aes.BlockSize        = BlockSize;
            aes.Mode             = CipherMode.CBC;
            aes.Padding          = PaddingMode.PKCS7;
            aes.Key              = key;
            aes.IV               = iv;

            using var ms         = new MemoryStream();
            using var cs         = new CryptoStream(ms,
                                       aes.CreateDecryptor(),
                                       CryptoStreamMode.Write);
            cs.Write(data, 0, data.Length);
            cs.FlushFinalBlock();
            return ms.ToArray();
        }

        private static byte[] GenerateRandomBytes(int size)
        {
            byte[] bytes = new byte[size];
            RandomNumberGenerator.Fill(bytes);
            return bytes;
        }

        private static byte[] ReadBytes(Stream stream, int count)
        {
            byte[] buf   = new byte[count];
            int    read  = stream.Read(buf, 0, count);
            if (read != count)
                throw new IOException($"Expected {count} bytes, got {read}.");
            return buf;
        }

        private static byte[] ReadRemainingBytes(Stream stream)
        {
            using var ms = new MemoryStream();
            stream.CopyTo(ms);
            return ms.ToArray();
        }

        private static void ValidateFilePath(string path)
        {
            if (string.IsNullOrWhiteSpace(path))
                throw new ArgumentException("File path cannot be empty.");
            if (!File.Exists(path))
                throw new FileNotFoundException($"File not found: {path}");
        }
    }
}