using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace EtkinlikProjesi
{
internal class Program
{
    static async Task Main(string[] args)
    {
        const int kontenjan = 45;

        // --- Veri Listeleri ---
        List<Category> kategoriListesi = new List<Category>()
{
new Category { Id = 1, Name = "Eğitim", IsActive = true, IsDeleted = false },
new Category { Id = 2, Name = "Sosyal", IsActive = true, IsDeleted = false },
new Category { Id = 3, Name = "Kültür", IsActive = false, IsDeleted = false }
};

        List<Announcement> duyuruListesi = new List<Announcement>();
        List<ContactMessage> contactMessageListesi = new List<ContactMessage>();

        List<Event> etkinlikListesi = new List<Event>()
{
new Event { Id = 1, Title = "C# Eğitimi", CategoryName = "eğitim" },
new Event { Id = 2, Title = "Yaz Kursu", CategoryName = "sosyal" },
new Event { Id = 3, Title = "Veritabanı Eğitimi", CategoryName = "eğitim" }
};

bool uygulamaDevamEdiyor = true;

while (uygulamaDevamEdiyor)
{
Console.Clear();
Console.WriteLine("┌──────────────────────────┐");
Console.WriteLine("│ ETKİNLİK YÖNETİM SİSTEMİ │");
Console.WriteLine("└──────────────────────────┘\n");

Console.WriteLine(" 1. Etkinlik Ekle ve Kontrol Et");
Console.WriteLine(" 2. Yeni Duyuru Ekle");
Console.WriteLine(" 3. Duyuruları Listele (Normal)");
Console.WriteLine(" 4. Etkinlikleri Filtrele ve Sil");
Console.WriteLine(" 5. İletişim Mesajı Gönder");
Console.WriteLine(" 6. İletişim Mesajlarını Listele");
Console.WriteLine(" 7. Duyuruları Getir");
Console.WriteLine(" 0. Çıkış\n");
Console.Write(" Seçiminiz: ");

string secim = Console.ReadLine() ?? string.Empty;
Console.Clear();

switch (secim)
{
case "1":
    Console.WriteLine("┌────────────────────────────┐");
    Console.WriteLine("│ ETKİNLİK EKLEME VE KONTROL │");
    Console.WriteLine("└────────────────────────────┘\n");

    Console.Write(" Etkinlik Başlığı: ");
    string etkinlikBasligi = Console.ReadLine() ?? string.Empty;

    Console.Write(" Etkinlik Tipi (Online/Yüz Yüze): ");
    string etkinlikTipi = Console.ReadLine() ?? string.Empty;

    Console.Write(" Adres veya Bağlantı: ");
    string etkinlikKonumDetayi = Console.ReadLine() ?? string.Empty;

    Console.Write(" Kategori (Eğitim, Sosyal, Kültür): ");
    string etkinlikKategorisi = Console.ReadLine()?.ToLower() ?? string.Empty;

    int mevcutKatilimci = 40;

    Console.WriteLine($"\n [DURUM] Kategori: {etkinlikKategorisi.ToUpper()} | Katılımcı: {mevcutKatilimci}/{kontenjan}\n");
    Console.WriteLine("─── KONTROL SONUÇLARI ───\n");

    if (mevcutKatilimci >= kontenjan)
        Console.WriteLine(" - [!] Etkinlik için kontenjan tamamen dolmuştur.");
    else if (kontenjan - mevcutKatilimci <= 5)
        Console.WriteLine($" - [UYARI] Sadece {kontenjan - mevcutKatilimci} kişilik yer kaldı.");
    else
        Console.WriteLine(" - [BİLGİ] Etkinlik için yeterli kontenjan bulunmaktadır.");

    bool kategoriVarMi = kategoriListesi.Any(k => k.Name.ToLower() == etkinlikKategorisi && !k.IsDeleted);

    if (kategoriVarMi)
        Console.WriteLine(" - [BAŞARILI] Kategori sistemde bulunmaktadır.");
    else
        Console.WriteLine(" - [!] Bu kategori sistemde bulunmamaktadır.");

    Category? secilenKategori = kategoriListesi.FirstOrDefault(k => k.Name.ToLower() == etkinlikKategorisi && !k.IsDeleted);

    if (secilenKategori != null)
    {
        if (secilenKategori.IsActive)
            Console.WriteLine($" - [BİLGİ] '{secilenKategori.Name}' kategorisi aktiftir.");
        else
            Console.WriteLine($" - [UYARI] '{secilenKategori.Name}' kategorisi pasiftir.");
    }

    if (BaslikKontrol(etkinlikBasligi))
        Console.WriteLine(" - [BAŞARILI] Etkinlik başlığı geçerlidir.");
    else
        Console.WriteLine(" - [!] Etkinlik başlığı boş bırakılamaz.");

    if (KonumKontrol(etkinlikTipi, etkinlikKonumDetayi))
        Console.WriteLine(" - [BAŞARILI] Etkinlik konumu geçerlidir.");
    else
        Console.WriteLine(" - [!] Etkinlik konumu eksik veya hatalıdır.");

    break;

case "2":
    Console.WriteLine("┌────────────────────┐");
    Console.WriteLine("│ YENİ DUYURU EKLEME │");
    Console.WriteLine("└────────────────────┘\n");

    Console.Write(" Duyuru Başlığı (En az 5 karakter): ");
    string duyuruBaslik = Console.ReadLine() ?? string.Empty;

    Console.Write(" Duyuru İçeriği: ");
    string duyuruIcerik = Console.ReadLine() ?? string.Empty;

    bool baslikKullanimdaMi = duyuruListesi.Any(d =>
    d.Title.ToLower() == duyuruBaslik.ToLower() && !d.IsDeleted);

    Console.WriteLine("\n─── İŞLEM SONUCU ───\n");

    if (baslikKullanimdaMi)
    {
        Console.WriteLine(" [!] Bu başlıkta bir duyuru zaten var.");
    }
    else
    {
        try
        {
            Announcement duyuru = new Announcement(duyuruListesi.Count + 1);

            duyuru.Title = duyuruBaslik;
            duyuru.Content = duyuruIcerik;
            duyuru.PriorityLevel = "Acil";

            duyuruListesi.Add(duyuru);

            Console.WriteLine(" [BAŞARILI] Duyuru sisteme eklendi.");
            Console.WriteLine($" [BİLGİ] ID: {duyuru.Id} | Başlık: {duyuru.Title} | Öncelik: {duyuru.PriorityLevel}");
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine($" [KAYIT HATASI] {ex.Message}");
        }
    }

    break;

case "3":
    Console.WriteLine("┌────────────────┐");
    Console.WriteLine("│ DUYURU LİSTESİ │");
    Console.WriteLine("└────────────────┘\n");

    var duyuruBilgileri = duyuruListesi
    .Where(d => !d.IsDeleted)
    .Select(d => new
    {
        d.Id,
        d.Title,
        d.PriorityLevel,
        d.PublishDate
    })
    .ToList();

    if (duyuruBilgileri.Any())
    {
        foreach (var duyuru in duyuruBilgileri)
        {
            Console.WriteLine($" - {duyuru.Title} | {duyuru.PublishDate.ToShortDateString()} | {duyuru.PriorityLevel}");
        }
    }
    else
    {
        Console.WriteLine(" [!] Sistemde henüz duyuru bulunmamaktadır.");
    }

    break;

case "4":
    Console.WriteLine("┌─────────────────────┐");
    Console.WriteLine("│ KATEGORİ FİLTRELEME │");
    Console.WriteLine("└─────────────────────┘\n");

    Console.Write(" Filtrelemek istediğiniz kategori adı (Eğitim/Sosyal/Kültür): ");
    string filtreKategori = Console.ReadLine()?.ToLower() ?? string.Empty;

    var filtrelenmisListe = etkinlikListesi
    .Where(e => e.CategoryName == filtreKategori).ToList();
    

    Console.WriteLine($"\n─── {filtreKategori.ToUpper()} ETKİNLİKLERİ ───\n");

    if (filtrelenmisListe.Any())
    {
        foreach (var etkinlik in filtrelenmisListe)
        {
            Console.WriteLine($" - ID: {etkinlik.Id} | Başlık: {etkinlik.Title}");
        }
    }
    else
    {
        Console.WriteLine(" [!] Bu kategoriye ait etkinlik bulunamadı.");
    }

    Console.Write("\n Silmek istediğiniz etkinliğin ID'sini girin (İptal için Enter'a basın): ");

    if (int.TryParse(Console.ReadLine(), out int silinecekId))
    {
        var silinecekEtkinlik = etkinlikListesi.FirstOrDefault(e => e.Id == silinecekId);

        if (silinecekEtkinlik != null)
        {
            etkinlikListesi.Remove(silinecekEtkinlik);
            Console.WriteLine($"\n [BAŞARILI] '{silinecekEtkinlik.Title}' silindi.");
        }
        else
        {
            Console.WriteLine("\n [!] Bu ID'ye sahip etkinlik bulunamadı.");
        }
    }

    Console.WriteLine("\n┌─────────────────────────┐");
    Console.WriteLine("  │ GÜNCEL ETKİNLİK LİSTESİ │");
    Console.WriteLine("  └─────────────────────────┘\n");

    foreach (var etkinlik in etkinlikListesi)
    {
        Console.WriteLine($" - ID: {etkinlik.Id} | Kategori: {etkinlik.CategoryName} | Başlık: {etkinlik.Title}");
    }

    break;

case "5":
    Console.WriteLine("┌────────────────────────┐");
    Console.WriteLine("│ İLETİŞİM MESAJI GÖNDER │");
    Console.WriteLine("└────────────────────────┘\n");

    Console.Write(" Adınız Soyadınız: ");
    string adSoyad = Console.ReadLine() ?? string.Empty;

    Console.Write(" E-posta Adresiniz: ");
    string eposta = Console.ReadLine() ?? string.Empty;

    Console.Write(" Konu (İsteğe bağlı): ");
    string? konu = Console.ReadLine();

    Console.Write(" Mesajınız: ");
    string mesajIcerik = Console.ReadLine() ?? string.Empty;

    try
    {
        ContactMessage yeniMesaj = new ContactMessage(contactMessageListesi.Count + 1)
        {
            FullName = adSoyad,
            Email = eposta,
            Subject = string.IsNullOrWhiteSpace(konu) ? null : konu,
            Message = mesajIcerik
        };

        contactMessageListesi.Add(yeniMesaj);

        Console.WriteLine("\n [BAŞARILI] İletişim mesajınız başarıyla gönderildi.");
    }
    catch (ArgumentException ex)
    {
        Console.WriteLine($"\n [KAYIT HATASI] {ex.Message}");
    }

    break;

case "6":
    Console.WriteLine("┌───────────────────────────┐");
    Console.WriteLine("│ GELEN İLETİŞİM MESAJLARI  │");
    Console.WriteLine("└───────────────────────────┘\n");

    if (contactMessageListesi.Any())
    {
        foreach (var mesaj in contactMessageListesi)
        {
            string konuGorunum = string.IsNullOrEmpty(mesaj.Subject)
            ? "(Konu Yok)"
            : mesaj.Subject;

            Console.WriteLine($" - ID: {mesaj.Id} | Gönderen: {mesaj.FullName} ({mesaj.Email}) | Konu: {konuGorunum} | Tarih: {mesaj.CreatedAt.ToShortDateString()}");
            Console.WriteLine($"   Mesaj: {mesaj.Message}\n");
        }
    }
    else
    {
        Console.WriteLine(" [!] Sistemde henüz kayıtlı iletişim mesajı bulunmamaktadır.");
    }

    break;

case "7":
    Console.WriteLine("┌──────────────────┐");
    Console.WriteLine("│  DUYURU SERVİSİ  │");
    Console.WriteLine("└──────────────────┘\n");
    

  
    List<string> asyncDuyurular = await GetAnnouncementsAsync();

    Console.WriteLine("\n─── YÜKLEME TAMAMLANDI ───\n");
    foreach (var duyuru in asyncDuyurular)
    {
        Console.WriteLine($" - {duyuru}");
    }
    break;

case "0":
    Console.WriteLine("─── ÇIKIŞ ───\n");
    Console.WriteLine("Sistemden çıkılıyor.");

    Environment.Exit(0);

    break;

default:
    Console.WriteLine(" [HATA] Hatalı seçim! Lütfen listedeki numaralardan birini girin.");
    break;
}

Console.WriteLine("\n───────────────────────────────────────────");
Console.WriteLine(" Ana menüye dönmek için ENTER tuşuna basın...");
Console.ReadLine();
}
}

    static bool BaslikKontrol(string baslik)
    {
        return !string.IsNullOrWhiteSpace(baslik);
    }

    static bool KonumKontrol(string tip, string detay)
    {
        return !string.IsNullOrWhiteSpace(tip) && !string.IsNullOrWhiteSpace(detay);
    }

    public static async Task<List<string>> GetAnnouncementsAsync()
    {
        await Task.Delay(1000);
        List<string> announcements = new List<string>
    {
    
        "Duyuru 2: Kayıtlar başladı",
    
    };
        return announcements;
    }

}

public class Event
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string CategoryName { get; set; } = string.Empty;
}
}