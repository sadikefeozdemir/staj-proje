using System;

namespace staj_uygulamasi
{
    public class ContactMessage
    {
        public int Id { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string? Subject { get; set; } // Nullable referans tipi
        public string Message { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public ContactMessage() { }

        public ContactMessage(int id, string fullName, string email, string message, string? subject = null)
        {
            if (string.IsNullOrWhiteSpace(fullName))
                throw new ArgumentException("Ad Soyad alanı boş bırakılamaz.");

            if (string.IsNullOrWhiteSpace(email) || !email.Contains('@'))
                throw new ArgumentException("Geçerli bir e-posta adresi giriniz.");

            if (string.IsNullOrWhiteSpace(message))
                throw new ArgumentException("Mesaj içeriği boş bırakılamaz.");

            Id = id;
            FullName = fullName.Trim();
            Email = email.Trim();
            Message = message.Trim();
            Subject = string.IsNullOrWhiteSpace(subject) ? null : subject.Trim();
            CreatedAt = DateTime.Now;
        }
    }
}