using System;
using System.Collections.Generic;
using System.Linq;

namespace EtkinlikProjesi
{
internal class Program
{
static void Main(string[] args)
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
Console.WriteLine(" 3. Duyuruları Listele");
Console.WriteLine(" 4. Etkinlikleri Filtrele ve Sil");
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
Console.WriteLine("─── KONTROL SONUÇLARI ───");
Console.WriteLine("                                          ");
// Kontenjan Kontrolü
if (mevcutKatilimci >= kontenjan)
Console.WriteLine(" - [!] Etkinlik için kontenjan tamamen dolmuştur.");
else if (kontenjan - mevcutKatilimci <= 5)
Console.WriteLine($" - [UYARI] Sadece {kontenjan - mevcutKatilimci} kişilik yer kaldı.");
else
Console.WriteLine(" - [BİLGİ] Etkinlik için yeterli kontenjan bulunmaktadır.");

// Kategori Kontrolü
bool kategoriVarMi = kategoriListesi.Any(k =>
k.Name.ToLower() == etkinlikKategorisi && !k.IsDeleted);

if (kategoriVarMi)
Console.WriteLine(" - [BAŞARILI] Kategori sistemde bulunmaktadır.");
else
Console.WriteLine(" - [!] Bu kategori sistemde bulunmamaktadır.");

Category? secilenKategori = kategoriListesi.FirstOrDefault(k =>
k.Name.ToLower() == etkinlikKategorisi && !k.IsDeleted);

if (secilenKategori != null)
{
if (secilenKategori.IsActive)
Console.WriteLine($" - [BİLGİ] '{secilenKategori.Name}' kategorisi aktiftir.");
else
Console.WriteLine($" - [UYARI] '{secilenKategori.Name}' kategorisi pasiftir.");
}

// Başlık ve Konum Kontrolü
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

Console.WriteLine("\n─── İŞLEM SONUCU ───");
Console.WriteLine("                                          ");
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
Console.WriteLine($" - [{duyuru.PublishDate.ToShortDateString()}] {duyuru.Title} (Öncelik: {duyuru.PriorityLevel})");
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
.Where(e => e.CategoryName == filtreKategori)
.ToList();

Console.WriteLine($"\n─── {filtreKategori.ToUpper()} ETKİNLİKLERİ ───");
Console.WriteLine("                             ");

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

Console.WriteLine("┌─────────────────────────┐");
Console.WriteLine("│ GÜNCEL ETKİNLİK LİSTESİ │");
Console.WriteLine("└─────────────────────────┘\n");

foreach (var etkinlik in etkinlikListesi)
{
Console.WriteLine($" - ID: {etkinlik.Id} | Kategori: {etkinlik.CategoryName} | Başlık: {etkinlik.Title}");
}

break;

case "0":
Console.WriteLine("─── ÇIKIŞ ───");
Console.WriteLine("                                          ");
Console.WriteLine("\n Sistemden çıkılıyor. İyi çalışmalar!");

Environment.Exit(0);

break;

default:
Console.WriteLine(" [HATA] Hatalı seçim! Lütfen menüdeki numaralardan birini girin.");

break;
}

Console.WriteLine("\n───────────────────────────────────────────");
Console.WriteLine("                                          ");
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
}

public class Event
{
public int Id { get; set; }
public string Title { get; set; } = string.Empty;
public string CategoryName { get; set; } = string.Empty;
}
}