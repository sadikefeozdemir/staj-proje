using System;

namespace EtkinlikProjesi
{
    public class Announcement
    {
        private string title = string.Empty;
        private string content = string.Empty;
        private DateTime publishDate;

        public string PriorityLevel { get; set; } = string.Empty;
        public int Id { get; private set; }

        public string Title
        {
            get { return title; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException("Duyuru başlığı boş bırakılamaz.");
                }
                if (value.Length < 5)
                {
                    throw new ArgumentException("Duyuru başlığı en az 5 karakter olmalıdır.");
                }
                
                if (value.Length > 100)
                {
                    throw new ArgumentException("Duyuru başlığı 100 karakterden uzun olamaz.");
                }
                title = value;
            }
        }

        public string Content
        {
            get { return content; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException("Duyuru içeriği boş bırakılamaz.");
                }
                if (value.Length < 10)
                {
                    throw new ArgumentException("Duyuru içeriği en az 10 karakter olmalıdır.");
                }
                content = value;
            }
        }

        public DateTime PublishDate
        {
            get { return publishDate; }
            set
            {
                if (value.Date < DateTime.Now.Date)
                {
                    throw new ArgumentException("Yayınlanma tarihi geçmiş bir tarih olamaz.");
                }
                publishDate = value;
            }
        }

        public bool IsActive { get; private set; }
        public bool IsDeleted { get; private set; }

        public Announcement(int id)
        {
            Id = id;
            PublishDate = DateTime.Now;
            IsActive = true;
            IsDeleted = false;
        }
    }
}