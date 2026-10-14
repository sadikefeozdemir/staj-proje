
using System.Collections.Generic;
using System.Threading.Tasks;

namespace staj_uygulamasi
{
    public interface ICategoryRepository
    {
        Task<List<Category>> GetAllAsync();
        Category? GetByName(string name);
        void Add(Category category);
        Task AddAsync(Category category);
    }
}