using EgitimPortali.Core;
using System;
using System.Linq;
using System.Threading.Tasks;

IEventRepository repository = new EventRepository();
bool uygulamaCalisiyor = true;

while (uygulamaCalisiyor)
{
    Console.Clear();
    Console.WriteLine("┌────────────────────────────────┐");
    Console.WriteLine("│   ETKİNLİK KATALOĞU ANA MENÜ   │ ");
    Console.WriteLine("└────────────────────────────────┘");
    Console.WriteLine(" 1. Tüm Etkinlikleri Listele");
    Console.WriteLine(" 2. Yaklaşan Etkinlikleri Listele");
    Console.WriteLine(" 3. Etkinlik Ara (ID'ye göre)");
    Console.WriteLine(" 4. Etkinlik Ara (Ada göre)");
    Console.WriteLine(" 0. Çıkış");
    Console.WriteLine("──────────────────────────────────");
    Console.Write(" Lütfen seçiminizi yapın [0-4]: ");
    string secim = Console.ReadLine();

    switch (secim)
    {
        case "1":
            Console.Clear();
            Console.WriteLine("\n╔════════════════════════════════╗");
            Console.WriteLine("║   Sistemdeki Tüm Etkinlikler   ║");
            Console.WriteLine("╚════════════════════════════════╝");

            Console.WriteLine("\nVeritabanına bağlanılıyor... Lütfen bekleyiniz.");

            var tumEtkinlikler = await repository.TumEtkinlikleriGetirAsync();

            foreach (Etkinlik e in tumEtkinlikler)
            {
                string kontenjanMetni = e.Quota.HasValue ? e.Quota.ToString() : "Sınırsız";
                Console.WriteLine($"- [{e.Id}] {e.Title} | {EtkinlikDurumYardımcısı.TarihiBicimlendir(e.StartDate)} | Kontenjan: {kontenjanMetni}");
            }
            break;

        case "2":
            Console.Clear();
            Console.WriteLine("\n╔════════════════════════════════╗");
            Console.WriteLine("║      Yaklaşan Etkinlikler      ║");
            Console.WriteLine("╚════════════════════════════════╝");

            Console.WriteLine("\nVeritabanına bağlanılıyor... Lütfen bekleyiniz.");

                var tumEtkinliklerYaklasanIcin = await repository.TumEtkinlikleriGetirAsync();

            var yaklasanlar = tumEtkinliklerYaklasanIcin
                .Where(e => e.StartDate > DateTime.UtcNow)
                .OrderBy(e => e.StartDate)
                .ToList();

            if (yaklasanlar.Count == 0)
            {
                Console.WriteLine("Şu anda planlanmış yaklaşan bir etkinlik yok.");
            }
            else
            {
                foreach (Etkinlik e in yaklasanlar)
                {
                    string kontenjanMetni = e.Quota.HasValue ? e.Quota.ToString() : "Sınırsız";
                    Console.WriteLine($"- {e.Title} | {EtkinlikDurumYardımcısı.TarihiBicimlendir(e.StartDate)} | Kontenjan: {kontenjanMetni}");
                }
            }
            break;

        case "3":
            Console.Clear();
            Console.WriteLine("\n╔════════════════════════════════╗");
            Console.WriteLine("║        ID'ye Göre Arama        ║");
            Console.WriteLine("╚════════════════════════════════╝");
            Console.Write("Aramak istediğiniz etkinliğin ID numarasını giriniz: ");

            if (int.TryParse(Console.ReadLine(), out int arananId))
            {
                try
                {
                    Console.WriteLine("\nKayıtlar aranıyor... Lütfen bekleyiniz.");

                    var bulunan = await repository.IdIleGetirAsync(arananId);

                    string kontenjanMetni = bulunan.Quota.HasValue ? bulunan.Quota.ToString() : "Sınırsız";
                    Console.WriteLine($"\nBulundu: {bulunan.Title} | {EtkinlikDurumYardımcısı.TarihiBicimlendir(bulunan.StartDate)} | Kontenjan: {kontenjanMetni}");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"\n[HATA YAKALANDI] {ex.Message}");
                }
                finally
                {
                    Console.WriteLine("\n-> Arama işlemi sonlandırıldı.");
                }
            }
            else
            {
                Console.WriteLine("\nHata: Lütfen geçerli bir tam sayı giriniz.");
            }
            break;

        case "4":
            Console.Clear();
            Console.WriteLine("\n╔════════════════════════════════╗");
            Console.WriteLine("║         Ada Göre Arama         ║");
            Console.WriteLine("╚════════════════════════════════╝");
            Console.Write("Aramak istediğiniz kelimeyi giriniz: ");
            string arananKelime = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(arananKelime))
            {
                Console.WriteLine("\nHata: Arama kısmı boş bırakılamaz.");
            }
            else
            {
                Console.WriteLine("\nVeritabanında aranıyor... Lütfen bekleyiniz.");

                var tumEtkinliklerAramaIcin = await repository.TumEtkinlikleriGetirAsync();

                var bulunanEtkinlikler = tumEtkinliklerAramaIcin
                    .Where(e => e.Title.ToLower().Contains(arananKelime.ToLower()))
                    .ToList();

                if (bulunanEtkinlikler.Count > 0)
                {
                    Console.WriteLine($"\n'{arananKelime}' kelimesini içeren {bulunanEtkinlikler.Count} sonuç bulundu:");

                    foreach (Etkinlik e in bulunanEtkinlikler)
                    {
                        Console.WriteLine($"- [{e.Id}] {e.Title} | {EtkinlikDurumYardımcısı.TarihiBicimlendir(e.StartDate)}");
                    }
                }
                else
                {
                    Console.WriteLine($"\nSistemde '{arananKelime}' kelimesini içeren hiçbir etkinlik bulunamadı.");
                }
            }
            break;

        case "0":

            Console.WriteLine("Çıkış yapılıyor. Hayırlı günler!");
            uygulamaCalisiyor = false;
            break;

        default:
            Console.WriteLine("Hatalı seçim yaptınız, lütfen geçerli bir numara giriniz.");
            break;
    }

    if (uygulamaCalisiyor)
    {
        Console.WriteLine("\nAna menüye dönmek için bir tuşa basınız...");
        Console.ReadKey();
    }
}