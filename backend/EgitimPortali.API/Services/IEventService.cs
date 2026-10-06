using System.Collections.Generic;
using System.Threading.Tasks;
using EgitimPortali.Core;

namespace EgitimPortali.API.Services
{
    public interface IEventService
    {
        Task<List<Etkinlik>> TumEtkinlikleriGetirAsync();
        Task<Etkinlik> IdIleGetirAsync(int id);
        Task EtkinlikEkleAsync(Etkinlik etkinlik);
    }
}