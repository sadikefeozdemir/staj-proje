# Eğitim ve Etkinlik Duyuru Portalı — Backend İhtiyaç Analizi

**Hazırlayan:** Kerem Tonyalı  
**Tarih:** 25.09.2026  
**Durum:** Güncel Backend İhtiyaç Analizi

---

## 1. Çöp Kutusu (Soft Delete) Yapısı ve Kuralları

Veriler veritabanından kalıcı olarak silinmek yerine Soft Delete yaklaşımıyla yönetilir.

- **IsDeleted (`bool`):** Kaydın çöp kutusunda olup olmadığını belirtir. Varsayılan değeri `false` olarak belirlenir. Silme işlemi gerçekleştirildiğinde `true` yapılır.
- **DeletedAt (`DateTime?`):** Kaydın çöp kutusuna taşındığı zamanı tutar. Kayıt silinmemişse `null` kalır.
- **Sistem Kuralı:** EF Core seviyesinde Global Query Filter kullanılarak normal listeleme işlemlerinde yalnızca `IsDeleted = false` olan kayıtların getirilmesi sağlanır.
- **Çöp Kutusu:** Silinmiş kayıtlar özel endpoint üzerinden görüntülenebilir. Örnek: `GET /api/events/trash`.

---

## 2. Veri Modelleri ve Karakter Sınırlandırmaları (Entities)

### Event (Etkinlik)

- **Id:** `int` (Primary Key, Auto Increment)
- **Title:** `string` (Zorunlu, 3-100 karakter)
- **Slug:** `string` (SEO uyumlu URL yapısı, zorunlu)
- **Description:** `string` (Zorunlu, maksimum 500 karakter)
- **StartDate:** `DateTime` (Zorunlu)
- **EndDate:** `DateTime` (Zorunlu)
- **LocationType:** `string` (Zorunlu, Online veya Yüz Yüze)
- **PhysicalAddress:** `string?` (Yüz yüze etkinlikler için adres)
- **OnlineMeetingUrl:** `string?` (Çevrim içi etkinlikler için toplantı bağlantısı)
- **Quota:** `int?` (Katılımcı kontenjanı)
- **CategoryId:** `int` (Foreign Key, zorunlu)
- **OrganizerUnitId:** `int` (Foreign Key, zorunlu)
- **IsDeleted:** `bool` (Varsayılan: false)
- **DeletedAt:** `DateTime?` (Silinme zamanı)

### Category (Kategori)

- **Id:** `int` (Primary Key)
- **Name:** `string` (Zorunlu, 2-50 karakter)
- **IsActive:** `bool` (Kategorinin aktiflik durumu, varsayılan: true)
- **IsDeleted:** `bool` (Varsayılan: false)
- **DeletedAt:** `DateTime?` (Silinme zamanı)

### Announcement (Duyuru)

- **Id:** `int` (Primary Key)
- **Title:** `string` (Zorunlu, 3-150 karakter)
- **Content:** `string` (Zorunlu, minimum 10 karakter)
- **CreatedAt:** `DateTime` (Oluşturulma zamanı)
- **IsActive:** `bool` (Duyurunun yayınlanma durumu, varsayılan: true)
- **CategoryId:** `int` (Duyurunun bağlı olduğu kategori)
- **IsDeleted:** `bool` (Varsayılan: false)
- **DeletedAt:** `DateTime?` (Silinme zamanı)

### OrganizerUnit (Düzenleyen Birim)

- **Id:** `int` (Primary Key)
- **Name:** `string` (Birim veya kulüp adı)
- **IsDeleted:** `bool` (Varsayılan: false)
- **DeletedAt:** `DateTime?` (Silinme zamanı)

### ContactMessage (İletişim Formu)

- **Id:** `int` (Primary Key)
- **SenderName:** `string` (Zorunlu, 2-100 karakter)
- **SenderEmail:** `string` (Zorunlu, maksimum 100 karakter, geçerli e-posta formatı)
- **Subject:** `string` (Zorunlu, maksimum 150 karakter)
- **Message:** `string` (Zorunlu, 10-2000 karakter)
- **CreatedAt:** `DateTime` (Gönderim zamanı)
- **IsRead:** `bool` (Mesajın okunma durumu, varsayılan: false)
- **IsDeleted:** `bool` (Varsayılan: false)
- **DeletedAt:** `DateTime?` (Silinme zamanı)

---

## 3. Veritabanı Yapılandırması (DbContext & Fluent API)

Entity Framework Core üzerinden veritabanı tabloları ve kısıtlamaları AppDbContext içerisinde yönetilir.

- **Duyuru Kısıtlamaları:** Announcement tablosunda Title alanı maksimum 150 karakter olacak şekilde sınırlandırılır. Content alanı zorunlu tutulur.
- **Kategori Kısıtlamaları:** Category tablosunda Name alanı zorunlu tutulur ve maksimum 50 karakter olarak belirlenir.
- **İlişkiler:** Event ve Announcement kayıtları CategoryId üzerinden Category tablosuyla ilişkilendirilir.
- **Soft Delete:** IsDeleted alanı kullanılarak kayıtların fiziksel olarak silinmesi yerine silinmiş olarak işaretlenmesi sağlanır.
- **Veri Bütünlüğü:** Entity alanları ve ilişkiler EF Core Fluent API üzerinden yapılandırılır.

---

## 4. Temel Backend Operasyonları (CRUD & API)

