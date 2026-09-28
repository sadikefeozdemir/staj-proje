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

Console.WriteLine($"=== Sistemde Kayıtlı Etkinlikler (Toplam: {etkinlikListesi.Count}) ===");

foreach (Etkinlik siradakiEtkinlik in etkinlikListesi)
{
    Console.WriteLine($"- [{siradakiEtkinlik.Id}] {siradakiEtkinlik.Baslik}");
    Console.WriteLine($"  Tarih: {EtkinlikDurumYardımcısı.TarihiBicimlendir(siradakiEtkinlik.Tarih)} | Kontenjan: {siradakiEtkinlik.Kontenjan}");
    Console.WriteLine(); 
}

Dictionary<int, Etkinlik> etkinlikSozlugu = new Dictionary<int, Etkinlik>();

etkinlikSozlugu.Add(etkinlik1.Id, etkinlik1);
etkinlikSozlugu.Add(etkinlik2.Id, etkinlik2);

Etkinlik arananEtkinlik = etkinlikSozlugu[2];
Console.WriteLine($"\n--- Sözlük Araması ---");
Console.WriteLine($"2 ID'li Etkinlik Bulundu: {arananEtkinlik.Baslik}");
Console.WriteLine("\n=== Yaklaşan Etkinlikler ===");

var yaklasanEtkinlikler = etkinlikListesi
    .Where(e => e.Tarih > DateTime.UtcNow)
    .OrderBy(e => e.Tarih)
    .ToList();

foreach (Etkinlik siradaki in yaklasanEtkinlikler)
{
    Console.WriteLine($"- {siradaki.Baslik} | Kontenjan: {siradaki.Kontenjan}");
}

Console.WriteLine("\n=== Kontenjanı 30'dan Büyük Olan Etkinlikler ===");

var kalabalikEtkinlikler = etkinlikListesi.Where(e => e.Kontenjan > 30).ToList();

foreach (Etkinlik e in kalabalikEtkinlikler)
{
    Console.WriteLine($"- {e.Baslik} | Kapasite: {e.Kontenjan} kişi");
}

Console.WriteLine("\n=== ID'si 2 Olan Etkinlikler ===");

var arananEtkinlik1 = etkinlikListesi.FirstOrDefault(e => e.Id == 2);

if (arananEtkinlik1 != null)
{
    Console.WriteLine($"Nokta Atışı Bulunan: {arananEtkinlik1.Baslik}");
}
else
{
    Console.WriteLine("Sistemde 2 ID numarasına sahip bir etkinlik bulunamadı.");
}

Console.WriteLine("\n=== Boş yeri kalmayan etkinlikler ===");

bool doluEtkinlikVarMi = etkinlikListesi.Any(e => e.Kontenjan <= 0);

if (doluEtkinlikVarMi)
{
    Console.WriteLine("Dikkat: Sistemde kontenjanı dolmuş etkinlikler var.");
}
else
{
    Console.WriteLine("Tüm etkinliklerde boş yer bulunuyor.");
}

Console.WriteLine("\n=== Sadece etkinlik isimleri ===");

List<string> sadeceBasliklar = etkinlikListesi.Select(e => e.Baslik).ToList();

foreach (string baslik in sadeceBasliklar)
{
    Console.WriteLine($"- İsim: {baslik}");
}

Console.WriteLine("\n=== Özel Filtreli Liste ===");

List<string> ozelFiltreliListe = etkinlikListesi
    .Where(e => e.Kontenjan > 20)
    .OrderBy(e => e.Baslik)
    .Select(e => e.Baslik)
    .ToList();

foreach (string isim in ozelFiltreliListe)
{
    Console.WriteLine($"- İsim: {isim}");
}