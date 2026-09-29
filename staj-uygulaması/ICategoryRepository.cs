using System.Collections.Generic;

namespace EtkinlikProjesi
{
    public interface ICategoryRepository
    {
        List<Category> GetAll();//tüm kategorileri getirir
        Category? GetById(int id);//id ile kategori getirir
        Category? GetByName(string name);//isim ile kategori getirir
        void Add(Category category);//kategori ekler
        void Delete(int id);//id ile kategori siler
    }
}