# Etkinlik Kataloğu (Console App)

Bu proje, Diyanet BİM Staj Programı (2. Hafta) kapsamında geliştirilmiş, C# ve Nesne Tabanlı Programlama temellerini kullanan bir konsol uygulamasıdır.

## Özellikler
- **Tüm Etkinlikleri Listeleme:** Sistemde kayıtlı tüm etkinlikleri ID, Başlık, Tarih ve Kontenjan bilgileriyle listeler.
- **Yaklaşan Etkinlikler:** Tarihi bugünden (UTC) daha ileri olan etkinlikleri kronolojik sıraya göre listeler (LINQ `Where` ve `OrderBy` kullanılmıştır).
- **ID ile Arama:** Kullanıcının girdiği ID numarasına göre nokta atışı etkinlik araması yapar.
- **İsimle Arama:** Girilen anahtar kelimeyi başlığında içeren tüm etkinlikleri filtreler.

## Kullanılan Teknolojiler
- C# 10.0 / .NET
- Nesne Tabanlı Programlama (Encapsulation, Sınıf Modelleri)
- Generic Koleksiyonlar (`List<T>`, `Dictionary<TKey, TValue>`)
- LINQ (`Where`, `OrderBy`, `FirstOrDefault`, `Select`, `Any`)

## Nasıl Çalıştırılır?
1. Repoyu bilgisayarınıza klonlayın.
2. Terminal veya Geliştirici PowerShell üzerinden proje dizinine gidin.
3. `dotnet run` komutunu çalıştırarak ana menüye erişin.