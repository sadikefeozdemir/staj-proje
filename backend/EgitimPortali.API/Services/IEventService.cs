using System.Collections.Generic;
using System.Threading.Tasks;
using EgitimPortali.Core;
using EgitimPortali.Core.Models;

namespace EgitimPortali.API.Services
{
    public interface IEventService
    {
        Task<List<Event>> TumEtkinlikleriGetirAsync(string? search = null, int? categoryId = null, int page = 1, int pageSize = 20);
        Task<Event?> IdIleGetirAsync(int id);
        Task EtkinlikEkleAsync(Event @event);
    }
}