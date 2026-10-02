# Egitim Portali API Sözleşmesi (Endpoint Tasarımı)

Bu doküman, sistemdeki kaynaklar (resources) için tasarlanan RESTful uç noktalarını (endpoints) içerir.

## 1. Event (Etkinlik) Uç Noktaları

| HTTP Metodu | Endpoint URL | Açıklama |
| :--- | :--- | :--- |
| **GET** | `/api/events` | Sistemdeki tüm etkinlikleri listeler. |
| **GET** | `/api/events/{id}` | Belirtilen ID'ye sahip tek bir etkinliğin detaylarını getirir. |
| **POST** | `/api/events` | Gelen JSON verisiyle sisteme yeni bir etkinlik ekler. |

## 2. Category (Kategori) Uç Noktaları

| HTTP Metodu | Endpoint URL | Açıklama |
| :--- | :--- | :--- |
| **GET** | `/api/categories` | Sistemdeki tüm kategorileri listeler. |
| **GET** | `/api/categories/{id}` | Belirtilen ID'ye sahip kategorinin detaylarını getirir. |
| **POST** | `/api/categories` | Gelen JSON verisiyle sisteme yeni bir kategori ekler. |

*(Not: Announcement ve ContactMessage uç noktaları takım arkadaşım tarafından bu dosyaya eklenecektir.)*