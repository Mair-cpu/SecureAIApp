using System;
using SecureAIApp.Services;

namespace SecureAIApp
{
    class Program
    {
        static async Task Main(string[] args)
        {
            NotesService    notesService    = new NotesService();
            ReminderService reminderService = new ReminderService();
            AIService       aiService       = new AIService();

            // Start background reminder checker
            reminderService.StartScheduler();

            while (true)
            {
                ShowMenu();
                string choice = Console.ReadLine()?.Trim() ?? "";

                switch (choice)
                {
                    // ── FILE ENCRYPTION ──
                    case "1":
                        notesService.EncryptFileMenu();
                        break;
                    case "2":
                        notesService.DecryptFileMenu();
                        break;

                    // ── NOTES ──
                    case "3":
                        notesService.AddNote();
                        reminderService.ReloadNotes();
                        break;
                    case "4":
                        notesService.ViewNotes();
                        break;
                    case "5":
                        notesService.ViewDecryptedNote();
                        break;
                    case "6":
                        notesService.SearchNotes();
                        break;
                    case "7":
                        notesService.DeleteNote();
                        reminderService.ReloadNotes();
                        break;
                    case "8":
                        notesService.MarkComplete();
                        break;

                    // ── REMINDERS ──
                    case "9":
                        reminderService.SetReminder();
                        break;
                    case "10":
                        reminderService.ViewReminders();
                        break;
                    case "11":
                        reminderService.RemoveReminder();
                        break;

                    // ── AI FEATURES ──
                    case "12":
                        await aiService.GenerateNoteAsync();
                        notesService.ReloadNotes();
                        break;
                    case "13":
                        await aiService.SummarizeNoteAsync();
                        break;
                    case "14":
                        await aiService.SmartSearchAsync();
                        break;
                    case "15":
                        await aiService.EnhanceNoteAsync();
                        notesService.ReloadNotes();
                        break;
                    case "16":
                        aiService.SetApiKeyMenu();
                        break;

                    // ── EXIT ──
                    case "0":
                        reminderService.StopScheduler();
                        Console.ForegroundColor = ConsoleColor.Yellow;
                        Console.WriteLine("\nGoodbye! 👋");
                        Console.ResetColor();
                        return;

                    default:
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("❌ Invalid choice. Try again.");
                        Console.ResetColor();
                        break;
                }

                Console.WriteLine("\nPress Enter to continue...");
                Console.ReadLine();
            }
        }

        static void ShowMenu()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.WriteLine("╔══════════════════════════════════════╗");
            Console.WriteLine("║       🔐  AI SECURE SYSTEM  🔐       ║");
            Console.WriteLine("╠══════════════════════════════════════╣");
            Console.ResetColor();

            Console.ForegroundColor = ConsoleColor.DarkYellow;
            Console.WriteLine("║  ── FILE ENCRYPTION ──               ║");
            Console.ResetColor();
            Console.WriteLine("║  1.  🔐  Encrypt File                ║");
            Console.WriteLine("║  2.  🔓  Decrypt File                ║");

            Console.ForegroundColor = ConsoleColor.DarkYellow;
            Console.WriteLine("║  ── NOTES ──                         ║");
            Console.ResetColor();
            Console.WriteLine("║  3.  ➕  Add Note                    ║");
            Console.WriteLine("║  4.  📋  View All Notes              ║");
            Console.WriteLine("║  5.  🔓  View Decrypted Note         ║");
            Console.WriteLine("║  6.  🔍  Search Notes                ║");
            Console.WriteLine("║  7.  🗑️   Delete Note                 ║");
            Console.WriteLine("║  8.  ✅  Mark Note Complete          ║");

            Console.ForegroundColor = ConsoleColor.DarkYellow;
            Console.WriteLine("║  ── REMINDERS ──                     ║");
            Console.ResetColor();
            Console.WriteLine("║  9.  ⏰  Set Reminder                ║");
            Console.WriteLine("║  10. 📅  View Reminders              ║");
            Console.WriteLine("║  11. 🗑️   Remove Reminder             ║");

            Console.ForegroundColor = ConsoleColor.DarkYellow;
            Console.WriteLine("║  ── AI FEATURES 🤖 ──                ║");
            Console.ResetColor();
            Console.WriteLine("║  12. ✨  Generate Note (AI)          ║");
            Console.WriteLine("║  13. 📝  Summarize Note (AI)         ║");
            Console.WriteLine("║  14. 🔍  Smart Search (AI)           ║");
            Console.WriteLine("║  15. 🚀  Enhance Note (AI)           ║");
            Console.WriteLine("║  16. 🔑  Set API Key                 ║");

            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.WriteLine("╠══════════════════════════════════════╣");
            Console.ResetColor();
            Console.WriteLine("║  0.  🚪  Exit                        ║");
            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.WriteLine("╚══════════════════════════════════════╝");
            Console.ResetColor();
            Console.Write("\nYour choice: ");
        }
    }
}
