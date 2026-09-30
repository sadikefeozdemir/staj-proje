using System;
using System.Collections.Generic;
using System.Linq;

namespace EgitimPortali.Core
{
    public class EventRepository : IEventRepository
    {
        private List<Etkinlik> _etkinlikListesi = new List<Etkinlik>();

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

        public List<Etkinlik> TumEtkinlikleriGetir()
        {
            return _etkinlikListesi;
        }

        public Etkinlik IdIleGetir(int id)
        {
            var etkinlik = _etkinlikListesi.FirstOrDefault(e => e.Id == id);

            if (etkinlik == null)
            {
                throw new Exception($"Sistem Kayıt Hatası: {id} numaralı ID'ye sahip bir etkinlik veritabanında mevcut değil!");
            }

            return etkinlik;
        }
        public void EtkinlikEkle(Etkinlik yeniEtkinlik)
        {
            _etkinlikListesi.Add(yeniEtkinlik);
        }
    }
}