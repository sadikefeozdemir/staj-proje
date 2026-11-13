# Etkinlik Duyuru Portalı Projesi

## Staj Görevi: Veri Modeli ve Alan Kararları (07.10.2026)

### 1. Announcement (Duyuru) Modeli Kararları

Sistemde yayınlanan duyuruların alan zorunlulukları:
- **Id (int):** Otomatik artan benzersiz numara (Zorunlu).
- **Title (string):** Duyuru başlığı (Zorunlu / Boş olamaz).
- **Content (string):** Duyuru detay metni (Zorunlu / Boş olamaz).
- **Category (string):** Duyurunun ait olduğu kategori (Varsayılan: `"Genel"`).
- **CreatedAt (DateTime):** Oluşturulma tarihi (Sistem tarafından otomatik olarak `DateTime.UtcNow` atanır).
- **IsActive (bool):** Duyurunun yayında olup olmama durumu (Varsayılan: `true`).

### 2. ContactMessage (İletişim Mesajı) Modeli Kararları
İletişim formu üzerinden kullanıcıların gönderdiği mesajlar için belirlediğimiz alanlar ve validasyon kuralları:
- **Id (int):** Otomatik artan benzersiz numara (Zorunlu).
- **SenderName (string):** Gönderenin Adı Soyadı (Zorunlu).
- **SenderEmail (string):** Geri dönüş e-posta adresi (Zorunlu).
- **Subject (string):** Mesaj konusu (Zorunlu / Varsayılan değer olarak `string.Empty` atanır).
- **Message (string):** Mesajın ana içeriği (Zorunlu / Boş bırakılamaz).
- **CreatedAt (DateTime):** Gönderim anı.
- **IsRead (bool):** Yönetim panelinde mesajın okunma durumu (Varsayılan: `false`).
- **IsDeleted (bool):** Silinme durumu bayrağı (Varsayılan: `false`).
