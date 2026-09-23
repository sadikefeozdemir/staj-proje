# Eğitim ve Etkinlik Duyuru Portalı — Backend İhtiyaç Analizi

**Hazırlayan:** Kerem Tonyalı  
**Tarih:** 23.09.2026  
**Durum:** İlk Taslak  

---

## 1. Veri Modelleri (Entities)

### Event (Etkinlik)
* Id: Benzersiz kimlik
* Title: Etkinlik başlığı (zorunlu)
* Slug: URL adresi (örn: dotnet-egitimi)
* Description: Etkinlik detaylı açıklaması
* EventDate: Etkinlik başlangıç tarih ve saati
* Location: Konum veya online bağlantı linki
* Quota: Katılımcı kontenjan sayısı
* CategoryId: Bağlı olduğu kategori referansı
* OrganizerUnitId: Düzenleyen birim referansı

### Category (Kategori)
* Id: Benzersiz kimlik
* Name: Kategori adı (örn: Seminer, Atölye, Konferans)
* IsActive: Kategorinin aktiflik durumu (true/false)

### Announcement (Duyuru)
* Id: Benzersiz kimlik
* Title: Duyuru başlığı
* Content: Duyuru içeriği
* PublishDate: Yayınlanma zamanı
* IsImportant: Önemli / acil duyuru bayrağı

### OrganizerUnit (Düzenleyen Birim)
* Id: Benzersiz kimlik
* Name: Birim veya kulüp adı
* ContactEmail: İletişim e-posta adresi

### ContactMessage (İletişim Formu)
* Id: Benzersiz kimlik
* SenderName: Mesajı gönderenin adı soyadı
* SenderEmail: Gönderenin e-posta adresi
* Subject: Konu
* Message: Mesaj içeriği
* CreatedAt: Gönderilme zamanı

---

## 2. Temel Backend Operasyonları (CRUD & API)

* **Etkinlik Operasyonları:**
  - Tüm etkinlikleri listeleme (arama, kategori ve tarihe göre filtreleme)
  - Etkinlik detayını getirme (/events/{slug})
  - Yeni etkinlik oluşturma, güncelleme ve silme
* **Kategori Operasyonları:**
  - Aktif kategorileri listeleme
  - Yeni kategori ekleme
* **Duyuru Operasyonları:**
  - Güncel ve öne çıkan duyuruları listeleme
  - Duyuru detayı görüntüleme
* **İletişim:**
  - Kullanıcı iletişim formu mesajını veritabanına kaydetme

---

## 3. Temel İş Kuralları (Validation)
* Etkinlik tarihi geçmiş bir tarih seçilemez.
* Kontenjan sayısı sıfırdan küçük olamaz.
* Başlık alanları boş bırakılamaz.
* İletişim mesajında geçerli bir e-posta formatı zorunludur.
