using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using EgitimPortali.Core;
using EgitimPortali.Core.Models;

namespace EgitimPortali.API.Services
{
    public class EventService : IEventService
    {
        private readonly IEventRepository _repository;
        private readonly ILogger<EventService> _logger;

        public EventService(IEventRepository repository, ILogger<EventService> logger)
        {
            _repository = repository;
            _logger = logger;
        }

        public async Task<List<Event>> TumEtkinlikleriGetirAsync()
        {
            _logger.LogInformation("Tüm etkinlikler veritabanından çekiliyor...");

            var etkinlikler = await _repository.TumEtkinlikleriGetirAsync();

            _logger.LogInformation("{Count} adet etkinlik başarıyla listelendi.", etkinlikler.Count);
            return etkinlikler;
        }

<<<<<<< HEAD
        
=======
>>>>>>> 05cec663dac3f7b5af492ae3c5d5f83cbce2738f
        public async Task<Event?> IdIleGetirAsync(int id)
        {
            _logger.LogInformation("{EventId} numaralı etkinlik veritabanında aranıyor...", id);

            var etkinlik = await _repository.IdIleGetirAsync(id);

            if (etkinlik == null)
            {
                _logger.LogWarning("Uyarı: Sistemde {EventId} numaralı bir etkinlik bulunamadı!", id);
            }
            else
            {
                _logger.LogInformation("{EventId} numaralı etkinlik başarıyla getirildi.", id);
            }

            return etkinlik;
        }

        public async Task EtkinlikEkleAsync(Event @event)
        {
            // Dikkat: Kullanıcıların kişisel verileri veya hassas bilgiler loglanmaz. Sadece süreç takibi için başlık loglanıyor.
            _logger.LogInformation("Yeni etkinlik ekleme işlemi başlatıldı. Etkinlik Başlığı: {EventTitle}", @event.Title);

            await _repository.EtkinlikEkleAsync(@event);

            _logger.LogInformation("Etkinlik veritabanına başarıyla eklendi. Atanan ID: {EventId}", @event.Id);
        }
    }
}