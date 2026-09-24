static bool BaslikKontrol(string baslik)
{
    return !string.IsNullOrWhiteSpace(baslik);
}

static bool KonumKontrol(string konum)
{
    return !string.IsNullOrWhiteSpace(konum);
}

const int kontenjan = 45;

Console.Write("Etkinlik başlığını giriniz: ");
var etkinlik_basligi = Console.ReadLine();

Console.Write("Etkinlik konumunu giriniz: ");
var etkinlik_konumu = Console.ReadLine();

Console.Write("Etkinlik kategorisini seçiniz: ");
var etkinlik_kategorisi = Console.ReadLine().ToLower();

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

if (KonumKontrol(etkinlik_konumu))
{
    Console.WriteLine("Etkinlik konumu geçerlidir.");
}
else
{
    Console.WriteLine("Etkinlik konumu boş bırakılamaz.");
}