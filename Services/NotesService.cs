using System;
using System.Collections.Generic;
using System.Linq;
using SecureAIApp.Models;
using SecureAIApp.Helpers;

namespace SecureAIApp.Services
{
    public class NotesService
    {
        private List<Note>       _notes;
        private EncryptionService _encryption;

        public NotesService()
        {
            _notes      = FileHelper.LoadNotes();
            _encryption = new EncryptionService();
        }

        // ────────────────────────────────────────────────
        // ADD NOTE (with optional encryption)
        // ────────────────────────────────────────────────
        public void AddNote()
        {
            Console.WriteLine("\n─────────────────────────────");
            Console.WriteLine("        ➕  ADD NEW NOTE");
            Console.WriteLine("─────────────────────────────");

            Console.Write("Enter Title  : ");
            string title   = Console.ReadLine()?.Trim() ?? "Untitled";

            Console.Write("Enter Content: ");
            string content = Console.ReadLine()?.Trim() ?? "";

            Console.Write("Encrypt this note? (y/n): ");
            bool encrypt   = Console.ReadLine()?.Trim().ToLower() == "y";

            string storedContent = content;
            bool   isEncrypted   = false;

            if (encrypt)
            {
                string password = ReadPassword("Set encryption password: ");
                try
                {
                    storedContent = _encryption.EncryptNote(content, password);
                    isEncrypted   = true;
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine("🔒 Note content encrypted.");
                    Console.ResetColor();
                }
                catch (Exception ex)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine($"❌ Encryption failed: {ex.Message}");
                    Console.ResetColor();
                    return;
                }
            }

            int newId = _notes.Count > 0 ? _notes.Max(n => n.Id) + 1 : 1;

            Note note = new Note
            {
                Id          = newId,
                Title       = title,
                RawContent  = encrypt ? "[ENCRYPTED — enter password to view]" : content,
                Content     = storedContent,
                IsEncrypted = isEncrypted,
                CreatedAt   = DateTime.Now
            };

