using System;

namespace SecureAIApp.Models
{
    public class Note
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty; // Will store ENCRYPTED text later
        public string RawContent { get; set; } = string.Empty; // Plaintext (used before encryption module)
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public string? ReminderTime { get; set; } = null; // Format: "yyyy-MM-dd HH:mm"
        public bool IsCompleted { get; set; } = false;
        public bool IsEncrypted { get; set; } = false;
    }
}
