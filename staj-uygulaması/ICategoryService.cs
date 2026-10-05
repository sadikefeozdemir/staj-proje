using System.Collections.Generic;
using System.Threading.Tasks;

namespace staj_uygulamasi
{
    public interface ICategoryService
    {
        Task<List<CategoryDto>> KategorileriListeleAsync(string? filtreKategori, bool? aktifMi);
        Task<(bool Basarili, int DurumKodu, string? HataMesaji, CategoryDto? EklenenKategori)> KategoriEkleAsync(CreateCategoryDto yeniKategoriDto);
        Task<bool> KategoriSilAsync(int id);
    }
}