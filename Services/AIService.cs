using System;
using System.IO;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Collections.Generic;
using System.Linq;
using SecureAIApp.Models;
using SecureAIApp.Helpers;

namespace SecureAIApp.Services
{
    public class AIService
    {
        // ────────────────────────────────────────────────
        // CONFIGURATION — GROQ API
        // ────────────────────────────────────────────────
        private readonly HttpClient _httpClient;
        private string _apiKey = string.Empty;

        private const string ApiUrl  = "https://api.groq.com/openai/v1/chat/completions";
        private const string Model   = "llama-3.3-70b-versatile";
        private const string KeyFile = "ai_key.txt";

        public AIService()
        {
            _httpClient         = new HttpClient();
            _httpClient.Timeout = TimeSpan.FromSeconds(30);
            LoadApiKey();
        }

        // ────────────────────────────────────────────────
        // API KEY MANAGEMENT
        // ────────────────────────────────────────────────

        private void LoadApiKey()
        {
            string keyPath = Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory, KeyFile);

            if (File.Exists(keyPath))
                _apiKey = File.ReadAllText(keyPath).Trim();
        }

        public void SetApiKeyMenu()
        {
            Console.WriteLine("\n─────────────────────────────");
            Console.WriteLine("    🔑  SET GROQ API KEY");
            Console.WriteLine("─────────────────────────────");
            Console.WriteLine("Get FREE key: https://console.groq.com");
            Console.WriteLine();

            if (!string.IsNullOrEmpty(_apiKey))
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine($"Current key: {_apiKey[..8]}************************");
                Console.ResetColor();
                Console.Write("Replace it? (y/n): ");
                if (Console.ReadLine()?.Trim().ToLower() != "y") return;
            }

            Console.Write("Enter Groq API Key (gsk_...): ");
            string key = Console.ReadLine()?.Trim() ?? "";

