using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using SecureAIApp.Models;
using SecureAIApp.Helpers;

namespace SecureAIApp.Services
{
    public class ReminderService
    {
        private List<Note> _notes;
        private Timer?     _timer;
        private bool       _isRunning = false;

        // Format used for reminder times
        public const string TimeFormat = "yyyy-MM-dd HH:mm";

        public ReminderService()
        {
            _notes = FileHelper.LoadNotes();
        }

        // ────────────────────────────────────────────────
        // START BACKGROUND SCHEDULER
        // ────────────────────────────────────────────────

        /// <summary>
        /// Starts background timer — checks reminders every 60 seconds.
        /// </summary>
        public void StartScheduler()
        {
            if (_isRunning) return;

            _isRunning = true;

            // Check immediately on start, then every 60 seconds
            _timer = new Timer(
                callback: _ => CheckReminders(),
                state:    null,
                dueTime:  TimeSpan.Zero,
                period:   TimeSpan.FromSeconds(60)
            );

            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine("⏰ Reminder scheduler started (checking every 60s)");
            Console.ResetColor();
        }

        /// <summary>
        /// Stops the background scheduler cleanly.
        /// </summary>
        public void StopScheduler()
        {
            _timer?.Dispose();
            _isRunning = false;
        }

        // ────────────────────────────────────────────────
        // CHECK REMINDERS (called by timer)
        // ────────────────────────────────────────────────

        private void CheckReminders()
        {
            // Reload fresh from file each check
            _notes = FileHelper.LoadNotes();

            string nowStr = DateTime.Now.ToString(TimeFormat);

            List<Note> due = _notes
                .Where(n =>
                    !n.IsCompleted &&
                    !string.IsNullOrEmpty(n.ReminderTime) &&
                    n.ReminderTime == nowStr)
                .ToList();

            foreach (Note note in due)
            {
                TriggerAlert(note);
            }
        }

        // ────────────────────────────────────────────────
        // TRIGGER ALERT
        // ────────────────────────────────────────────────

        private void TriggerAlert(Note note)
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("\n");
            Console.WriteLine("╔══════════════════════════════════════╗");
            Console.WriteLine("║        🔔  REMINDER ALERT!  🔔       ║");
            Console.WriteLine("╠══════════════════════════════════════╣");
            Console.WriteLine($"║  Note  : {note.Title.PadRight(29)}║");
            Console.WriteLine($"║  Time  : {note.ReminderTime!.PadRight(29)}║");
            Console.WriteLine("╚══════════════════════════════════════╝");
            Console.ResetColor();

            // Beep sound (terminal bell)
            for (int i = 0; i < 3; i++)
            {
                Console.Write("\a");
                Thread.Sleep(500);
            }
        }

        // ────────────────────────────────────────────────
        // SET REMINDER (menu option)
        // ────────────────────────────────────────────────

        public void SetReminder()
        {
            Console.WriteLine("\n─────────────────────────────");
            Console.WriteLine("      ⏰  SET REMINDER");
            Console.WriteLine("─────────────────────────────");

            // Show all notes
            if (_notes.Count == 0)
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("No notes found. Add a note first!");
                Console.ResetColor();
                return;
            }

            Console.WriteLine("\nYour Notes:");
            foreach (Note n in _notes)
            {
                string reminderStatus = string.IsNullOrEmpty(n.ReminderTime)
                    ? "No reminder"
                    : $"⏰ {n.ReminderTime}";

                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.Write($"  [#{n.Id}] {n.Title}");
                Console.ResetColor();
                Console.WriteLine($"  — {reminderStatus}");
            }

            // Select note
            Console.Write("\nEnter Note ID to set reminder: ");
            if (!int.TryParse(Console.ReadLine(), out int id))
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("❌ Invalid ID.");
                Console.ResetColor();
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

            // Get reminder date
            Console.WriteLine("\nEnter reminder date and time:");
            Console.Write("  Date (yyyy-MM-dd) : ");
            string date = Console.ReadLine()?.Trim() ?? "";