            _notes.Add(note);
            FileHelper.SaveNotes(_notes);

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"\n✅ Note #{newId} '{title}' saved successfully!");
            Console.ResetColor();
        }

        // ────────────────────────────────────────────────
        // VIEW ALL NOTES
        // ────────────────────────────────────────────────
        public void ViewNotes()
        {
            Console.WriteLine("\n─────────────────────────────");
            Console.WriteLine("        📋  ALL NOTES");
            Console.WriteLine("─────────────────────────────");

            if (_notes.Count == 0)
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("No notes found. Add one first!");
                Console.ResetColor();
                return;
            }

            foreach (Note note in _notes)
            {
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine($"\n[#{note.Id}] {note.Title}");
                Console.ResetColor();

                if (note.IsEncrypted)
                {
                    Console.WriteLine($"  Content   : 🔒 [Encrypted — use option 6 to decrypt & view]");
                }
                else
                {
                    Console.WriteLine($"  Content   : {note.Content}");
                }

                Console.WriteLine($"  Created   : {note.CreatedAt:yyyy-MM-dd HH:mm}");
                Console.WriteLine($"  Reminder  : {note.ReminderTime ?? "None"}");
                Console.WriteLine($"  Encrypted : {(note.IsEncrypted ? "🔒 Yes" : "🔓 No")}");
                Console.WriteLine($"  Completed : {(note.IsCompleted ? "✅ Yes" : "❌ No")}");
                Console.WriteLine("  ─────────────────────────");
            }
        }

        // ────────────────────────────────────────────────
        // VIEW + DECRYPT A SINGLE NOTE
        // ────────────────────────────────────────────────
        public void ViewDecryptedNote()
        {
            Console.WriteLine("\n─────────────────────────────");
            Console.WriteLine("   🔓  VIEW DECRYPTED NOTE");
            Console.WriteLine("─────────────────────────────");

            ViewNotes();
            if (_notes.Count == 0) return;

            Console.Write("\nEnter Note ID to decrypt: ");
            if (!int.TryParse(Console.ReadLine(), out int id))
            {
                Console.WriteLine("❌ Invalid ID.");
                return;
            }

            Note? note = _notes.FirstOrDefault(n => n.Id == id);
            if (note == null)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"❌ Note #{id} not found.");
                Console.ResetColor();
                return;
            }

            if (!note.IsEncrypted)
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine($"\n📄 Note is not encrypted:\n{note.Content}");
                Console.ResetColor();
                return;
            }

            string password = ReadPassword("Enter decryption password: ");

            try
            {
                string plain = _encryption.DecryptNote(note.Content, password);
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine($"\n🔓 Decrypted Content:\n{plain}");
                Console.ResetColor();
            }
            catch
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("❌ Wrong password or corrupted note.");
                Console.ResetColor();
            }
        }

        // ────────────────────────────────────────────────
        // ENCRYPT FILE MENU OPTION
        // ────────────────────────────────────────────────
        public void EncryptFileMenu()
        {
            Console.WriteLine("\n─────────────────────────────");
            Console.WriteLine("      🔐  ENCRYPT FILE");
            Console.WriteLine("─────────────────────────────");

            Console.Write("Enter full file path: ");
            string path = Console.ReadLine()?.Trim() ?? "";

            string password = ReadPassword("Enter encryption password: ");

            try
            {
                _encryption.EncryptFile(path, password);
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"❌ Error: {ex.Message}");
                Console.ResetColor();
            }
        }

        // ────────────────────────────────────────────────
        // DECRYPT FILE MENU OPTION
        // ────────────────────────────────────────────────
        public void DecryptFileMenu()
        {
            Console.WriteLine("\n─────────────────────────────");
            Console.WriteLine("      🔓  DECRYPT FILE");
            Console.WriteLine("─────────────────────────────");

            Console.Write("Enter full path to .enc file: ");
            string path = Console.ReadLine()?.Trim() ?? "";

            string password = ReadPassword("Enter decryption password: ");

            try
            {
                _encryption.DecryptFile(path, password);
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"❌ Error: {ex.Message}");
                Console.ResetColor();
            }
        }

        // ────────────────────────────────────────────────
        // DELETE NOTE
        // ────────────────────────────────────────────────
        public void DeleteNote()
        {
            Console.WriteLine("\n─────────────────────────────");
            Console.WriteLine("        🗑️  DELETE NOTE");
            Console.WriteLine("─────────────────────────────");

            ViewNotes();
            if (_notes.Count == 0) return;

            Console.Write("\nEnter Note ID to delete: ");
            if (!int.TryParse(Console.ReadLine(), out int id))
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("❌ Invalid ID.");
                Console.ResetColor();
                return;
            }

            Note? target = _notes.FirstOrDefault(n => n.Id == id);
            if (target == null)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"❌ Note #{id} not found.");
                Console.ResetColor();
                return;
            }

            _notes.Remove(target);
            FileHelper.SaveNotes(_notes);

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"✅ Note #{id} deleted.");
            Console.ResetColor();
        }

        // ────────────────────────────────────────────────
        // SEARCH NOTES
        // ────────────────────────────────────────────────
        public void SearchNotes()
        {
            Console.WriteLine("\n─────────────────────────────");
            Console.WriteLine("        🔍  SEARCH NOTES");
            Console.WriteLine("─────────────────────────────");

            Console.Write("Enter search keyword: ");
            string keyword = Console.ReadLine()?.Trim().ToLower() ?? "";

            if (string.IsNullOrEmpty(keyword))
            {
                Console.WriteLine("No keyword entered.");
                return;
            }

            List<Note> results = _notes
                .Where(n => n.Title.ToLower().Contains(keyword) ||
                            (!n.IsEncrypted && n.Content.ToLower().Contains(keyword)))
                .ToList();

            if (results.Count == 0)
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("No matching notes found.");
                Console.ResetColor();
                return;
            }

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"\nFound {results.Count} result(s):\n");
            Console.ResetColor();

            foreach (Note note in results)
            {
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine($"[#{note.Id}] {note.Title}");
                Console.ResetColor();
                Console.WriteLine($"  {(note.IsEncrypted ? "🔒 [Encrypted]" : note.Content)}");
                Console.WriteLine("  ─────────────────────────");
            }
        }

        // ────────────────────────────────────────────────
        // MARK COMPLETE
        // ────────────────────────────────────────────────
        public void MarkComplete()
        {
            Console.Write("\nEnter Note ID to mark complete: ");
            if (!int.TryParse(Console.ReadLine(), out int id)) return;

            Note? note = _notes.FirstOrDefault(n => n.Id == id);
            if (note == null)
            {
                Console.WriteLine("❌ Note not found.");
                return;
            }

            note.IsCompleted = true;
            FileHelper.SaveNotes(_notes);

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"✅ Note #{id} marked as complete!");
            Console.ResetColor();
        }

        // ────────────────────────────────────────────────
        // EXPOSE notes for other services
        // ────────────────────────────────────────────────
        public List<Note> GetAllNotes() => _notes;
        public void ReloadNotes()       => _notes = FileHelper.LoadNotes();

        // ────────────────────────────────────────────────
        // PASSWORD HELPER (masks input with *)
        // ────────────────────────────────────────────────
        public static string ReadPassword(string prompt)
        {
            Console.Write(prompt);
            string password = "";
            ConsoleKeyInfo key;

            do
            {
                key = Console.ReadKey(intercept: true);
                if (key.Key == ConsoleKey.Backspace && password.Length > 0)
                {
                    password = password[..^1];
                    Console.Write("\b \b");
                }
                else if (key.Key != ConsoleKey.Enter &&
                         key.Key != ConsoleKey.Backspace)
                {
                    password += key.KeyChar;
                    Console.Write("*");
                }
            } while (key.Key != ConsoleKey.Enter);

            Console.WriteLine();
            return password;
        }
    }
}
