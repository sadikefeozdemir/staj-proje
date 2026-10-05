using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace staj_uygulamasi
{
    public class InMemoryCategoryRepository : ICategoryRepository // Bu sınıfın ICategoryRepository arayüzünü uyguladığını belirtir.
    {
        private readonly List<Category> _categories = new() // Kategorileri RAM bellekte tutan liste.
        {
            new Category { Id = 1, Name = "Eğitim", IsActive = true, IsDeleted = false },
            new Category { Id = 2, Name = "Sosyal", IsActive = true, IsDeleted = false },
            new Category { Id = 3, Name = "Kültür", IsActive = false, IsDeleted = false }
        };

        public async Task<List<Category>> GetAllAsync()
        {
            await Task.Delay(100);
            return _categories.Where(c => !c.IsDeleted).ToList(); // Silinmemiş olan kategorileri filtreleyip liste olarak döndürür.
        }

        public Category? GetByName(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                return null;

            return _categories.FirstOrDefault(c =>
                c.Name.Equals(name.Trim(), StringComparison.OrdinalIgnoreCase) && !c.IsDeleted);// Verilen isimle eşleşen ve silinmemiş olan kategoriyi döndürür. Eşleşme yoksa null döner.
        }

        public void Add(Category category)
        {
            ArgumentNullException.ThrowIfNull(category);

          
            if (category.Id <= 0)// Eğer kategori Id'si 0 veya negatif ise yeni bir Id atar.
            {
                category.Id = _categories.Any() ? _categories.Max(c => c.Id) + 1 : 1;// Mevcut kategoriler arasında en yüksek Id'yi bulur ve bir artırarak yeni Id atar.
            }

            _categories.Add(category); // Dışarıdan gelen kategoriyi bellek içi listeye ekler.
        }

        public async Task AddAsync(Category category)
        {
            await Task.Delay(50);
            Add(category); // Yukarıdaki Add metodunu çağırarak kategoriyi listeye ekler.
        }
    }
}