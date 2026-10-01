using System;

namespace EtkinlikProjesi
{
    public class ContactMessage
    {
        public int Id { get; set; }

        private string _fullName = string.Empty;
        public string FullName
        {
            get => _fullName;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Ad Soyad boş bırakılamaz.");
                _fullName = value;
            }
        }

        private string _email = string.Empty;
        public string Email
        {
            get => _email;
            set
            {
                if (string.IsNullOrWhiteSpace(value) || !value.Contains("@"))
                    throw new ArgumentException("Geçerli bir e-posta adresi girmelisiniz.");
                _email = value;
            }
        }

        // İsteğe bağlı (Nullable) alan
        public string? Subject { get; set; }

        private string _message = string.Empty;
        public string Message
        {
            get => _message;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Mesaj içeriği boş bırakılamaz.");
                _message = value;
            }
        }

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public ContactMessage(int id)
        {
            Id = id;
        }
    }
}