using System;

namespace EtkinlikProjesi
{
    class Program
    {
        static void Main(string[] args)
        {
            const int kontenjan = 45;
            Console.Write("Etkinlik başlığını giriniz: ");
            var etkinlik_basligi = Console.ReadLine();
            Console.Write("Etkinlik tipini giriniz (Online / Yüz Yüze): ");
            var etkinlik_tipi = Console.ReadLine();
            Console.Write("Adres veya Bağlantı Linkini giriniz: ");
            var etkinlik_konum_detayi = Console.ReadLine();

            Console.Write("Etkinlik kategorisini seçiniz: ");
            var etkinlik_kategorisi = Console.ReadLine()?.ToLower();
            var mevcut_katılımcı = 40;
            Console.WriteLine("---- ETKİNLİK YÖNETİM SİSTEMİ ----");
            Console.WriteLine($"Kategori: {etkinlik_kategorisi}");
            Console.WriteLine($"Mevcut Durum: {mevcut_katılımcı}/{kontenjan}");

            if (mevcut_katılımcı >= kontenjan)
            {
                Console.WriteLine("Etkinlik için kontenjan tamamen dolmuştur.");
            }
            else if (kontenjan - mevcut_katılımcı <= 5)
            {
                int kalan_kontenjan = kontenjan - mevcut_katılımcı;
                Console.WriteLine($"Uyarı: Etkinlik için {kalan_kontenjan} kişilik yer kaldı!");
            }
            else
            {
                Console.WriteLine("Kayıtlar devam ediyor.");
            }
            switch (etkinlik_kategorisi)
            {
                case "eğitim":
                    Console.WriteLine("Eğitim kategorisindeki etkinlik seçilmiştir.");
                    break;
                case "sosyal":
                    Console.WriteLine("Sosyal faaliyetler kategorisindeki etkinlik seçilmiştir.");
                    break;
                case "kültür":
                    Console.WriteLine("Kültürel faaliyetler kategorisindeki etkinlik seçilmiştir.");
                    break;
                default:
                    Console.WriteLine("Geçerli bir kategori seçilmemiştir.");
                    break;
            }
            if (BaslikKontrol(etkinlik_basligi))
            {
                Console.WriteLine("Etkinlik başlığı geçerlidir.");
            }
            else
            {
                Console.WriteLine("Etkinlik başlığı boş bırakılamaz.");
            }

            if (KonumKontrol(etkinlik_tipi, etkinlik_konum_detayi))
            {
                Console.WriteLine("Etkinlik konumu geçerlidir.");
            }
            else
            {
                Console.WriteLine("Etkinlik konumu eksik veya hatalıdır.");
            }
            Category secilenKategori = new Category();
            secilenKategori.Id = 1;
            secilenKategori.Name = "eğitim";
            secilenKategori.IsActive = true;
            secilenKategori.IsDeleted = false;

            if (secilenKategori.IsActive)
            {
                Console.WriteLine($"{secilenKategori.Name} kategorisi şu anda aktiftir ve kullanıma açıktır.");
            }
            else
            {
                Console.WriteLine($"{secilenKategori.Name} kategorisi pasif durumdadır.");
            }

            Announcement duyuru = new Announcement();
            duyuru.Id = 101;
            duyuru.Title = "Yeni Etkinlik Duyurusu";
            duyuru.Content = "Backend ve Frontend eğitimleri için kayıtlar başlamıştır.";
            duyuru.PriorityLevel = "Acil";
            duyuru.IsDeleted = false;

            Console.WriteLine($"Duyuru: {duyuru.Title} - Öncelik: {duyuru.PriorityLevel}");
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
    public class Category
    {
        public int Id { get; set; }
        public string Name { get; set; }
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
        public int Id { get; set; }
        public string Title { get; set; }
        public string Content { get; set; }
        public DateTime PublishDate { get; set; }
        public string PriorityLevel { get; set; }
        public bool IsDeleted { get; set; }
        public Announcement()
        {
            PublishDate = DateTime.Now;
            IsDeleted = false;
        }
    }
}