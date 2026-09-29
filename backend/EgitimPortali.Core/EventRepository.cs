using System;
using System.Collections.Generic;
using System.Linq;

namespace EgitimPortali.Core
{
    // : IEventRepository diyerek sözleşmeyi imzalıyoruz (Menü kurallarına uyuyoruz)
    public class EventRepository : IEventRepository
    {
        // Mutfağın kileri: Etkinlikleri hafızada tutacağımız özel listemiz (private)
        private List<Etkinlik> _etkinlikListesi = new List<Etkinlik>();

        // Constructor (Yapıcı Metot): Bu sınıf oluşturulduğunda ilk çalışacak yer.
        // Program.cs'deki sahte verilerimizi buraya taşıdık ki ortalık temizlensin.
        public EventRepository()
        {
            Etkinlik etkinlik1 = new Etkinlik();
            etkinlik1.Id = 1;
            etkinlik1.Baslik = "C# Nesne Tabanlı Modelleme Atölyesi";
            etkinlik1.Tarih = DateTime.UtcNow.AddDays(2);
            etkinlik1.Kontenjan = 40;
            _etkinlikListesi.Add(etkinlik1);

            Etkinlik etkinlik2 = new Etkinlik();
            etkinlik2.Id = 2;
            etkinlik2.Baslik = "Git ve GitHub Temelleri";
            etkinlik2.Tarih = DateTime.UtcNow.AddDays(5);
            etkinlik2.Kontenjan = 25;
            _etkinlikListesi.Add(etkinlik2);
        }

        // 1. Vaat edilen metot: Tüm etkinlikleri döndür
        public List<Etkinlik> TumEtkinlikleriGetir()
        {
            return _etkinlikListesi;
        }

        // 2. Vaat edilen metot: ID'ye göre bul
        public Etkinlik IdIleGetir(int id)
        {
            return _etkinlikListesi.FirstOrDefault(e => e.Id == id);
        }

        // 3. Vaat edilen metot: Yeni etkinlik ekle
        public void EtkinlikEkle(Etkinlik yeniEtkinlik)
        {
            _etkinlikListesi.Add(yeniEtkinlik);
        }
    }
}