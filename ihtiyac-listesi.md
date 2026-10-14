# Eğitim ve Etkinlik Duyuru Portalı — Backend İhtiyaç Analizi

**Hazırlayan:** Kerem Tonyalı  
**Tarih:** 25.09.2026  
**Durum:** Güncellenmiş Taslak  

---

## 1. Veri Modelleri (Entities)

*Not: Tüm veri modellerinde silinen verileri veritabanından yok etmek yerine çöp kutusunda tutmak için `IsDeleted` (true/false) alanı varsayılan olarak kabul edilmiştir.*

### Event (Etkinlik)
* Id: Benzersiz kimlik
* Title: Etkinlik başlığı (zorunlu)
* Slug: URL adresi (örn: dotnet-egitimi)
* Description: Etkinlik detaylı açıklaması
* StartDate: Etkinlik başlangıç tarih ve saati
* EndDate: Etkinlik bitiş tarih ve saati
* LocationType: Etkinlik tipi (Online / Yüz Yüze)
* PhysicalAddress: Yüz yüze ise açık adres
* OnlineMeetingUrl: Online ise katılım linki
* Quota: Katılımcı kontenjan sayısı
* CategoryId: Bağlı olduğu kategori referansı
* OrganizerUnitId: Düzenleyen birim referansı
* IsDeleted: Çöp kutusu durumu

### Category (Kategori)
* Id: Benzersiz kimlik
* Name: Kategori adı (örn: Seminer, Atölye, Konferans)
* IsActive: Kategorinin aktiflik durumu (true/false)
* IsDeleted: Çöp kutusu durumu

### Announcement (Duyuru)
* Id: Benzersiz kimlik
* Title: Duyuru başlığı
* Content: Duyuru içeriği
* PublishDate: Yayınlanma zamanı
* PriorityLevel: Önem derecesi (Düşük / Normal / Acil)
* IsDeleted: Çöp kutusu durumu

### OrganizerUnit (Düzenleyen Birim)
* Id: Benzersiz kimlik
* Name: Birim veya kulüp adı
* ContactEmail: İletişim e-posta adresi
* IsDeleted: Çöp kutusu durumu

### ContactMessage (İletişim Formu)
* Id: Benzersiz kimlik
* SenderName: Mesajı gönderenin adı soyadı
* SenderEmail: Gönderenin e-posta adresi
* Subject: Konu
* Message: Mesaj içeriği
* CreatedAt: Gönderilme zamanı
* IsRead: Mesajın okunma durumu (true/false)
* IsDeleted: Çöp kutusu durumu

---

## 2. Temel Backend Operasyonları (CRUD & API)

* **Etkinlik Operasyonları:**
  - Tüm etkinlikleri listeleme (arama, kategori ve tarihe göre filtreleme)
  - Etkinlik detayını getirme (/events/{slug})
  - Yeni etkinlik oluşturma, güncelleme ve silme (IsDeleted bayrağını true yapma)
* **Kategori Operasyonları:**
  - Aktif kategorileri listeleme
  - Yeni kategori ekleme, güncelleme ve silme
* **Duyuru Operasyonları:**
  - Güncel ve öne çıkan duyuruları listeleme
  - Duyuru detayı görüntüleme, ekleme ve silme
* **İletişim:**
  - Kullanıcı iletişim formu mesajını veritabanına kaydetme ve listeleme

---

## 3. Temel İş Kuralları (Validation)
* Etkinlik başlangıç tarihi, geçmiş bir tarih seçilemez.
* Bitiş tarihi, başlangıç tarihinden önce olamaz.
* Kontenjan sayısı sıfırdan küçük olamaz.
* Başlık alanları boş bırakılamaz.
* İletişim mesajında geçerli bir e-posta formatı zorunludur.
