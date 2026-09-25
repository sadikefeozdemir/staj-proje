using EgitimPortali.Core;
DateTime testTarihi = DateTime.UtcNow.AddDays(5);       
string sonuc = EtkinlikDurumYardımcısı.DurumEtiketiAl(testTarihi);  
string guzelTarih = EtkinlikDurumYardımcısı.TarihiBicimlendir(testTarihi);

Console.WriteLine($"Etkinlik Durumu: {sonuc}");
Console.WriteLine($"Tarih: {guzelTarih}");