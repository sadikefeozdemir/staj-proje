# Eğitim Portalı API - Proje Teslim Raporu ve Dokümantasyon

Bu belge, staj programı kapsamında geliştirilen "Eğitim Portalı API" projesinin teknik detaylarını, mimari kararlarını, kullanılan teknolojileri ve kurulum talimatlarını içermektedir. Proje, kurum içi eğitimlerin, duyuruların ve iletişim mesajlarının yönetilmesi amacıyla N-Tier (Katmanlı) mimari prensiplerine uygun olarak geliştirilmiştir.

## 1. Kullanılan Teknolojiler ve Araçlar
Projenin geliştirilme sürecinde güncel ve endüstri standardı teknolojiler tercih edilmiştir:
* **Platform & Framework:** .NET 10, ASP.NET Core Web API
* **Programlama Dili:** C# 13.0
* **Veri Erişim ve ORM:** Entity Framework Core
* **Veritabanı:** PostgreSQL (veya SQL Server)
* **Mimari Yaklaşım:** N-Tier Architecture (Katmanlı Mimari), Repository Pattern, Dependency Injection (DI)
* **Veri Transferi:** DTO (Data Transfer Object) Pattern
* **Test ve Kalite Güvence:** xUnit, Moq (Birim Testleri), Uçtan Uca Regresyon
* **Dokümantasyon:** Swagger / OpenAPI

## 2. Proje Mimarisi ve Katmanlar
Sistemin sürdürülebilirliğini, test edilebilirliğini ve ölçeklenebilirliğini sağlamak amacıyla proje, bağımlılıkları minimize eden üç ana katmana ayrılmıştır:
1. **EgitimPortali.Core (Çekirdek Katman):** Projenin kalbidir. Veritabanı tablolarına karşılık gelen modeller (Entities), Repository arayüzleri (Interfaces) ve veri transfer nesneleri (DTOs) bu katmanda yer alır. Dışarıdan hiçbir bağımlılık içermez (Bağımlılıkların Tersine Çevrilmesi Prensibi - DIP).
2. **EgitimPortali.API (Sunum ve İş Katmanı):** Dış dünyaya açılan kapıdır. Gelen HTTP isteklerini karşılayan Controller'lar, iş kurallarını (business logic) işleten Service sınıfları, Exception Middleware (hata yönetimi) ve Dependency Injection (bağımlılık enjeksiyonu) yapılandırmaları bu katmanda bulunur.
3. **EgitimPortali.Tests (Test Katmanı):** Projenin güvenilirliğini sağlayan birim (unit) test projelerini barındırır. Controller ve Service katmanları, Moq kütüphanesi kullanılarak izole bir şekilde test edilmiş ve %100 başarılı sonuçlar ("Zero Warnings") elde edilmiştir.

## 3. Kurulum ve Çalıştırma Talimatları
Projeyi yerel ortamınızda geliştirme veya inceleme amacıyla ayağa kaldırmak için aşağıdaki adımları izleyebilirsiniz:

**1. Repoyu Klonlayın**
https://github.com/sadikefeozdemir/staj-proje.git
`cd staj-proje/backend`

**2. Bağımlılıkları Yükleyin**
`dotnet restore`

**3. Veritabanını Hazırlayın (Migration)**
`cd EgitimPortali.API`
`dotnet ef database update`

**4. Projeyi Çalıştırın**
`dotnet run`

Uygulama başarıyla derlenip çalıştığında, `https://localhost:<port>/swagger` adresi üzerinden API arayüzüne erişebilir ve tüm endpoint'leri test edebilirsiniz.

## 4. Test Süreçleri ve Kalite Güvencesi
Projede, geliştirilen her bir modülün doğru çalıştığından emin olmak için kapsamlı testler yazılmıştır. Tüm birim ve entegrasyon testlerini koşmak için test dizininde aşağıdaki komutu çalıştırabilirsiniz:

`cd ../EgitimPortali.Tests`
`dotnet test`

Not: Staj sürecinin son haftasında yapılan regresyon testlerinde, tüm testlerin (7/7) hatasız (Passed) olarak geçtiği ve projenin "Sıfır Uyarı" (Zero Warnings) seviyesine ulaştığı doğrulanmıştır.

## 5. Temel API Endpoint'leri
**Etkinlik (Event) Yönetimi**
* `GET /api/events` - Sayfalamalı ve filtrelenebilir etkinlik listesi
* `GET /api/events/{id}` - ID'ye göre tekil etkinlik detayı
* `POST /api/events` - Yeni etkinlik oluşturma

**Kategori Yönetimi**
* `GET /api/categories` - Aktif kategori listesi
* `POST /api/categories` - Yeni kategori oluşturma

**Duyuru (Announcement) Yönetimi**
* `GET /api/announcements` - Aktif duyuru listesi
* `POST /api/announcements` - Yeni duyuru oluşturma

**İletişim (Contact) Yönetimi**
* `GET /api/contactmessages` - Gelen iletişim mesajları listesi
* `POST /api/contactmessages` - Yeni mesaj gönderme

## 6. Görev Dağılımı ve Katkılar
Bu proje, staj dönemi boyunca iki kişilik bir ekip tarafından çevik (agile) prensiplere uygun olarak geliştirilmiştir:
* **Stajyer A:** Projenin mimari altyapısının kurulması (N-Tier, DI), Event ve Category modüllerinin uçtan uca geliştirilmesi, xUnit ve Moq ile test altyapısının oluşturulması.
* **Stajyer B:** Announcement ve Contact modüllerinin geliştirilmesi, Veritabanı entegrasyonları, hata yönetimi (Exception Handling) ve API dokümantasyon süreçleri.

---
**Sonuç:** Bu staj projesi, modern yazılım geliştirme pratiklerini, temiz kod (Clean Code) anlayışını ve ekip içi işbirliğini deneyimlemek adına oldukça verimli bir süreç olmuştur. Sistem, canlı ortama (Production) çıkmaya hazır, ölçeklenebilir ve sağlam bir altyapıya sahiptir.