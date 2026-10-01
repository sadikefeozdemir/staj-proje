using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks; 

namespace EgitimPortali.Core
{
    public class EventRepository : IEventRepository
    {
        private List<Etkinlik> _etkinlikListesi = new List<Etkinlik>();

        public EventRepository()
        {
            Etkinlik etkinlik1 = new Etkinlik();
            etkinlik1.Id = 1;
            etkinlik1.Title = "C# Nesne Tabanlı Modelleme Atölyesi";
            etkinlik1.Slug = "csharp-nesne-tabanli-modelleme";
            etkinlik1.Description = "C# ile OOP temellerini öğreniyoruz.";
            etkinlik1.StartDate = DateTime.UtcNow.AddDays(2);
            etkinlik1.EndDate = DateTime.UtcNow.AddDays(2).AddHours(3);
            etkinlik1.LocationType = "Online";
            etkinlik1.OnlineMeetingUrl = "https://zoom.us/j/123456789";
            etkinlik1.CategoryId = 1;
            etkinlik1.OrganizerUnitId = 1;
            etkinlik1.Quota = 40;
            _etkinlikListesi.Add(etkinlik1);

            Etkinlik etkinlik2 = new Etkinlik();
            etkinlik2.Id = 2;
            etkinlik2.Title = "Git ve GitHub Temelleri";
            etkinlik2.Slug = "git-ve-github-temelleri";
            etkinlik2.Description = "Versiyon kontrol sistemlerine giriş.";
            etkinlik2.StartDate = DateTime.UtcNow.AddDays(5);
            etkinlik2.EndDate = DateTime.UtcNow.AddDays(5).AddHours(2);
            etkinlik2.LocationType = "Yüz Yüze";
            etkinlik2.PhysicalAddress = "Teknokent Konferans Salonu, Ankara";
            etkinlik2.CategoryId = 2;
            etkinlik2.OrganizerUnitId = 2;
            etkinlik2.Quota = null;
            _etkinlikListesi.Add(etkinlik2);
        }

        public async Task<List<Etkinlik>> TumEtkinlikleriGetirAsync()
        {
            await Task.Delay(2000);

            return _etkinlikListesi;
        }

        public async Task<Etkinlik> IdIleGetirAsync(int id)
        {
            await Task.Delay(1000);

            var etkinlik = _etkinlikListesi.FirstOrDefault(e => e.Id == id);

            if (etkinlik == null)
            {
                throw new Exception($"Sistem Kayıt Hatası: {id} numaralı ID'ye sahip bir etkinlik veritabanında mevcut değil!");
            }

            return etkinlik;
        }

        public async Task EtkinlikEkleAsync(Etkinlik yeniEtkinlik)
        {
            await Task.Delay(500);

            _etkinlikListesi.Add(yeniEtkinlik);
        }
    }
}