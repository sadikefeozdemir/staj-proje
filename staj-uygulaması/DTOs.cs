using System.ComponentModel.DataAnnotations;

namespace staj_uygulamasi
{
    public class CategoryDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public bool IsActive { get; set; }
    }

    public class CreateCategoryDto
    {
        [Required(ErrorMessage = "Kategori adı zorunludur.")]
        [StringLength(50, MinimumLength = 2, ErrorMessage = "Kategori adı 2 ile 50 karakter arasında olmalıdır.")]
        public string Name { get; set; } = string.Empty;

        public bool IsActive { get; set; } = true;
    }

    public class AnnouncementDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public bool IsActive { get; set; }
    }

    public class CreateAnnouncementDto
    {
        [Required(ErrorMessage = "Duyuru başlığı zorunludur.")]
        [StringLength(150, MinimumLength = 3, ErrorMessage = "Başlık 3 ile 150 karakter arasında olmalıdır.")]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "Duyuru içeriği zorunludur.")]
        [MinLength(10, ErrorMessage = "Duyuru içeriği en az 10 karakter olmalıdır.")]
        public string Content { get; set; } = string.Empty;

        public bool IsActive { get; set; } = true;
    }

    public class ContactMessageDto
    {
        public int Id { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Subject { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
    }

    public class CreateContactMessageDto
    {
        [Required(ErrorMessage = "Ad-Soyad alanı zorunludur.")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Ad-Soyad alanı 2-100 karakter arasında olmalıdır.")]
        public string FullName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email alanı zorunludur.")]
        [EmailAddress(ErrorMessage = "Geçerli bir email adresi giriniz.")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Konu alanı zorunludur.")]
        [MaxLength(150, ErrorMessage = "Konu en fazla 150 karakter olabilir.")]
        public string Subject { get; set; } = string.Empty;

        [Required(ErrorMessage = "Mesaj alanı zorunludur.")]
        [MinLength(10, ErrorMessage = "Mesaj alanı en az 10 karakter olmalıdır.")]
        [MaxLength(1000, ErrorMessage = "Mesaj alanı en fazla 1000 karakter olabilir.")]
        public string Message { get; set; } = string.Empty;
    }
}