using System.Collections.Generic;
using System.Threading.Tasks;
using EgitimPortali.Core;
using EgitimPortali.Core.Models;

namespace EgitimPortali.API.Services
{
    public class EventService : IEventService
    {
        private readonly IEventRepository _repository;

        public EventService(IEventRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<Event>> TumEtkinlikleriGetirAsync()
        {
            return await _repository.TumEtkinlikleriGetirAsync();
        }

        
        public async Task<Event?> IdIleGetirAsync(int id)
        {
            return await _repository.IdIleGetirAsync(id);
        }

        public async Task EtkinlikEkleAsync(Event @event)
        {
            await _repository.EtkinlikEkleAsync(@event);
        }
    }
}