using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace staj_uygulamasi
{
    public class CategoryService : ICategoryService
    {
        private readonly ICategoryRepository _categoryRepository;

        public CategoryService(ICategoryRepository categoryRepository)
        {
            _categoryRepository = categoryRepository;
        }

        // 1. LİSTELEME VE FİLTRELEME (Geriye List<CategoryDto> döner)
        public async Task<List<CategoryDto>> KategorileriListeleAsync(string? filtreKategori, bool? aktifMi)
        {
            var kategoriListesi = await _categoryRepository.GetAllAsync();
            IEnumerable<Category> filtrelenmis = kategoriListesi.Where(c => !c.IsDeleted);

            if (!string.IsNullOrWhiteSpace(filtreKategori))
            {
                filtrelenmis = filtrelenmis.Where(c => c.Name.Contains(filtreKategori.Trim(), StringComparison.OrdinalIgnoreCase));
            }

            if (aktifMi.HasValue)
            {
                filtrelenmis = filtrelenmis.Where(c => c.IsActive == aktifMi.Value);
            }

            // Category nesnelerini CategoryDto'ya çevirip döndürüyoruz (IsDeleted gizlendi):
            return filtrelenmis.Select(c => new CategoryDto
            {
                Id = c.Id,
                Name = c.Name,
                IsActive = c.IsActive
            }).ToList();
        }

        // 2. KATEGORİ EKLEME (CreateCategoryDto alır, CategoryDto döner)
        public async Task<(bool Basarili, int DurumKodu, string? HataMesaji, CategoryDto? EklenenKategori)> KategoriEkleAsync(CreateCategoryDto yeniKategoriDto)
        {
            if (yeniKategoriDto == null || string.IsNullOrWhiteSpace(yeniKategoriDto.Name))
            {
                return (false, 400, "Kategori adı boş bırakılamaz.", null);
            }

            var mevcutKategori = _categoryRepository.GetByName(yeniKategoriDto.Name.Trim());
            if (mevcutKategori != null && !mevcutKategori.IsDeleted)
            {
                return (false, 409, "Bu isimde bir kategori zaten mevcut.", null);
            }

            // Kullanıcının gönderdiği DTO'yu gerçek Category nesnesine çevirip kaydediyoruz:
            var yeniKategori = new Category
            {
                Name = yeniKategoriDto.Name.Trim(),
                IsActive = yeniKategoriDto.IsActive,
                IsDeleted = false
            };

            await _categoryRepository.AddAsync(yeniKategori);

            // Kaydedilen kategoriyi kullanıcıya göstermek için CategoryDto'ya çeviriyoruz:
            var sonucDto = new CategoryDto
            {
                Id = yeniKategori.Id,
                Name = yeniKategori.Name,
                IsActive = yeniKategori.IsActive
            };

            return (true, 201, null, sonucDto);
        }

        // 3. KATEGORİ SİLME
        public async Task<bool> KategoriSilAsync(int id)
        {
            var kategoriListesi = await _categoryRepository.GetAllAsync();
            var kategori = kategoriListesi.FirstOrDefault(c => c.Id == id && !c.IsDeleted);

            if (kategori == null)
            {
                return false;
            }

            kategori.IsDeleted = true;
            return true;
        }
    }
}