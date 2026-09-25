using EgitimPortali.Core;

// Eski dağınık değişkenler silindi, yerine gerçek "Nesne" geldi:
Etkinlik yeniEtkinlik = new Etkinlik();

yeniEtkinlik.Id = 1;
yeniEtkinlik.Baslik = "C# Nesne Tabanlı Modelleme Atölyesi";
yeniEtkinlik.Tarih = DateTime.UtcNow.AddDays(2);
yeniEtkinlik.Kontenjan = 40;

Console.WriteLine("=== ETKİNLİK DETAYLARI ===");
Console.WriteLine($"Etkinlik ID  : {yeniEtkinlik.Id}");
Console.WriteLine($"Başlık       : {yeniEtkinlik.Baslik}");
Console.WriteLine($"Tarih        : {EtkinlikDurumYardımcısı.TarihiBicimlendir(yeniEtkinlik.Tarih)}");
Console.WriteLine($"Durum        : {EtkinlikDurumYardımcısı.DurumEtiketiAl(yeniEtkinlik.Tarih)}");
Console.WriteLine($"Kontenjan    : {yeniEtkinlik.Kontenjan} Katılımcı");