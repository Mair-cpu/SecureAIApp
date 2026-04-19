using System;
using System.IO;
using System.Collections.Generic;
using Newtonsoft.Json;
using SecureAIApp.Models;

namespace SecureAIApp.Helpers
{
    public static class FileHelper
    {
        // ─── Path resolves to SecureAIApp/Storage/notes.json ───
        private static readonly string StoragePath = Path.Combine(
            AppDomain.CurrentDomain.BaseDirectory,
            "Storage",
            "notes.json"
        );

        /// <summary>
        /// Reads all notes from notes.json. Returns empty list if file missing or corrupt.
        /// </summary>
        public static List<Note> LoadNotes()
        {
            try
            {
                // Ensure Storage folder exists at runtime output location
                string? dir = Path.GetDirectoryName(StoragePath);
                if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir))
                    Directory.CreateDirectory(dir);

                if (!File.Exists(StoragePath))
                {
                    File.WriteAllText(StoragePath, "[]");
                    return new List<Note>();
                }

                string json = File.ReadAllText(StoragePath);

                if (string.IsNullOrWhiteSpace(json))
                    return new List<Note>();

                return JsonConvert.DeserializeObject<List<Note>>(json)
                       ?? new List<Note>();
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"[FileHelper] Error loading notes: {ex.Message}");
                Console.ResetColor();
                return new List<Note>();
            }
        }

        /// <summary>
        /// Saves the full notes list back to notes.json (pretty-printed).
        /// </summary>
        public static void SaveNotes(List<Note> notes)
        {
            try
            {
                string? dir = Path.GetDirectoryName(StoragePath);
                if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir))
                    Directory.CreateDirectory(dir);

                string json = JsonConvert.SerializeObject(notes, Formatting.Indented);
                File.WriteAllText(StoragePath, json);
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"[FileHelper] Error saving notes: {ex.Message}");
                Console.ResetColor();
            }
        }

        /// <summary>
        /// Returns the absolute path of notes.json (useful for debug).
        /// </summary>
        public static string GetStoragePath() => StoragePath;
    }
}
