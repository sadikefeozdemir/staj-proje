using System.Collections.Generic;
using System.Threading.Tasks;

namespace EgitimPortali.Core
{
    public interface IEventRepository
    {
        Task<List<Etkinlik>> TumEtkinlikleriGetirAsync();
        Task<Etkinlik> IdIleGetirAsync(int id);
        Task EtkinlikEkleAsync(Etkinlik yeniEtkinlik);
    }
}