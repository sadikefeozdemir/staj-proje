# Eğitim ve Etkinlik Duyuru Portalı — Backend İhtiyaç Analizi

**Hazırlayan:** Kerem Tonyalı & Sadık Efe Özdemir 
**Tarih:** 13.11.2026  
**Durum:** Güncel (Mevcut Kod Yapısına Göre Revize Edilmiştir)  

---

## 1. Veri Modelleri ve Kurallar (Entities)

Sistemdeki veritabanı varlıkları, mevcut iş mantığına (Business Logic) ve kapsülleme (Encapsulation) kurallarına göre aşağıdaki gibi tasarlanmıştır:

### Event (Etkinlik)
* **Id:** `int` (Primary Key, Auto Increment)
* **Title:** `string` (Zorunlu alan. Özel kapsülleme ile boş bırakılması `ArgumentException` fırlatarak engellenmiştir.)
* **Slug:** `string` (SEO uyumlu URL yapısı)
* **Description:** `string` (Etkinlik detayı)
* **StartDate:** `DateTime` (Kapsülleme kuralı: Geçmiş bir zaman girilemez, girilirse `ArgumentException` fırlatır.)
* **EndDate:** `DateTime` (Bitiş zamanı)
* **LocationType:** `string` (Fiziksel veya Online durumunu belirtir)
* **PhysicalAddress:** `string?` (Yüz yüze etkinlikler için adres, boş bırakılabilir)
* **OnlineMeetingUrl:** `string?` (Online etkinlikler için toplantı linki, boş bırakılabilir)
* **Quota:** `int?` (Kapsülleme kuralı: Sınırsız ise `null` bırakılır. Eğer bir değer girilecekse kesinlikle 0'dan büyük olmalıdır.)
* **CategoryId:** `int` (Foreign Key - Kategori bağlantısı)
* **OrganizerUnitId:** `int` (Foreign Key - Düzenleyen Birim bağlantısı)
* **IsDeleted:** `bool` (Soft Delete bayrağı, Varsayılan: false)
* **DeletedAt:** `DateTime?` (Silinme zaman damgası)

### Category (Kategori)
* **Id:** `int` (Primary Key)
* **Name:** `string` (Kategori adı, Zorunlu, Maksimum 50 karakter)
* **IsActive:** `bool` (Kategorinin kullanım durumu, Varsayılan: true)
* **IsDeleted:** `bool` (Soft delete durumu, Varsayılan: false)
* **DeletedAt:** `DateTime?` (Silinme tarihi)

### Announcement (Duyuru)
* **Id:** `int` (Primary Key)
* **Title:** `string` (Duyuru başlığı, Zorunlu, Fluent API ile Maksimum 150 karakter sınırı konulmuştur)
* **Content:** `string` (Duyuru metni, Zorunlu)
* **CreatedAt:** `DateTime` (Oluşturulma zamanı, Varsayılan: Sistem saati - UTC)
* **IsActive:** `bool` (Yayında olup olmama durumu, Varsayılan: true)
* **Category:** `string` (Duyurunun genel kategorisi, Fluent API ile Maksimum 50 karakter sınırı, Varsayılan: "Genel")

### OrganizerUnit (Düzenleyen Birim)
* **Id:** `int` (Primary Key)
* **Name:** `string` (Birim/Kulüp adı, Zorunlu)
* **IsDeleted:** `bool` (Soft delete durumu, Varsayılan: false)

### ContactMessage (İletişim Formu)
* **Id:** `int` (Primary Key)
* **SenderName:** `string` (Gönderici adı)
* **SenderEmail:** `string` (Gönderici E-posta adresi)
* **Subject:** `string` (Mesaj konusu)
* **Message:** `string` (Mesaj içeriği)
* **CreatedAt:** `DateTime` (Gönderim zamanı)
* **IsRead:** `bool` (Yönetim panelinde mesajın okunma durumu, Varsayılan: false)
* **IsDeleted:** `bool` (Soft delete durumu, Varsayılan: false)

---

## 2. Veritabanı Yapılandırması (DbContext & Fluent API)

EF Core üzerinden veritabanı tabloları ve kısıtlamaları `AppDbContext` içerisinde aşağıdaki gibi yönetilmektedir:

* **Duyuru Kısıtlamaları (Announcement):** Fluent API yaklaşımı kullanılarak veritabanı seviyesinde katı kurallar uygulanmıştır. `Title` alanı zorunlu tutulmuş ve 150 karakterle sınırlandırılmıştır. `Content` alanı zorunlu hale getirilmiş ve `Category` alanı 50 karakterle kısıtlanmıştır.
* **Çöp Kutusu (Soft Delete) Mantığı:** Varlıkların çoğunda kalıcı silme (`DELETE`) işlemi yerine `IsDeleted` bayrağı kullanılarak kayıtların sistemde güvenle arşivlenmesi amaçlanmıştır.

---

## 3. İş Kuralları ve Doğrulamalar (Validation)
Sistemde veri bütünlüğünü korumak adına C# özellik (Property) kapsüllemesi kullanılmış ve "Fail-Fast" (Hızlı Hata Ver) prensibi benimsenmiştir:
1. **Etkinlik Tarih Kontrolü:** Geçmişe dönük etkinlik oluşturulmasına sistem `StartDate` Setter'ı üzerinden engel olur.
2. **Kontenjan Mantığı:** Kontenjan limiti girilecekse eksi değer veya sıfır girilemez.
3. **Başlık Kontrolü:** Etkinlik başlıklarında null veya sadece boşluk (WhiteSpace) gönderilmesi Setter seviyesinde engellenmiştir.
