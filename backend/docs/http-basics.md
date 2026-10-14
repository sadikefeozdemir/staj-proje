# HTTP Temelleri ve API İletişim Sözlüğü

Bu doküman, Egitim Portali API geliştirme sürecinde kullanılacak temel HTTP kurallarını ve durum kodlarını içerir.

## 1. İstek (Request) Metotları
İstemcinin (tarayıcı vs.) sunucudan ne yapmak istediğini belirten eylemlerdir.

*   **GET:** Sunucudan veri veya liste okumak için kullanılır. Veritabanında hiçbir değişiklik (ekleme/silme) yapmaz. 
    *   *Örnek:* Tüm etkinlikleri listelemek veya ID'si 5 olan etkinliğin detayını görmek.
*   **POST:** Sunucuya yeni bir kayıt eklemek veya veri oluşturmak için kullanılır. 
    *   *Örnek:* Kullanıcının doldurduğu yeni bir etkinlik formunu veritabanına kaydetmek.

## 2. Durum Kodları (HTTP Status Codes)
Sunucunun, yapılan isteğin sonucunu bildirmek için döndüğü standart kodlardır.

*   **200 OK:** İşlem tamamen başarılı oldu. (Özellikle GET işlemlerinde döneriz).
*   **201 Created:** İstek başarılı oldu ve sonucunda yeni bir kaynak/kayıt yaratıldı. (POST işlemlerinde döneriz).
*   **400 Bad Request:** İstemci (kullanıcı) hatalı veya eksik bir istek gönderdi. (Örn: Zorunlu olan Title alanını boş gönderdi).
*   **404 Not Found:** İstediğin ID'ye veya adrese sahip bir kaynak sunucuda bulunamadı.
*   **500 Internal Server Error:** Sunucu tarafında (bizim yazdığımız C# kodunda) beklenmeyen bir çökme veya veritabanı hatası meydana geldi.