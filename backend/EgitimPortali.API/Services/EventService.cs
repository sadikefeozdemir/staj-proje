using System.Collections.Generic;
using System.Threading.Tasks;
using EgitimPortali.Core;

namespace EgitimPortali.API.Services
{
    public class EventService : IEventService
    {
        private readonly IEventRepository _repository;

        // Repository artık Service katmanının emrinde
        public EventService(IEventRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<Etkinlik>> TumEtkinlikleriGetirAsync()
        {
            return await _repository.TumEtkinlikleriGetirAsync();
        }

        public async Task<Etkinlik> IdIleGetirAsync(int id)
        {
            // Gelecekte yetki kontrolü, loglama veya veri formatlama gibi
            // tüm "iş kuralları" tam olarak bu katmana yazılacak.
            return await _repository.IdIleGetirAsync(id);
        }

        public async Task EtkinlikEkleAsync(Etkinlik etkinlik)
        {
            await _repository.EtkinlikEkleAsync(etkinlik);
        }
    }
}