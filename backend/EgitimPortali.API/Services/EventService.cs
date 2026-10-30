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

        public async Task<List<Event>> TumEtkinlikleriGetirAsync(string? search = null, int? categoryId = null, int page = 1, int pageSize = 20)
        {
            _logger.LogInformation("Etkinlikler listeleniyor... Arama: {Search}, Kategori ID: {CategoryId}, Sayfa: {Page}", search, categoryId, page);

            // Parametreleri repository'ye iletiyoruz
            var etkinlikler = await _repository.TumEtkinlikleriGetirAsync(search, categoryId, page, pageSize);

            _logger.LogInformation("{Count} adet etkinlik başarıyla getirildi.", etkinlikler.Count);
            return etkinlikler;
        }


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
<<<<<<< HEAD
=======
          
>>>>>>> 19ade4856ae062e7f544e2eae68f00b54a115f65
            _logger.LogInformation("Yeni etkinlik ekleme işlemi başlatıldı. Etkinlik Başlığı: {EventTitle}", @event.Title);

            await _repository.EtkinlikEkleAsync(@event);

            _logger.LogInformation("Etkinlik veritabanına başarıyla eklendi. Atanan ID: {EventId}", @event.Id);
        }
    }
}