            Console.Write("  Time (HH:mm)      : ");
            string time = Console.ReadLine()?.Trim() ?? "";

            string reminderStr = $"{date} {time}";

            // Validate format
            if (!DateTime.TryParseExact(
                    reminderStr,
                    TimeFormat,
                    null,
                    System.Globalization.DateTimeStyles.None,
                    out DateTime reminderDt))
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("❌ Invalid date/time format.");
                Console.WriteLine($"   Use: yyyy-MM-dd HH:mm (e.g. {DateTime.Now.AddHours(1):yyyy-MM-dd HH:mm})");
                Console.ResetColor();
                return;
            }

            if (reminderDt <= DateTime.Now)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("❌ Reminder time must be in the future.");
                Console.ResetColor();
                return;
            }

            // Save reminder
            note.ReminderTime = reminderStr;
            FileHelper.SaveNotes(_notes);

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"\n✅ Reminder set for Note #{id} '{note.Title}'");
            Console.WriteLine($"   Will alert at: {reminderStr}");
            Console.ResetColor();
        }

        // ────────────────────────────────────────────────
        // VIEW ALL REMINDERS
        // ────────────────────────────────────────────────

        public void ViewReminders()
        {
            _notes = FileHelper.LoadNotes();

            Console.WriteLine("\n─────────────────────────────");
            Console.WriteLine("      📅  ALL REMINDERS");
            Console.WriteLine("─────────────────────────────");

            List<Note> withReminders = _notes
                .Where(n => !string.IsNullOrEmpty(n.ReminderTime))
                .OrderBy(n => n.ReminderTime)
                .ToList();

            if (withReminders.Count == 0)
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("No reminders set. Use option 9 to add one!");
                Console.ResetColor();
                return;
            }

            foreach (Note note in withReminders)
            {
                bool isPast = DateTime.TryParseExact(
                    note.ReminderTime!,
                    TimeFormat,
                    null,
                    System.Globalization.DateTimeStyles.None,
                    out DateTime rt) && rt < DateTime.Now;

                Console.ForegroundColor = isPast ? ConsoleColor.DarkGray : ConsoleColor.Cyan;
                Console.WriteLine($"\n  [#{note.Id}] {note.Title}");
                Console.ResetColor();
                Console.WriteLine($"    ⏰ Time     : {note.ReminderTime}");
                Console.WriteLine($"    📌 Status   : {(note.IsCompleted ? "✅ Completed" : isPast ? "⌛ Passed" : "🔔 Pending")}");
                Console.WriteLine("    ─────────────────────────");
            }
        }

        // ────────────────────────────────────────────────
        // REMOVE REMINDER FROM A NOTE
        // ────────────────────────────────────────────────

        public void RemoveReminder()
        {
            Console.WriteLine("\n─────────────────────────────");
            Console.WriteLine("    🗑️  REMOVE REMINDER");
            Console.WriteLine("─────────────────────────────");

            ViewReminders();

            List<Note> withReminders = _notes
                .Where(n => !string.IsNullOrEmpty(n.ReminderTime))
                .ToList();

            if (withReminders.Count == 0) return;

            Console.Write("\nEnter Note ID to remove reminder: ");
            if (!int.TryParse(Console.ReadLine(), out int id)) return;

            Note? note = _notes.FirstOrDefault(n => n.Id == id);
            if (note == null || string.IsNullOrEmpty(note.ReminderTime))
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("❌ No reminder found for this note.");
                Console.ResetColor();
                return;
            }

            note.ReminderTime = null;
            FileHelper.SaveNotes(_notes);

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"✅ Reminder removed from Note #{id}.");
            Console.ResetColor();
        }

        // ────────────────────────────────────────────────
        // RELOAD notes from file
        // ────────────────────────────────────────────────
        public void ReloadNotes() => _notes = FileHelper.LoadNotes();
    }
}