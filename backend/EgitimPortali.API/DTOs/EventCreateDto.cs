using System;
using System.ComponentModel.DataAnnotations;

namespace EgitimPortali.API.DTOs
{
    public class EventCreateDto
    {
        [Required(ErrorMessage = "Etkinlik başlığı zorunludur.")]
        [StringLength(100, MinimumLength = 3, ErrorMessage = "Başlık 3 ile 100 karakter arasında olmalıdır.")]
        public string Title { get; set; }

        [Required(ErrorMessage = "URL için kullanılacak Slug alanı zorunludur.")]
        public string Slug { get; set; }

        [Required(ErrorMessage = "Açıklama alanı zorunludur.")]
        [MaxLength(500, ErrorMessage = "Açıklama en fazla 500 karakter olabilir.")]
        public string Description { get; set; }

        [Required(ErrorMessage = "Başlangıç tarihi zorunludur.")]
        public DateTime StartDate { get; set; }

        [Required(ErrorMessage = "Konum türü belirtilmelidir (Online veya Yüz Yüze).")]
        public string LocationType { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Geçerli bir Kategori ID numarası girilmelidir.")]
        public int CategoryId { get; set; }
    }
}   