            if (string.IsNullOrEmpty(key))
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("❌ API key cannot be empty.");
                Console.ResetColor();
                return;
            }

            string keyPath = Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory, KeyFile);

            File.WriteAllText(keyPath, key);
            _apiKey = key;

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("✅ Groq API Key saved successfully!");
            Console.ResetColor();
        }

        private bool IsApiKeySet()
        {
            if (string.IsNullOrEmpty(_apiKey))
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("❌ Groq API key not set!");
                Console.WriteLine("   Use option 16 to set your API key first.");
                Console.ResetColor();
                return false;
            }
            return true;
        }

        // ────────────────────────────────────────────────
        // CORE GROQ API CALL
        // ────────────────────────────────────────────────

        private async Task<string> CallGroq(string systemPrompt, string userMessage)
        {
            _httpClient.DefaultRequestHeaders.Clear();
            _httpClient.DefaultRequestHeaders.Add(
                "Authorization", $"Bearer {_apiKey}");

            var requestBody = new
            {
                model    = Model,
                messages = new[]
                {
                    new { role = "system", content = systemPrompt },
                    new { role = "user",   content = userMessage  }
                },
                max_tokens  = 500,
                temperature = 0.7
            };

            string json     = JsonSerializer.Serialize(requestBody);
            var    content  = new StringContent(
                                  json, Encoding.UTF8, "application/json");

            HttpResponseMessage response =
                await _httpClient.PostAsync(ApiUrl, content);

            string responseBody = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
                throw new Exception(
                    $"API Error {response.StatusCode}: {responseBody}");

            using JsonDocument doc = JsonDocument.Parse(responseBody);
            return doc.RootElement
                      .GetProperty("choices")[0]
                      .GetProperty("message")
                      .GetProperty("content")
                      .GetString() ?? "No response received.";
        }

        // ────────────────────────────────────────────────
        // FEATURE 1: GENERATE NOTE
        // ────────────────────────────────────────────────

        public async Task GenerateNoteAsync()
        {
            Console.WriteLine("\n─────────────────────────────");
            Console.WriteLine("    🤖  AI NOTE GENERATOR");
            Console.WriteLine("─────────────────────────────");

            if (!IsApiKeySet()) return;

            Console.Write("Enter topic for note generation: ");
            string topic = Console.ReadLine()?.Trim() ?? "";

            if (string.IsNullOrEmpty(topic))
            {
                Console.WriteLine("❌ Topic cannot be empty.");
                return;
            }

            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine("\n⏳ Generating note with Groq AI...");
            Console.ResetColor();

            try
            {
                string system    = "You are a helpful assistant that generates clear, " +
                                   "concise, well-structured notes under 200 words.";
                string generated = await CallGroq(system,
                    $"Generate a detailed note about: {topic}");

                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("\n─── Generated Note ───────────────");
                Console.ResetColor();
                Console.WriteLine(generated);
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("──────────────────────────────────");
                Console.ResetColor();

                Console.Write("\nSave this note? (y/n): ");
                if (Console.ReadLine()?.Trim().ToLower() != "y") return;

                Console.Write("Enter title for this note: ");
                string title = Console.ReadLine()?.Trim() ?? topic;

                Console.Write("Encrypt this note? (y/n): ");
                bool encrypt = Console.ReadLine()?.Trim().ToLower() == "y";

                List<Note> notes = FileHelper.LoadNotes();
                int        newId = notes.Count > 0
                                   ? notes.Max(n => n.Id) + 1 : 1;

                string storedContent = generated;
                bool   isEncrypted   = false;

                if (encrypt)
                {
                    string password = NotesService.ReadPassword(
                        "Set encryption password: ");
                    var enc       = new EncryptionService();
                    storedContent = enc.EncryptNote(generated, password);
                    isEncrypted   = true;
                }

                notes.Add(new Note
                {
                    Id          = newId,
                    Title       = title,
                    Content     = storedContent,
                    RawContent  = encrypt ? "[ENCRYPTED]" : generated,
                    IsEncrypted = isEncrypted,
                    CreatedAt   = DateTime.Now
                });

                FileHelper.SaveNotes(notes);

                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine($"✅ AI Note #{newId} '{title}' saved!");
                Console.ResetColor();
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"❌ AI Error: {ex.Message}");
                Console.ResetColor();
            }
        }

        // ────────────────────────────────────────────────
        // FEATURE 2: SUMMARIZE NOTE
        // ────────────────────────────────────────────────

        public async Task SummarizeNoteAsync()
        {
            Console.WriteLine("\n─────────────────────────────");
            Console.WriteLine("    🤖  AI NOTE SUMMARIZER");
            Console.WriteLine("─────────────────────────────");

            if (!IsApiKeySet()) return;

            List<Note> notes    = FileHelper.LoadNotes();
            var        available = notes.Where(n => !n.IsEncrypted).ToList();

            if (available.Count == 0)
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("No unencrypted notes found.");
                Console.ResetColor();
                return;
            }

            Console.WriteLine("\nAvailable Notes:");
            foreach (Note n in available)
            {
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.Write($"  [#{n.Id}] {n.Title}");
                Console.ResetColor();
                int    len     = Math.Min(40, n.Content.Length);
                string preview = n.Content[..len];
                Console.WriteLine($" — {preview}...");
            }

            Console.Write("\nEnter Note ID to summarize: ");
            if (!int.TryParse(Console.ReadLine(), out int id))
            {
                Console.WriteLine("❌ Invalid ID.");
                return;
            }

            Note? note = available.FirstOrDefault(n => n.Id == id);
            if (note == null)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"❌ Note #{id} not found.");
                Console.ResetColor();
                return;
            }

            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine("\n⏳ Summarizing with Groq AI...");
            Console.ResetColor();

            try
            {
                string system  = "You are an expert summarizer. " +
                                 "Summarize in 2-3 sentences maximum.";
                string summary = await CallGroq(system,
                    $"Summarize:\nTitle: {note.Title}\n\n{note.Content}");

                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("\n─── AI Summary ────────────────────");
                Console.ResetColor();
                Console.WriteLine(summary);
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("───────────────────────────────────");
                Console.ResetColor();
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"❌ AI Error: {ex.Message}");
                Console.ResetColor();
            }
        }

        // ────────────────────────────────────────────────
        // FEATURE 3: SMART SEARCH
        // ────────────────────────────────────────────────

        public async Task SmartSearchAsync()
        {
            Console.WriteLine("\n─────────────────────────────");
            Console.WriteLine("    🤖  AI SMART SEARCH");
            Console.WriteLine("─────────────────────────────");

            if (!IsApiKeySet()) return;

            List<Note> notes       = FileHelper.LoadNotes();
            var        unencrypted = notes.Where(n => !n.IsEncrypted).ToList();

            if (unencrypted.Count == 0)
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("No searchable notes found.");
                Console.ResetColor();
                return;
            }

            Console.Write("What are you looking for? ");
            string query = Console.ReadLine()?.Trim() ?? "";
            if (string.IsNullOrEmpty(query)) return;

            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine("\n⏳ Groq AI is searching your notes...");
            Console.ResetColor();

            var sb = new StringBuilder();
            foreach (Note n in unencrypted)
            {
                sb.AppendLine($"Note #{n.Id} — Title: {n.Title}");
                sb.AppendLine($"Content: {n.Content}");
                sb.AppendLine();
            }

            try
            {
                string system = "You are a smart search assistant. " +
                                "Find the most relevant notes for the query " +
                                "and explain why briefly.";
                string result = await CallGroq(system,
                    $"Search Query: {query}\n\nNotes:\n{sb}");

                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("\n─── AI Search Results ─────────────");
                Console.ResetColor();
                Console.WriteLine(result);
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("───────────────────────────────────");
                Console.ResetColor();
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"❌ AI Error: {ex.Message}");
                Console.ResetColor();
            }
        }

        // ────────────────────────────────────────────────
        // FEATURE 4: ENHANCE NOTE
        // ────────────────────────────────────────────────

        public async Task EnhanceNoteAsync()
        {
            Console.WriteLine("\n─────────────────────────────");
            Console.WriteLine("    🤖  AI NOTE ENHANCER");
            Console.WriteLine("─────────────────────────────");

            if (!IsApiKeySet()) return;

            List<Note> notes       = FileHelper.LoadNotes();
            var        unencrypted = notes.Where(n => !n.IsEncrypted).ToList();

            if (unencrypted.Count == 0)
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("No unencrypted notes to enhance.");
                Console.ResetColor();
                return;
            }

            Console.WriteLine("\nAvailable Notes:");
            foreach (Note n in unencrypted)
            {
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine($"  [#{n.Id}] {n.Title}");
                Console.ResetColor();
            }

            Console.Write("\nEnter Note ID to enhance: ");
            if (!int.TryParse(Console.ReadLine(), out int id)) return;

            Note? note = unencrypted.FirstOrDefault(n => n.Id == id);
            if (note == null)
            {
                Console.WriteLine("❌ Note not found.");
                return;
            }

            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine("\n⏳ Groq AI is enhancing your note...");
            Console.ResetColor();

            try
            {
                string system   = "You are a professional writing assistant. " +
                                  "Enhance the note for clarity and detail. " +
                                  "Keep it under 300 words.";
                string enhanced = await CallGroq(system,
                    $"Enhance:\nTitle: {note.Title}\n\n{note.Content}");

                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("\n─── Enhanced Note ─────────────────");
                Console.ResetColor();
                Console.WriteLine(enhanced);
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("───────────────────────────────────");
                Console.ResetColor();

                Console.Write("\nReplace original with enhanced version? (y/n): ");
                if (Console.ReadLine()?.Trim().ToLower() != "y") return;

                Note? original = notes.FirstOrDefault(n => n.Id == id);
                if (original != null)
                {
                    original.Content    = enhanced;
                    original.RawContent = enhanced;
                    FileHelper.SaveNotes(notes);

                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine($"✅ Note #{id} updated with AI enhancement!");
                    Console.ResetColor();
                }
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"❌ AI Error: {ex.Message}");
                Console.ResetColor();
            }
        }
    }
}