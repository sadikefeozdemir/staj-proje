using EgitimPortali.Core;
using System;
using System.Linq;

// İŞTE INTERFACE MANTIĞI BURADA DEVREYE GİRİYOR:
// Değişkenin tipi IEventRepository (Menü). İçine koyduğumuz nesne EventRepository (Aşçı).
IEventRepository repository = new EventRepository();

bool uygulamaCalisiyor = true;
// ... while döngüsü ve menü kodların aynı şekilde kalacak ...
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
            Console.WriteLine("\n╔════════════════════════════════╗");
            Console.WriteLine("║   SİSTEMDEKİ TÜM ETKİNLİKLER   ║");
            Console.WriteLine("╚════════════════════════════════╝");
            // Mutfağa girmiyoruz, menüden "Tüm Etkinlikleri Getir" diyoruz!
            foreach (Etkinlik e in repository.TumEtkinlikleriGetir())
            {
                Console.WriteLine($"- [{e.Id}] {e.Baslik} | {EtkinlikDurumYardımcısı.TarihiBicimlendir(e.Tarih)} | Kontenjan: {e.Kontenjan}");
            }
            break;

        case "2":
            Console.WriteLine("\n╔════════════════════════════════╗");
            Console.WriteLine("║      YAKLAŞAN ETKİNLİKLER      ║");
            Console.WriteLine("╚════════════════════════════════╝");
            var yaklasanlar = repository.TumEtkinlikleriGetir()
                .Where(e => e.Tarih > DateTime.UtcNow)
                .OrderBy(e => e.Tarih)
                .ToList();

            if (yaklasanlar.Count == 0)
                Console.WriteLine("Şu anda planlanmış yaklaşan bir etkinlik yok.");
            else
                foreach (Etkinlik e in yaklasanlar)
                    Console.WriteLine($"- {e.Baslik} | {EtkinlikDurumYardımcısı.TarihiBicimlendir(e.Tarih)} | Kontenjan: {e.Kontenjan}");
            break;

        case "3":
            Console.WriteLine("\n--- ID'ye Göre Arama ---");
            Console.Write("Aramak istediğiniz etkinliğin ID numarasını girin: ");

            if (int.TryParse(Console.ReadLine(), out int arananId))
            {
                // Artık LINQ'yu burada yazmıyoruz, depomuzdaki özel metodu çağırıyoruz!
                var bulunan = repository.IdIleGetir(arananId);

                if (bulunan != null)
                    Console.WriteLine($"\nBulundu: {bulunan.Baslik} | {EtkinlikDurumYardımcısı.TarihiBicimlendir(bulunan.Tarih)} | Kontenjan: {bulunan.Kontenjan}");
                else
                    Console.WriteLine("\nUyarı: Bu ID numarasına sahip bir etkinlik sistemde bulunamadı.");
            }
            else
                Console.WriteLine("\nHata: Lütfen geçerli bir tam sayı girin.");
            break;

        case "4":
            Console.WriteLine("\n--- Ada Göre Arama ---");
            Console.Write("Aramak istediğiniz kelimeyi girin: ");
            string arananKelime = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(arananKelime))
            {
                Console.WriteLine("\nHata: Boş bir arama yapamazsınız.");
            }
            else
            {
                var bulunanEtkinlikler = repository.TumEtkinlikleriGetir()
                    .Where(e => e.Baslik.ToLower().Contains(arananKelime.ToLower()))
                    .ToList();

                if (bulunanEtkinlikler.Count > 0)
                {
                    Console.WriteLine($"\n'{arananKelime}' kelimesini içeren {bulunanEtkinlikler.Count} sonuç bulundu:");
                    foreach (Etkinlik e in bulunanEtkinlikler)
                        Console.WriteLine($"- [{e.Id}] {e.Baslik} | {EtkinlikDurumYardımcısı.TarihiBicimlendir(e.Tarih)}");
                }
                else
                    Console.WriteLine($"\nSistemde '{arananKelime}' kelimesini içeren hiçbir etkinlik bulunamadı.");
            }
            break;

        case "0":
            Console.WriteLine("Çıkış yapılıyor. İyi günler!");
            uygulamaCalisiyor = false;
            break;

        default:
            Console.WriteLine("Hatalı seçim yaptınız, lütfen geçerli bir numara girin.");
            break;
    }

    if (uygulamaCalisiyor)
    {
        Console.WriteLine("\nAna menüye dönmek için bir tuşa basınız...");
        Console.ReadKey();
    }
} 