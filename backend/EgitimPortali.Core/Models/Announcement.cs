using System;

namespace EgitimPortali.Core.Models
{
    public class Announcement
    {
        public int Id { get; set; }

        public int CategoryId { get; set; }

        public string Title { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public bool IsActive { get; set; }

        public bool IsDeleted { get; set; }
    }
}