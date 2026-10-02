using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace staj_uygulamasi
{
    internal class Program
    {
        private const int StandartKontenjan = 45;

        private static readonly ICategoryRepository _categoryRepository = new InMemoryCategoryRepository();

     
        private static readonly List<Announcement> _duyuruListesi = new();
        private static readonly List<ContactMessage> _contactMessageListesi = new();
        private static readonly List<EventItem> _etkinlikListesi = new()
        {
            new EventItem { Id = 1, Title = "C# Eğitimi", CategoryName = "eğitim" },
            new EventItem { Id = 2, Title = "Yaz Kursu", CategoryName = "sosyal" },
            new EventItem { Id = 3, Title = "Veritabanı Eğitimi", CategoryName = "eğitim" }
        };

        static async Task Main(string[] args)
        {
            bool uygulamaDevamEdiyor = true;

            while (uygulamaDevamEdiyor)
            {
                MenuyuYazdir();
                string secim = Console.ReadLine()?.Trim() ?? string.Empty;
                Console.Clear();

                try
                {
                    switch (secim)
                    {
                        case "1":
                            EtkinlikEkleVeKontrolEtAkisi();
                            break;
                        case "2":
                            DuyuruEkleAkisi();
                            break;
                        case "3":
                            DuyurulariListeleAkisi();
                            break;
                        case "4":
                            EtkinlikFiltreleVeSilAkisi();
                            break;
                        case "5":
                            IletisimMesajiGonderAkisi();
                            break;
                        case "6":
                            IletisimMesajlariniListeleAkisi();
                            break;
                        case "7":
                            await AsyncDuyurulariGetirAkisi();
                            break;
                        case "0":
                            Console.WriteLine("─── ÇIKIŞ ───\nSistemden çıkılıyor.");
                            uygulamaDevamEdiyor = false;
                            break;
                        default:
                            Console.WriteLine(" [HATA] Hatalı seçim! Lütfen menüdeki numaralardan birini girin.");
                            break;
                    }
                }
                catch (ArgumentException ex)
                {
                    Console.WriteLine($"\n [DOĞRULAMA HATASI] {ex.Message}");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"\n [BEKLENMEYEN HATA] {ex.Message}");
                }

                if (uygulamaDevamEdiyor)
                {
                    Console.WriteLine("\n───────────────────────────────────────────");
                    Console.Write(" Ana menüye dönmek için ENTER tuşuna basın...");
                    Console.ReadLine();
                }
            }
        }
        private static void MenuyuYazdir()
        {
            Console.Clear();
            Console.WriteLine("┌──────────────────────────┐");
            Console.WriteLine("│ ETKİNLİK YÖNETİM SİSTEMİ │");
            Console.WriteLine("└──────────────────────────┘\n");
            Console.WriteLine(" 1. Etkinlik Ekle ve Kontrol Et");
            Console.WriteLine(" 2. Yeni Duyuru Ekle");
            Console.WriteLine(" 3. Duyuruları Listele");
            Console.WriteLine(" 4. Etkinlikleri Filtrele ve Sil");
            Console.WriteLine(" 5. İletişim Mesajı Gönder");
            Console.WriteLine(" 6. İletişim Mesajlarını Listele");
            Console.WriteLine(" 7. Duyuruları Getir (Async)");
            Console.WriteLine(" 0. Çıkış\n");
            Console.Write(" Seçiminiz: ");
        }

        private static void EtkinlikEkleVeKontrolEtAkisi()
        {
            Console.WriteLine("│ ETKİNLİK EKLEME VE KONTROL │\n");

            Console.Write(" Etkinlik Başlığı: ");
            string baslik = Console.ReadLine() ?? string.Empty;

            Console.Write(" Etkinlik Tipi (Online/Yüz Yüze): ");
            string tip = Console.ReadLine() ?? string.Empty;

            Console.Write(" Adres veya Bağlantı: ");
            string konum = Console.ReadLine() ?? string.Empty;

            Console.Write(" Kategori (Eğitim, Sosyal, Kültür): ");
            string kategoriAdi = Console.ReadLine() ?? string.Empty;

            int mevcutKatilimci = 40;
            Console.WriteLine($"\n [DURUM] Kategori: {kategoriAdi.ToUpperInvariant()} | Katılımcı: {mevcutKatilimci}/{StandartKontenjan}\n");
            Console.WriteLine("─── KONTROL SONUÇLARI ───\n");

            // 1. Kontenjan Kontrolü
            int kalan = StandartKontenjan - mevcutKatilimci;
            if (kalan <= 0)
                Console.WriteLine(" - [!] Etkinlik için kontenjan tamamen dolmuştur.");
            else if (kalan <= 5)
                Console.WriteLine($" - [UYARI] Sadece {kalan} kişilik yer kaldı.");
            else
                Console.WriteLine(" - [BİLGİ] Etkinlik için yeterli kontenjan bulunmaktadır.");

            // 2. Kategori  Kontrolü
            var secilenKategori = _categoryRepository.GetByName(kategoriAdi);
            if (secilenKategori is not null)
            {
                Console.WriteLine(" - [BAŞARILI] Kategori sistemde bulunmaktadır.");
                Console.WriteLine(secilenKategori.IsActive
                    ? $" - [BİLGİ] '{secilenKategori.Name}' kategorisi aktiftir."
                    : $" - [UYARI] '{secilenKategori.Name}' kategorisi pasiftir.");
            }
            else
            {
                Console.WriteLine(" - [!] Bu kategori sistemde bulunmamaktadır.");
            }

       
            Console.WriteLine(MetinGecerliMi(baslik) ? " - [BAŞARILI] Etkinlik başlığı geçerlidir." : " - [!] Etkinlik başlığı boş bırakılamaz.");
            Console.WriteLine(KonumGecerliMi(tip, konum) ? " - [BAŞARILI] Etkinlik konumu geçerlidir." : " - [!] Etkinlik konumu eksik veya hatalıdır.");
        }

        private static void DuyuruEkleAkisi()
        {
            Console.WriteLine("│ YENİ DUYURU EKLEME │\n");

            Console.Write(" Duyuru Başlığı (En az 5 karakter): ");
            string baslik = Console.ReadLine() ?? string.Empty;

            Console.Write(" Duyuru İçeriği: ");
            string icerik = Console.ReadLine() ?? string.Empty;

            bool baslikVarMi = _duyuruListesi.Any(d => d.Title.Equals(baslik.Trim(), StringComparison.OrdinalIgnoreCase) && !d.IsDeleted);

            Console.WriteLine("\n─── İŞLEM SONUCU ───\n");
            if (baslikVarMi)
            {
                Console.WriteLine(" [!] Bu başlıkta bir duyuru zaten sistemde var.");
                return;
            }

            var yeniDuyuru = new Announcement(_duyuruListesi.Count + 1, baslik, icerik, "Acil");
            _duyuruListesi.Add(yeniDuyuru);

            Console.WriteLine(" [BAŞARILI] Duyuru sisteme eklendi.");
            Console.WriteLine($" [BİLGİ] ID: {yeniDuyuru.Id} | Başlık: {yeniDuyuru.Title} | Öncelik: {yeniDuyuru.PriorityLevel}");
        }

        private static void DuyurulariListeleAkisi()
        {
            Console.WriteLine("│ DUYURU LİSTESİ │\n");

            var aktifDuyurular = _duyuruListesi.Where(d => !d.IsDeleted).ToList();
            if (!aktifDuyurular.Any())
            {
                Console.WriteLine(" [!] Sistemde henüz duyuru bulunmamaktadır.");
                return;
            }

            foreach (var duyuru in aktifDuyurular)
            {
                Console.WriteLine($" - {duyuru.Title} | {duyuru.PublishDate:dd.MM.yyyy} | {duyuru.PriorityLevel}");
            }
        }

        private static void EtkinlikFiltreleVeSilAkisi()
        {
            Console.WriteLine("│ KATEGORİ FİLTRELEME VE SİLME │\n");

            Console.Write(" Filtrelemek istediğiniz kategori adı (Eğitim/Sosyal/Kültür): ");
            string filtreKategori = Console.ReadLine()?.Trim() ?? string.Empty;

            var filtrelenmis = _etkinlikListesi
                .Where(e => e.CategoryName.Equals(filtreKategori, StringComparison.OrdinalIgnoreCase))
                .ToList();

            Console.WriteLine($"\n─── {filtreKategori.ToUpperInvariant()} ETKİNLİKLERİ ───\n");
            if (filtrelenmis.Any())
            {
                foreach (var ev in filtrelenmis)
                {
                    Console.WriteLine($" - ID: {ev.Id} | Başlık: {ev.Title}");
                }
            }
            else
            {
                Console.WriteLine(" [!] Bu kategoriye ait etkinlik bulunamadı.");
            }

            Console.Write("\n Silmek istediğiniz etkinliğin ID'sini girin (İptal için Enter): ");
            if (int.TryParse(Console.ReadLine(), out int silinecekId))
            {
                var silinecek = _etkinlikListesi.FirstOrDefault(e => e.Id == silinecekId);
                if (silinecek is not null)
                {
                    _etkinlikListesi.Remove(silinecek);
                    Console.WriteLine($"\n [BAŞARILI] '{silinecek.Title}' silindi.");
                }
                else
                {
                    Console.WriteLine("\n [!] Bu ID'ye sahip etkinlik bulunamadı.");
                }
            }

            Console.WriteLine("\n│ GÜNCEL ETKİNLİK LİSTESİ │");
            foreach (var ev in _etkinlikListesi)
            {
                Console.WriteLine($" - ID: {ev.Id} | Kategori: {ev.CategoryName} | Başlık: {ev.Title}");
            }
        }

        private static void IletisimMesajiGonderAkisi()
        {
            Console.WriteLine("│ İLETİŞİM MESAJI GÖNDER │\n");

            Console.Write(" Adınız Soyadınız: ");
            string adSoyad = Console.ReadLine() ?? string.Empty;

            Console.Write(" E-posta Adresiniz: ");
            string eposta = Console.ReadLine() ?? string.Empty;

            Console.Write(" Konu (İsteğe bağlı): ");
            string? konu = Console.ReadLine();

            Console.Write(" Mesajınız: ");
            string mesajIcerik = Console.ReadLine() ?? string.Empty;

            var yeniMesaj = new ContactMessage(_contactMessageListesi.Count + 1, adSoyad, eposta, mesajIcerik, konu);
            _contactMessageListesi.Add(yeniMesaj);

            Console.WriteLine("\n [BAŞARILI] İletişim mesajınız başarıyla gönderildi.");
        }

        private static void IletisimMesajlariniListeleAkisi()
        {
            Console.WriteLine("│ GELEN İLETİŞİM MESAJLARI │\n");

            if (!_contactMessageListesi.Any())
            {
                Console.WriteLine(" [!] Sistemde henüz kayıtlı iletişim mesajı bulunmamaktadır.");
                return;
            }

            foreach (var mesaj in _contactMessageListesi)
            {
                string konuGorunum = string.IsNullOrWhiteSpace(mesaj.Subject) ? "(Konu Yok)" : mesaj.Subject;
                Console.WriteLine($" - ID: {mesaj.Id} | Gönderen: {mesaj.FullName} ({mesaj.Email}) | Konu: {konuGorunum} | Tarih: {mesaj.CreatedAt:dd.MM.yyyy}");
                Console.WriteLine($"   Mesaj: {mesaj.Message}\n");
            }
        }

        private static async Task AsyncDuyurulariGetirAkisi()
        {
            Console.WriteLine("│ DUYURU SERVİSİ (ASENKRON) │\n");
            Console.WriteLine(" [BİLGİ] Veriler yükleniyor, lütfen bekleyin...");

            var asyncDuyurular = await FetchExternalAnnouncementsAsync();

            Console.WriteLine("\n─── YÜKLEME TAMAMLANDI ───\n");
            foreach (var duyuru in asyncDuyurular)
            {
                Console.WriteLine($" - {duyuru}");
            }
        }

        private static bool MetinGecerliMi(string? metin) => !string.IsNullOrWhiteSpace(metin);

        private static bool KonumGecerliMi(string? tip, string? detay)
        {
            return !string.IsNullOrWhiteSpace(tip) && !string.IsNullOrWhiteSpace(detay);
        }

        private static async Task<List<string>> FetchExternalAnnouncementsAsync()
        {
            await Task.Delay(1000); 
            return new List<string>
            {
                "Duyuru 1: C# eğitimi için kayıtlar başladı.",
                "Duyuru 2: Veritabanı eğitimi için kayıtlar başladı."
            };
        }
    }

    public class EventItem
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string CategoryName { get; set; } = string.Empty;
    }
}