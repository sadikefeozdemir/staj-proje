using System.Collections.Generic;
using System.Threading.Tasks;
using EgitimPortali.Core.Models;

namespace EgitimPortali.Core
{
    public interface IEventRepository
    {
        Task<List<Event>> TumEtkinlikleriGetirAsync();
        Task<Event?> IdIleGetirAsync(int id);
        Task EtkinlikEkleAsync(Event yeniEtkinlik);
    }
}