using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using EgitimPortali.Core.Models; // 1. Models namespace'i eklendi

namespace EgitimPortali.Core
{
    public class EventRepository : IEventRepository
    {
        private readonly List<Event> _etkinlikListesi = new List<Event>();

        public EventRepository()
        {
            Event etkinlik1 = new Event
            {
                Id = 1,
                Title = "C# Nesne Tabanlı Modelleme Atölyesi",
                Slug = "csharp-nesne-tabanli-modelleme",
                Description = "C# ile OOP temellerini öğreniyoruz.",
                StartDate = DateTime.UtcNow.AddDays(2),
                EndDate = DateTime.UtcNow.AddDays(2).AddHours(3),
                LocationType = "Online",
                OnlineMeetingUrl = "https://zoom.us/j/123456789",
                CategoryId = 1,
                OrganizerUnitId = 1,
                Quota = 40
            };
            _etkinlikListesi.Add(etkinlik1);

            Event etkinlik2 = new Event
            {
                Id = 2,
                Title = "Git ve GitHub Temelleri",
                Slug = "git-ve-github-temelleri",
                Description = "Versiyon kontrol sistemlerine giriş.",
                StartDate = DateTime.UtcNow.AddDays(5),
                EndDate = DateTime.UtcNow.AddDays(5).AddHours(2),
                LocationType = "Yüz Yüze",
                PhysicalAddress = "Teknokent Konferans Salonu, Ankara",
                CategoryId = 2,
                OrganizerUnitId = 2,
                Quota = 0
            };
            _etkinlikListesi.Add(etkinlik2);
        }

        public async Task<List<Event>> TumEtkinlikleriGetirAsync()
        {
            await Task.Delay(2000);
            return _etkinlikListesi;
        }

        public async Task<Event> IdIleGetirAsync(int id)
        {
            await Task.Delay(1000);

            var etkinlik = _etkinlikListesi.FirstOrDefault(e => e.Id == id);

            if (etkinlik == null)
            {
                throw new Exception($"Sistem Kayıt Hatası: {id} numaralı ID'ye sahip bir etkinlik veritabanında mevcut değil!");
            }

            return etkinlik;
        }

        public async Task EtkinlikEkleAsync(Event yeniEtkinlik)
        {
            await Task.Delay(500);
            _etkinlikListesi.Add(yeniEtkinlik);
        }
    }
}