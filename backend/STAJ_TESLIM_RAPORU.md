# Eğitim Portalı API - Proje Teslim Raporu ve Dokümantasyon

Bu belge, staj programı kapsamında N-Tier (Katmanlı) mimari prensiplerine uygun olarak geliştirilen **Eğitim Portalı API** projesinin teknik detaylarını, mimari kararlarını, kullanılan teknolojileri ve kurulum talimatlarını içermektedir. Proje; kurum içi eğitimlerin, duyuruların ve iletişim mesajlarının merkezi, güvenli ve ölçeklenebilir bir sistem üzerinden yönetilmesini amaçlamaktadır.

## 1. Kullanılan Teknolojiler ve Araçlar

Projenin geliştirilme sürecinde performans, güvenlik ve sürdürülebilirlik odaklı endüstri standardı teknolojiler tercih edilmiştir:

* **Platform & Framework:** .NET 10, ASP.NET Core Web API
* **Programlama Dili:** C# 13.0
* **Veri Erişim ve ORM:** Entity Framework Core
* **Veritabanı:** MySQL
* **Mimari Yaklaşım:** N-Tier Architecture (Katmanlı Mimari), Repository Pattern, Dependency Injection (DI)
* **Veri Transferi:** DTO (Data Transfer Object) Pattern
* **Test ve Kalite Güvence:** xUnit, Moq (Birim Testleri), Uçtan Uca Regresyon
* **Dokümantasyon:** Swagger / OpenAPI

## 2. Proje Mimarisi ve Katmanlar

Sistemin sürdürülebilirliğini, test edilebilirliğini ve genişletilebilirliğini sağlamak amacıyla proje, Bağımlılıkların Tersine Çevrilmesi (Dependency Inversion) prensibine sadık kalınarak üç ana katmana ayrılmıştır:

1. **`EgitimPortali.Core` (Çekirdek Katman):** Projenin merkezidir. Veritabanı tablolarına karşılık gelen etki alanı modelleri (Entities), Repository arayüzleri (Interfaces) ve veri transfer nesneleri (DTOs) bu katmanda yer alır. Dışarıdan hiçbir bağımlılık içermeyecek şekilde izole edilmiştir.
2. **`EgitimPortali.API` (Sunum ve İş Katmanı):** Dış dünyaya açılan API arabirimidir. Gelen HTTP isteklerini karşılayan Controller sınıfları, iş kurallarını (Business Logic) işleten Service sınıfları, Exception Middleware (Merkezi Hata Yönetimi) ve Dependency Injection (Bağımlılık Enjeksiyonu) yapılandırmalarını barındırır.
3. **`EgitimPortali.Tests` (Test Katmanı):** Projenin güvenilirliğini sağlayan birim (Unit) test projelerini içerir. Controller ve Service katmanları, **Moq** kütüphanesi kullanılarak dış bağımlılıklardan izole bir şekilde test edilmiş ve %100 başarı oranına ulaşılmıştır.

## 3. Kurulum ve Çalıştırma Talimatları
		
Projeyi yerel geliştirme ortamınızda ayağa kaldırmak için aşağıdaki adımları sırasıyla izleyebilirsiniz:

**1. Repoyu Klonlayın**
```bash
git clone [https://github.com/sadikefeozdemir/staj-proje.git](https://github.com/sadikefeozdemir/staj-proje.git)
cd staj-proje/backend