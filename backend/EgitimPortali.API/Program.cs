/*using EgitimPortali.Core;
using System;
using System.Linq;
using System.Threading.Tasks;

IEventRepository repository = new EventRepository();
bool uygulamaCalisiyor = true;

while (uygulamaCalisiyor)
{
    Console.Clear();
    AnaMenuyuYazdir();

    string secim = Console.ReadLine();

    switch (secim)
    {
        case "1":
            await TumEtkinlikleriListeleAsync(repository);
            break;
        case "2":
            await YaklasanEtkinlikleriListeleAsync(repository);
            break;
        case "3":
            await IdIleAramaYapAsync(repository);
            break;
        case "4":
            await AdaGoreAramaYapAsync(repository);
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

void AnaMenuyuYazdir()
{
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
}

async Task TumEtkinlikleriListeleAsync(IEventRepository repo)
{
    Console.Clear();
    Console.WriteLine("\n╔════════════════════════════════╗");
    Console.WriteLine("║   Sistemdeki Tüm Etkinlikler   ║");
    Console.WriteLine("╚════════════════════════════════╝");
    Console.WriteLine("\nVeritabanına bağlanılıyor... Lütfen bekleyiniz.");

    var tumEtkinlikler = await repo.TumEtkinlikleriGetirAsync();

    if (!tumEtkinlikler.Any())
    {
        Console.WriteLine("Sistemde şu an kayıtlı bir etkinlik bulunmuyor.");
        return;
    }

    foreach (Etkinlik e in tumEtkinlikler)
    {
        YazdirEtkinlikDetayi(e, true);
    }
}

async Task YaklasanEtkinlikleriListeleAsync(IEventRepository repo)
{
    Console.Clear();
    Console.WriteLine("\n╔════════════════════════════════╗");
    Console.WriteLine("║      Yaklaşan Etkinlikler      ║");
    Console.WriteLine("╚════════════════════════════════╝");
    Console.WriteLine("\nVeritabanına bağlanılıyor... Lütfen bekleyiniz.");

    var etkinlikler = await repo.TumEtkinlikleriGetirAsync();

    var yaklasanlar = etkinlikler
        .Where(e => e.StartDate > DateTime.UtcNow)
        .OrderBy(e => e.StartDate)
        .ToList();

    if (!yaklasanlar.Any())
    {
        Console.WriteLine("Şu anda planlanmış yaklaşan bir etkinlik yok.");
        return;
    }

    foreach (Etkinlik e in yaklasanlar)
    {
        YazdirEtkinlikDetayi(e, false);
    }
}

async Task IdIleAramaYapAsync(IEventRepository repo)
{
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
            var bulunan = await repo.IdIleGetirAsync(arananId);

            Console.Write("\nBulundu: ");
            YazdirEtkinlikDetayi(bulunan, false);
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
}

async Task AdaGoreAramaYapAsync(IEventRepository repo)
{
    Console.Clear();
    Console.WriteLine("\n╔════════════════════════════════╗");
    Console.WriteLine("║         Ada Göre Arama         ║");
    Console.WriteLine("╚════════════════════════════════╝");
    Console.Write("Aramak istediğiniz kelimeyi giriniz: ");
    string arananKelime = Console.ReadLine();

    if (string.IsNullOrWhiteSpace(arananKelime))
    {
        Console.WriteLine("\nHata: Arama kısmı boş bırakılamaz.");
        return;
    }

    Console.WriteLine("\nVeritabanında aranıyor... Lütfen bekleyiniz.");
    var etkinlikler = await repo.TumEtkinlikleriGetirAsync();

    var bulunanEtkinlikler = etkinlikler
        .Where(e => e.Title.ToLower().Contains(arananKelime.ToLower()))
        .ToList();

    if (bulunanEtkinlikler.Any())
    {
        Console.WriteLine($"\n'{arananKelime}' kelimesini içeren {bulunanEtkinlikler.Count} sonuç bulundu:");
        foreach (Etkinlik e in bulunanEtkinlikler)
        {
            YazdirEtkinlikDetayi(e, true);
        }
    }
    else
    {
        Console.WriteLine($"\nSistemde '{arananKelime}' kelimesini içeren hiçbir etkinlik bulunamadı.");
    }
}
void YazdirEtkinlikDetayi(Etkinlik e, bool idGoster)
{
    string idMetni = idGoster ? $"[{e.Id}] " : "";
    string kontenjanMetni = e.Quota.HasValue ? e.Quota.ToString() : "Sınırsız";
    string tarihMetni = EtkinlikDurumYardımcısı.TarihiBicimlendir(e.StartDate);

    Console.WriteLine($"- {idMetni}{e.Title} | {tarihMetni} | Kontenjan: {kontenjanMetni}");
}
*/
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.AspNetCore.Http;

// 1. UYGULAMA İNŞASI (Builder)
var builder = WebApplication.CreateBuilder(args);

// İleride buraya Controller'ları, Veritabanı bağlantılarını ekleyeceğiz (Dependency Injection).
builder.Services.AddControllers();

// 2. UYGULAMANIN OLUŞTURULMASI (Build)
var app = builder.Build();

// 3. İSTEK AKIŞI YÖNETİMİ (Routing & Middleware)
app.MapControllers(); // Controller'ları sisteme tanıtıyoruz.

// STAJ GÖREVİ: Basit bir Health (Sağlık) Endpoint'i
// Kullanıcı tarayıcıdan kök dizine ("/") girdiğinde bu metin dönecek.
app.MapGet("/", () => "Egitim Portali Web API Ayakta ve Sorunsuz Calisiyor! (Status: 200 OK)");

// 4. UYGULAMAYI AYAĞA KALDIR
app.Run();