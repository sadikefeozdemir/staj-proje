using EgitimPortali.Core;

// Eski dağınık değişkenler silindi, yerine gerçek "Nesne" geldi:
Etkinlik yeniEtkinlik = new Etkinlik();

yeniEtkinlik.Id = 1;
yeniEtkinlik.Baslik = "C# Nesne Tabanlı Modelleme Atölyesi";

yeniEtkinlik.Tarih = DateTime.UtcNow.AddDays(2);
yeniEtkinlik.Kontenjan = 40;