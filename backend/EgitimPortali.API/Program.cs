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
            Console.WriteLine("║   Sistemdeki Tüm Etkinlikler   ║");
            Console.WriteLine("╚════════════════════════════════╝");
            // GÜNCELLEME: etkinlikListesi yerine repository.TumEtkinlikleriGetir()
            foreach (Etkinlik e in repository.TumEtkinlikleriGetir())
            {
                Console.WriteLine($"- [{e.Id}] {e.Baslik} | {EtkinlikDurumYardımcısı.TarihiBicimlendir(e.Tarih)} | Kontenjan: {e.Kontenjan}");
            }
            break;

        case "2":
            Console.WriteLine("\n╔════════════════════════════════╗");
            Console.WriteLine("║      Yaklaşan Etkinlikler      ║");
            Console.WriteLine("╚════════════════════════════════╝");
            // GÜNCELLEME: etkinlikListesi yerine repository.TumEtkinlikleriGetir()
            var yaklasanlar = repository.TumEtkinlikleriGetir()
                .Where(e => e.Tarih > DateTime.UtcNow)
                .OrderBy(e => e.Tarih)
                .ToList();

            if (yaklasanlar.Count == 0)
            {
                Console.WriteLine("Şu anda planlanmış yaklaşan bir etkinlik yok.");
            }
            else
            {
                foreach (Etkinlik e in yaklasanlar)
                {
                    Console.WriteLine($"- {e.Baslik} | {EtkinlikDurumYardımcısı.TarihiBicimlendir(e.Tarih)} | Kontenjan: {e.Kontenjan}");
                }
            }
            break;

        case "3":
            Console.WriteLine("\n╔════════════════════════════════╗");
            Console.WriteLine("║        ID'ye Göre Arama        ║");
            Console.WriteLine("╚════════════════════════════════╝");
            Console.Write("Aramak istediğiniz etkinliğin ID numarasını giriniz: ");

            if (int.TryParse(Console.ReadLine(), out int arananId))
            {
                // GÜNCELLEME: Uzun LINQ yerine doğrudan repository içindeki özel metodumuzu çağırıyoruz
                var bulunan = repository.IdIleGetir(arananId);

                if (bulunan != null)
                {
                    Console.WriteLine($"\nBulundu: {bulunan.Baslik} | {EtkinlikDurumYardımcısı.TarihiBicimlendir(bulunan.Tarih)} | Kontenjan: {bulunan.Kontenjan}");
                }
                else
                {
                    Console.WriteLine("\nUyarı: Bu ID numarasına sahip bir etkinlik sistemde bulunamadı.");
                }
            }
            else
            {
                Console.WriteLine("\nHata: Lütfen geçerli bir tam sayı giriniz.");
            }
            break;

        case "4":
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
                // GÜNCELLEME: etkinlikListesi yerine repository.TumEtkinlikleriGetir()
                var bulunanEtkinlikler = repository.TumEtkinlikleriGetir()
                    .Where(e => e.Baslik.ToLower().Contains(arananKelime.ToLower()))
                    .ToList();

                if (bulunanEtkinlikler.Count > 0)
                {
                    Console.WriteLine($"\n'{arananKelime}' kelimesini içeren {bulunanEtkinlikler.Count} sonuç bulundu:");

                    foreach (Etkinlik e in bulunanEtkinlikler)
                    {
                        Console.WriteLine($"- [{e.Id}] {e.Baslik} | {EtkinlikDurumYardımcısı.TarihiBicimlendir(e.Tarih)}");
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