# Eğitim ve Etkinlik Duyuru Portalı — Backend İhtiyaç Analizi

**Hazırlayan:** Kerem Tonyalı  
**Tarih:** 25.09.2026  
**Durum:** Güncellenmiş Taslak (Veri Sınırları ve Yönetim Kontrolleri Eklenmiş)  

---

## 1. Çöp Kutusu (Soft Delete) Yapısı ve Kuralları

Veriler veritabanından kalıcı olarak silinmez (`DELETE` komutu kullanılmaz). Bunun yerine projede standart bir "Soft Delete" yapısı kurulacaktır:
* **IsDeleted (`bool`):** Kaydın çöp kutusunda olup olmadığını belirtir. Varsayılan değeri `false`'tur. Kullanıcı silme işlemi yaptığında bu değer `true`'ya çekilir.
* **DeletedAt (`DateTime?`):** Kaydın ne zaman silindiğinin (çöp kutusuna atıldığının) zaman damgasıdır. Sadece `IsDeleted = true` olduğunda değer alır, aksi halde `null` kalır.
* **Sistem Kuralı:** EF Core seviyesinde "Global Query Filter" yazılarak, API üzerinden listeleme (GET) yapılırken sadece `IsDeleted == false` olan kayıtların otomatik gelmesi sağlanacaktır. Çöp kutusundaki veriler sadece özel yetkili bir uç nokta (Örn: `/api/events/trash`) üzerinden görüntülenebilir.

---

## 2. Veri Modelleri ve Karakter Sınırlandırmaları (Entities)

### Event (Etkinlik)
* **Id:** `int` (Primary Key, Auto Increment)
* **Title:** `string` (Maksimum 150 karakter, Zorunlu)
* **Slug:** `string` (Maksimum 160 karakter, Sadece İngilizce karakter/tire, Unique/Benzersiz, Zorunlu)
* **Description:** `string` (`TEXT` veri tipi, Uzun metin, Boş bırakılabilir)
* **StartDate:** `DateTime` (Zorunlu)
* **EndDate:** `DateTime` (Zorunlu)
* **LocationType:** `string` (Maksimum 50 karakter, Örn: 'Online', 'Yüz Yüze')
* **PhysicalAddress:** `string` (Maksimum 500 karakter, Yüz yüze ise zorunlu)
* **OnlineMeetingUrl:** `string` (Maksimum 255 karakter, Geçerli URL formatı, Online ise zorunlu)
* **Quota:** `int` (Katılımcı sayısı, 0'dan küçük olamaz)
* **CategoryId:** `int` (Foreign Key, Zorunlu)
* **OrganizerUnitId:** `int` (Foreign Key, Zorunlu)
* **IsDeleted:** `bool` (Varsayılan: false)
* **DeletedAt:** `DateTime?` (Boş bırakılabilir)

### Category (Kategori)
* **Id:** `int` (Primary Key)
* **Name:** `string` (Maksimum 100 karakter, Zorunlu)
* **IsActive:** `bool` (Kategorinin anasayfada listelenme durumu, Varsayılan: true)
* **IsDeleted:** `bool` (Varsayılan: false)
* **DeletedAt:** `DateTime?` (Boş bırakılabilir)

### Announcement (Duyuru)
* **Id:** `int` (Primary Key)
* **Title:** `string` (Maksimum 200 karakter, Zorunlu)
* **Content:** `string` (`TEXT` veri tipi, Karakter sınırı yok, Zorunlu)
* **PublishDate:** `DateTime` (Yayınlanma zamanı, Gelecek bir tarih girilirse o tarihe kadar API'de listelenmez)
* **PriorityLevel:** `string` (Maksimum 20 karakter, Sadece 'Normal' veya 'Acil' değerlerini alabilir)
* **IsPinned:** `bool` (Vitrin kontrolü: `true` ise anasayfa duyurular listesinde tarihine bakılmaksızın en üste sabitlenir. Varsayılan: false)
* **IsSilent:** `bool` (Bildirim kontrolü: `true` ise eklendiğinde kimseye bildirim gitmez ve anasayfa vitrinine çıkmaz, sadece arşive eklenir. Varsayılan: false)
* **IsDeleted:** `bool` (Varsayılan: false)
* **DeletedAt:** `DateTime?` (Boş bırakılabilir)

### OrganizerUnit (Düzenleyen Birim)
* **Id:** `int` (Primary Key)
* **Name:** `string` (Maksimum 150 karakter, Zorunlu)
* **ContactEmail:** `string` (Maksimum 100 karakter, Geçerli Email formatı)
* **IsDeleted:** `bool` (Varsayılan: false)
* **DeletedAt:** `DateTime?` (Boş bırakılabilir)

### ContactMessage (İletişim Formu)
* **Id:** `int` (Primary Key)
* **SenderName:** `string` (Maksimum 100 karakter, Zorunlu)
* **SenderEmail:** `string` (Maksimum 100 karakter, Geçerli Email formatı, Zorunlu)
* **Subject:** `string` (Maksimum 150 karakter, Zorunlu)
* **Message:** `string` (Maksimum 2000 karakter, Zorunlu)
* **CreatedAt:** `DateTime` (Otomatik sistem saati, Değiştirilemez)
* **IsRead:** `bool` (Mesajın yönetim panelinde okunma durumu, Varsayılan: false)
* **IsDeleted:** `bool` (Varsayılan: false)
* **DeletedAt:** `DateTime?` (Boş bırakılabilir)

---

## 3. Temel Backend Operasyonları (CRUD & API)

* **Sayfalama (Pagination):** Tüm liste endpoint'leri (Events, Announcements) `page` ve `pageSize` parametreleri alacak (Örn: Varsayılan pageSize = 20).
* **Etkinlik Operasyonları:**
  * Tüm etkinlikleri listeleme (Arama, kategori, tarih ve lokasyona göre filtreleme yeteneği).
  * Etkinlik detayını Id yerine SEO uyumlu Slug üzerinden getirme (`GET /events/{slug}`).
* **Kategori Operasyonları:**
  * Sadece `IsActive = true` olan kategorileri dropdown/menü için getirme.

## 4. Temel İş Kuralları (Business Validation)
* **Tarih Kuralları:** Etkinlik başlangıç tarihi (`StartDate`) geçmiş bir tarih seçilemez. Bitiş tarihi (`EndDate`), başlangıç tarihinden önce olamaz.
* **Bağımlılık Kontrolü:** İçerisinde aktif etkinlik bulunan bir `Category` çöp kutusuna atılamaz (Önce etkinlikler taşınmalı veya silinmelidir).
* **Benzersizlik (Unique):** `Category.Name` ve `Event.Slug` alanlarında veritabanı seviyesinde "Unique Constraint" uygulanarak aynı isimde/linkte iki kayıt açılması engellenir.
