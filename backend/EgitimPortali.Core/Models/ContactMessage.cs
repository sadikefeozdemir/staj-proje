using System;

namespace EgitimPortali.Core.Models
{
    public class ContactMessage
    {
        public int Id { get; set; }
        public string SenderName { get; set; } = string.Empty;
        public string SenderEmail { get; set; } = string.Empty;
        public string Subject { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public bool IsRead { get; set; }

        public bool IsDeleted { get; set; }
    }
}