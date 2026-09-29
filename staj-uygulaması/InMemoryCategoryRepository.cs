using System.Collections.Generic;
using System.Linq;
namespace EtkinlikProjesi
{
    public class InMemoryCategoryRepository : ICategoryRepository
    {
        private readonly List<Category> KategoriListesi; // Bellekte kategori listesi tutulur

        public InMemoryCategoryRepository()
        {
            KategoriListesi = new List<Category>()
            {
                new Category { Id = 1, Name = "Eğitim", IsActive = true, IsDeleted = false }, // Örnek veriler
                new Category { Id = 2, Name = "Sosyal", IsActive = true, IsDeleted = false },
                new Category { Id = 3, Name = "Kültür", IsActive = false, IsDeleted = false }
            };
        }
        public List<Category> GetAll()
        {
            return KategoriListesi.Where(c => !c.IsDeleted).ToList(); // Silinmemiş kategoriler listelenir
        }
        public Category? GetByName(string name)
        {
            return KategoriListesi.FirstOrDefault(c => c.Name.ToLower() == name.ToLower() && !c.IsDeleted); // İsme göre büyük/küçük harf duyarsız arama yapılır
        }
        public Category? GetById(int id)
        {
            return KategoriListesi.FirstOrDefault(c => c.Id == id && !c.IsDeleted); // ID'ye göre kayıt getirilir
        }
        public void Add(Category category)
        {
            category.Id = KategoriListesi.Count > 0 ? KategoriListesi.Max(c => c.Id) + 1 : 1; // Otomatik artan ID 
            KategoriListesi.Add(category);
        }
        public void Delete(int id)
        {
            var kategori = GetById(id);
            if (kategori != null)
            {
                kategori.IsDeleted = true;
            }
        }
    }
}