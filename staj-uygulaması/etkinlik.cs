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

            List<Category> kategoriListesi = new List<Category>()
            {
                new Category { Id = 1, Name = "Eğitim", IsActive = true, IsDeleted = false },
                new Category { Id = 2, Name = "Sosyal", IsActive = true, IsDeleted = false },
                new Category { Id = 3, Name = "Kültür", IsActive = false, IsDeleted = false }
            };

            List<Announcement> duyuruListesi = new List<Announcement>();

            Console.WriteLine("\n========== ETKİNLİK YÖNETİM SİSTEMİ ==========\n");

            Console.Write("> Etkinlik başlığını giriniz: ");
            var etkinlikBasligi = Console.ReadLine() ?? string.Empty;

            Console.Write("> Etkinlik tipini giriniz (Online / Yüz Yüze): ");
            var etkinlikTipi = Console.ReadLine() ?? string.Empty;

            Console.Write("> Adres veya Bağlantı Linkini giriniz: ");
            var etkinlikKonumDetayi = Console.ReadLine() ?? string.Empty;

            Console.Write("> Etkinlik kategorisini seçiniz (Eğitim, Sosyal, Kültür vb.): ");
            var etkinlikKategorisi = Console.ReadLine()?.ToLower() ?? string.Empty;

            var mevcutKatilimci = 40;
            Console.WriteLine($"\n  [ Kategori: {etkinlikKategorisi} | Mevcut Durum: {mevcutKatilimci}/{kontenjan} ]\n");

            if (mevcutKatilimci >= kontenjan)
            {
                Console.WriteLine("  -> Etkinlik için kontenjan tamamen dolmuştur.");
            }
            else if (kontenjan - mevcutKatilimci <= 5)
            {
                Console.WriteLine($"  -> Uyarı: Etkinlik için {kontenjan - mevcutKatilimci} kişilik yer kaldı!");
            }
            else
            {
                Console.WriteLine("  -> Etkinlik için yeterli kontenjan bulunmaktadır.");
            }

            Console.WriteLine();

            switch (etkinlikKategorisi)
            {
                case "eğitim":
                    Console.WriteLine("  => Eğitim kategorisindeki etkinlik seçilmiştir.");
                    break;
                case "sosyal":
                    Console.WriteLine("  => Sosyal faaliyetler kategorisindeki etkinlik seçilmiştir.");
                    break;
                case "kültür":
                    Console.WriteLine("  => Kültürel faaliyetler kategorisindeki etkinlik seçilmiştir.");
                    break;
                default:
                    Console.WriteLine("  => Geçerli veya bilinen bir kategori seçilmemiştir.");
                    break;
            }

            Console.WriteLine(BaslikKontrol(etkinlikBasligi) ? "\n  [+] Etkinlik başlığı geçerlidir." : "\n  [-] Hata: Etkinlik başlığı boş bırakılamaz.");
            Console.WriteLine(KonumKontrol(etkinlikTipi, etkinlikKonumDetayi) ? "  [+] Etkinlik konumu geçerlidir.\n" : "  [-] Hata: Etkinlik konumu eksik veya hatalıdır.\n");

            // KATEGORİ SORGUSU (FirstOrDefault )
            var secilenKategori = kategoriListesi.FirstOrDefault(k => k.Name.ToLower() == etkinlikKategorisi && !k.IsDeleted);

            if (secilenKategori != null)
            {
                Console.WriteLine(secilenKategori.IsActive
                    ? $"  [*] {secilenKategori.Name} kategorisi şu anda aktif durumdadır."
                    : $"  [*] {secilenKategori.Name} kategorisi pasif durumdadır.");
            }
            else
            {
                Console.WriteLine("  [-] Geçerli veya aktif bir kategori bulunamadı.");
            }

            Console.WriteLine("\n========== YENİ DUYURU OLUŞTUR ==========\n");
            Console.Write("> Duyuru başlığını giriniz: ");
            var duyuruBaslik = Console.ReadLine() ?? string.Empty;

            Console.Write("> Duyuru içeriğini giriniz: ");
            var duyuruIcerik = Console.ReadLine() ?? string.Empty;

            // DUYURU SORGUSU (Any)
            bool baslikKullanimdaMi = duyuruListesi.Any(d => d.Title.ToLower() == duyuruBaslik.ToLower() && !d.IsDeleted);

            if (baslikKullanimdaMi)
            {
                Console.WriteLine("  [-] Hata: Bu başlıkta bir duyuru zaten mevcut!");
            }
            else
            {
                try
                {
                    Announcement duyuru = new Announcement(101)
                    {
                        Title = duyuruBaslik,
                        Content = duyuruIcerik,
                        PriorityLevel = "Acil"
                    };
                    duyuruListesi.Add(duyuru);
                    Console.WriteLine($"\n  [+] Başarılı! Duyuru eklendi: {duyuru.Title} | Öncelik: {duyuru.PriorityLevel}");
                }
                catch (ArgumentException ex)
                {
                    Console.WriteLine($"\n  [-] Duyuru Eklenemedi! Hata: {ex.Message}");
                }
            }

            Console.WriteLine("\n========== ETKİNLİK LİSTESİ YÖNETİMİ ==========\n");
            List<Event> etkinlikListesi = new List<Event>()
            {
                new Event { Id = 1, Title = "C# eğitimi", CategoryName = "eğitim" },
                new Event { Id = 2, Title = "Yaz kursu", CategoryName = "sosyal" },
                new Event { Id = 3, Title = "Veritabanı Eğitimi", CategoryName = "eğitim" },
            };

            Console.Write("> Filtrelemek istediğiniz kategoriyi yazın (örn: eğitim, sosyal, kültür): ");
            string filtreKategori = Console.ReadLine()?.ToLower() ?? string.Empty;

            var filtrelenmisListe = etkinlikListesi.Where(e => e.CategoryName == filtreKategori).ToList();

            Console.WriteLine($"\n========== {filtreKategori.ToUpper()} KATEGORİSİNDEKİ ETKİNLİKLER ==========\n");

            if (filtrelenmisListe.Any())
            {
                foreach (var e in filtrelenmisListe)
                {
                    Console.WriteLine($"  - ID: {e.Id} | Başlık: {e.Title}");
                }
            }
            else
            {
                Console.WriteLine("  [-] Bu kategoriye ait etkinlik bulunamadı.");
            }

            Console.Write("\n========== ETKİNLİK SİLME ==========\n\n> Silmek istediğiniz etkinliğin ID'sini girin: ");

            // ETKİNLİK SİLME İŞLEMİ (FirstOrDefault )
            if (int.TryParse(Console.ReadLine(), out int silinecekId))
            {
                var silinecekEtkinlik = etkinlikListesi.FirstOrDefault(e => e.Id == silinecekId);

                if (silinecekEtkinlik != null)
                {
                    etkinlikListesi.Remove(silinecekEtkinlik);
                    Console.WriteLine($"\n  [+] Başarılı: '{silinecekEtkinlik.Title}' sistemden silindi!");
                }
                else
                {
                    Console.WriteLine("\n  [-] Hata: Belirtilen ID'ye sahip bir etkinlik bulunamadı.");
                }
            }

            Console.WriteLine("\n========== GÜNCEL ETKİNLİK LİSTESİ ==========\n");
            foreach (var e in etkinlikListesi)
            {
                Console.WriteLine($"  - ID: {e.Id} | Başlık: {e.Title} | Kategori: {e.CategoryName}");
            }

            Console.WriteLine("\n========== GÜNCEL DUYURU BAŞLIKLARI ==========\n");

            // DUYURU SORGUSU (Select Kalıbı)
            var sadeceBasliklar = duyuruListesi
                .Where(d => !d.IsDeleted)
                .Select(d => d.Title)
                .ToList();

            if (sadeceBasliklar.Any())
            {
                foreach (var baslik in sadeceBasliklar)
                {
                    Console.WriteLine($"  - {baslik}");
                }
            }
            else
            {
                Console.WriteLine("  [-] Sistemde hiç duyuru bulunmamaktadır.");
            }

            Console.ReadLine();
        }

        static bool BaslikKontrol(string baslik) => !string.IsNullOrWhiteSpace(baslik);

        static bool KonumKontrol(string tip, string detay) => !string.IsNullOrWhiteSpace(tip) && !string.IsNullOrWhiteSpace(detay);
    }

    public class Event
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string CategoryName { get; set; } = string.Empty;
    }

    public class Category
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public bool IsActive { get; set; }
        public bool IsDeleted { get; set; }

        public Category()
        {
            IsActive = true;
            IsDeleted = false;
        }
    }

    public class Announcement
    {
        private string _title = string.Empty;
        private string _content = string.Empty;
        private DateTime _publishDate;

        public int Id { get; private set; }
        public string PriorityLevel { get; set; } = string.Empty;
        public bool IsDeleted { get; set; }

        public string Title
        {
            get => _title;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Duyuru başlığı boş bırakılamaz.");

                if (value.Length > 100)
                    throw new ArgumentException("Duyuru başlığı 100 karakterden uzun olamaz.");

                _title = value;
            }
        }

        public string Content
        {
            get => _content;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Duyuru içeriği boş bırakılamaz.");

                if (value.Length < 10)
                    throw new ArgumentException("Duyuru içeriği en az 10 karakter olmalıdır.");

                _content = value;
            }
        }

        public DateTime PublishDate
        {
            get => _publishDate;
            set
            {
                if (value.Date < DateTime.Now.Date)
                    throw new ArgumentException("Yayınlanma tarihi geçmiş bir tarih olamaz.");

                _publishDate = value;
            }
        }

        public Announcement(int id)
        {
            Id = id;
            PublishDate = DateTime.Now;
            IsDeleted = false;
        }
    }
}