using System.Collections.Generic;
using System.Threading.Tasks;
using EgitimPortali.Core.Models;

namespace EgitimPortali.Core
{
    public interface IEventRepository
    {
        Task<List<Event>> TumEtkinlikleriGetirAsync(string? search = null, int? categoryId = null, int page = 1, int pageSize = 20);

        Task<Event?> IdIleGetirAsync(int id);

        Task<Event?> SlugIleGetirAsync(string slug);

        Task EtkinlikEkleAsync(Event yeniEtkinlik);
    }
}