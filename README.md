# Etkinlik Duyuru Portalı Projesi

## Staj Görevi: Veri Modeli ve Alan Kararları (07.10.2026)

### 1. Announcement (Duyuru) Modeli Kararları

Sistemde yayınlanan duyuruların alan zorunlulukları:
* **Id (int):** Otomatik artan benzersiz numara (Zorunlu).
* **Title (string):** Duyuru başlığı (Zorunlu / Boş olamaz).
* **Content (string):** Duyuru detay metni (Zorunlu / Boş olamaz).
* **PriorityLevel (string):** Öncelik seviyesi (Varsayılan: `"Normal"`).
* **PublishDate (DateTime):** Yayınlanma tarihi (Sistem tarafından otomatik olarak `DateTime.Now` atanır).
* **IsDeleted (bool):** Silinme durumu bayrağı (Varsayılan: `false`).

### 2. ContactMessage (İletişim Mesajı) Modeli Kararları
İletişim formu üzerinden kullanıcıların gönderdiği mesajlar için belirlediğimiz alanlar ve validasyon kuralları:
* **Id (int):** Otomatik artan benzersiz numara (Zorunlu).
* **FullName (string):** Gönderenin Adı Soyadı (Zorunlu / `string.IsNullOrWhiteSpace` kontrolü ile boş bırakılması engellenir).
* **Email (string):** Geri dönüş e-posta adresi (Zorunlu / `@` karakteri içermesi zorunludur).
* **Subject (string?):** Mesaj konusu (İsteğe bağlı / `string?` türünde nullable tanımlanmıştır, boş bırakılabilir).
* **Message (string):** Mesajın ana içeriği (Zorunlu / Boş bırakılamaz).
* **CreatedAt (DateTime):** Gönderim anı (Sistem tarafından o anki tarih ve saat `DateTime.Now` olarak otomatik atanır).
