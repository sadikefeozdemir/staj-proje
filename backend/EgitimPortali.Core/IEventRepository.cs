using System.Collections.Generic;

namespace EgitimPortali.Core
{
    public interface IEventRepository
    {
        // Sadece vaatler var, süslü parantez (kod) yok!
        List<Etkinlik> TumEtkinlikleriGetir();
        Etkinlik IdIleGetir(int id);
        void EtkinlikEkle(Etkinlik yeniEtkinlik);
    }
}