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
            try
            {
                if(String.IsNullOrWhiteSpace(name))
                {
                    throw new ArgumentException("Kategori adı boş olamaz."); // Boş veya null isim kontrolü
                }
                    return KategoriListesi.FirstOrDefault(c => c.Name.ToLower() == name.ToLower() && !c.IsDeleted); // İsme göre büyük/küçük harf duyarsız arama yapılır
            }
            catch (Exception)
            {
                throw;
            }
            
           
        }
        public Category? GetById(int id)
        {
            try
            {
                if (id <= 0)
                {
                    throw new ArgumentException("Kategori ID'si 0 veya negatif olamaz."); // Geçersiz ID kontrolü
                }
                return KategoriListesi.FirstOrDefault(c => c.Id == id && !c.IsDeleted); // ID'ye göre kayıt getirilir
            }
            catch (Exception)
            {
                throw;
            }
            
        }
        public void Add(Category category)
        {
            try
            {
                if (category == null)
                {
                    throw new ArgumentNullException(nameof(category));
                }
                if (string.IsNullOrWhiteSpace(category.Name))
                {
                    throw new ArgumentException("Kategori adı boş olamaz.");
                }
                category.Id = KategoriListesi.Count > 0 ? KategoriListesi.Max(c => c.Id) + 1 : 1; // Otomatik artan ID 
                KategoriListesi.Add(category);

            }
            catch (Exception)
            {   
                throw;
            }

        }
        public void Delete(int id)
        {
            try
            {
                var kategori = GetById(id);
                if (kategori == null)

                {
                    throw new InvalidOperationException("Silinmek istenen kategori bulunamadı.");
                }
                kategori.IsDeleted = true;
            }
            catch (Exception)
            {
                throw;


            }
        }
    }
}