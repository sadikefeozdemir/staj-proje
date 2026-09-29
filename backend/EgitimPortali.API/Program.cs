using EgitimPortali.Core;
using System.Collections.Generic;
using System.Linq;

List<Etkinlik> etkinlikListesi = new List<Etkinlik>();

Etkinlik etkinlik1 = new Etkinlik();
etkinlik1.Id = 1;
etkinlik1.Baslik = "C# Nesne Tabanlı Modelleme Atölyesi";
etkinlik1.Tarih = DateTime.UtcNow.AddDays(2);
etkinlik1.Kontenjan = 40;

etkinlikListesi.Add(etkinlik1);

Etkinlik etkinlik2 = new Etkinlik();
etkinlik2.Id = 2;
etkinlik2.Baslik = "Git ve GitHub Temelleri";
etkinlik2.Tarih = DateTime.UtcNow.AddDays(5);
etkinlik2.Kontenjan = 25;

etkinlikListesi.Add(etkinlik2);

bool uygulamaCalisiyor = true;

while (uygulamaCalisiyor)
{
    Console.Clear(); // Her menüye dönüşte ekranı temizle
    Console.WriteLine("=== ETKİNLİK KATALOĞU ANA MENÜ ===");
    Console.WriteLine("1. Tüm Etkinlikleri Listele");
    Console.WriteLine("2. Yaklaşan Etkinlikleri Listele");
    Console.WriteLine("3. Etkinlik Ara (ID'ye göre)");
    Console.WriteLine("4. Etkinlik Ara (Ada göre)");
    Console.WriteLine("0. Çıkış");
    Console.Write("\nLütfen yapmak istediğiniz işlemi seçin: ");

    string secim = Console.ReadLine();

    switch (secim)
    {
        case "1":
            Console.WriteLine("\n--- Sistemdeki Tüm Etkinlikler ---");
            foreach (Etkinlik e in etkinlikListesi)
            {
                Console.WriteLine($"- [{e.Id}] {e.Baslik} | {EtkinlikDurumYardımcısı.TarihiBicimlendir(e.Tarih)} | Kontenjan: {e.Kontenjan}");
            }
            break;
        case "2":
            Console.WriteLine("\n--- Yaklaşan Etkinlikler ---");
            // Dün yazdığımız LINQ sorgusunun aynısı:
            var yaklasanlar = etkinlikListesi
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
            Console.WriteLine("\n--- ID'ye Göre Arama ---");
            Console.Write("Aramak istediğiniz etkinliğin ID numarasını girin: ");

            // Kullanıcının girdiği metni sayıya (int) çevirmeyi deniyoruz
            if (int.TryParse(Console.ReadLine(), out int arananId))
            {
                var bulunan = etkinlikListesi.FirstOrDefault(e => e.Id == arananId);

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
                Console.WriteLine("\nHata: Lütfen geçerli bir tam sayı girin.");
            }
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
                // Buyuk/kucuk harf duyarliligini kaldirmak icin her iki tarafi da kucuk harfe ceviriyoruz (ToLower)
                var bulunanEtkinlikler = etkinlikListesi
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
            Console.WriteLine("Çıkış yapılıyor. İyi günler!");
            uygulamaCalisiyor = false;
            break;
        default:
            Console.WriteLine("Hatalı seçim yaptınız, lütfen geçerli bir numara girin.");
            break;
    }

    if (uygulamaCalisiyor)
    {
        Console.WriteLine("\nAna menüye dönmek için bir tuşa basın...");
        Console.ReadKey();
    }
}