- **Sayfalama (Pagination):** Etkinlik ve duyuru listeleme endpoint'lerinde `page` ve `pageSize` parametreleri kullanılır. Varsayılan `pageSize` değeri 20 olarak belirlenir.
- **Etkinlik Operasyonları:**
  - Etkinlikleri listeleme.
  - Etkinlikleri kategori, tarih ve konum türüne göre filtreleme.
  - Etkinlikleri arama.
  - Etkinlik detayını Slug üzerinden getirme.
  - Etkinlik oluşturma ve güncelleme işlemleri.
- **Kategori Operasyonları:**
  - Kategorileri listeleme.
  - Yeni kategori oluşturma.
  - Kategori silme işlemi.
  - Yalnızca aktif kategorileri listeleme.
- **Duyuru Operasyonları:**
  - Duyuru oluşturma.
  - Duyuruları listeleme.
  - Duyuruları kategori bilgileriyle birlikte sunma.
- **İletişim Mesajı Operasyonları:**
  - İletişim formundan gelen mesajları API üzerinden alma.
  - Mesaj bilgilerini doğrulama.
  - Geçerli mesajları veritabanına kaydetme.

---

## 5. Temel İş Kuralları (Business Validation)

### 5.1 Etkinlik Kuralları

1. Etkinlik başlığı zorunludur ve 3-100 karakter arasında olmalıdır.
2. Etkinlik açıklaması zorunludur ve maksimum 500 karakter olabilir.
3. Etkinlik başlangıç ve bitiş tarihleri zorunludur.
4. Bitiş tarihi başlangıç tarihinden önce olamaz.
5. Etkinlik başlangıç tarihi geçmiş bir tarih olamaz.
6. Etkinlik oluşturulurken geçerli bir kategori ID ve düzenleyen birim ID gönderilmelidir.
7. Slug alanı zorunludur.

### 5.2 Kategori Kuralları

1. Kategori adı zorunludur.
2. Kategori adı 2-50 karakter arasında olmalıdır.
3. Kategoriler varsayılan olarak aktif oluşturulur.
4. Aynı isimde birden fazla kategori oluşturulması veritabanı seviyesinde engellenir.
5. İçerisinde aktif etkinlik bulunan bir kategori silinmek istendiğinde gerekli bağımlılık kontrolü yapılır.

### 5.3 Duyuru Kuralları

1. Duyuru başlığı zorunludur ve 3-150 karakter arasında olmalıdır.
2. Duyuru içeriği zorunludur ve en az 10 karakter olmalıdır.
3. Duyuru oluşturulurken geçerli bir kategori ID gönderilmelidir.
4. Yeni duyurular varsayılan olarak aktif oluşturulur.

### 5.4 İletişim Formu Kuralları

1. Gönderici adı zorunludur ve 2-100 karakter arasında olmalıdır.
2. E-posta adresi zorunludur ve geçerli bir e-posta formatında olmalıdır.
3. E-posta adresi maksimum 100 karakter olabilir.
4. Mesaj konusu zorunludur ve maksimum 150 karakter olabilir.
5. Mesaj içeriği zorunludur ve 10-2000 karakter arasında olmalıdır.
6. Eksik veya geçersiz bilgilerle gönderilen istekler reddedilir.
7. Geçerli mesajlar veritabanına kaydedilir.
8. Mesajın oluşturulma zamanı sistem tarafından belirlenir.

### 5.5 Genel Doğrulama Kuralları

1. API'ye gönderilen veriler backend tarafında doğrulanır.
2. Zorunlu alanların boş bırakılması engellenir.
3. Karakter sınırlarının aşılması durumunda uygun hata mesajı döndürülür.
4. Geçersiz ID değerleri kabul edilmez.
5. Veritabanı işlemlerinde oluşabilecek hatalar kontrollü şekilde ele alınır.
6. Kullanıcıya veritabanı bağlantısı veya sistemin iç yapısıyla ilgili hassas hata ayrıntıları gösterilmez.

---

## 6. DTO ve Veri Doğrulama Yapısı

API istek ve yanıtlarında DTO (Data Transfer Object) sınıfları kullanılır.

DTO sınıflarında `System.ComponentModel.DataAnnotations` kütüphanesinden yararlanılarak veri doğrulama işlemleri gerçekleştirilir.

Kullanılan doğrulama nitelikleri:

- **[Required]:** Alanın zorunlu olduğunu belirtir.
- **[StringLength]:** Minimum ve maksimum karakter uzunluğunu belirler.
- **[MinLength]:** Minimum karakter uzunluğunu belirler.
- **[MaxLength]:** Maksimum karakter uzunluğunu belirler.
- **[Range]:** Sayısal değerlerin belirlenen aralıkta olmasını sağlar.
- **[EmailAddress]:** E-posta adresinin geçerli formatta olup olmadığını kontrol eder.

Geçersiz veri gönderildiğinde API uygun bir doğrulama hatası döndürür. `[ApiController]` kullanıldığında model doğrulaması başarısız olan istekler otomatik olarak `400 Bad Request` yanıtı alabilir.

---

## 7. Backend Katmanlarının Görevleri

- **DTOs:** API üzerinden alınan ve gönderilen verilerin yapısını belirler. İstek verilerinin doğrulanmasını sağlar.
- **Models:** Sistemde kullanılan temel veri varlıklarını temsil eder.
- **Controllers:** HTTP isteklerini karşılar, ilgili servisleri çağırır ve uygun HTTP yanıtlarını döndürür.
- **Services:** Uygulamanın iş mantığını ve veri işlemlerini yönetir.
- **AppDbContext:** Entity Framework Core üzerinden veritabanı bağlantısını, tabloları ve ilişkileri yönetir.
- **Migrations:** Veritabanı şemasındaki değişikliklerin takip edilmesini ve uygulanmasını sağlar.

---
"""
