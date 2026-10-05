using staj_uygulamasi;

var builder = WebApplication.CreateBuilder(args); // Web API sunucusu oluşturucusunu başlatır.

builder.Services.AddSingleton<ICategoryRepository, InMemoryCategoryRepository>(); // Uygulama kapanana kadar aynı listeyi tutar.
builder.Services.AddScoped<ICategoryService, CategoryService>(); // Her HTTP isteğinde CategoryService nesnesini oluşturur.

builder.Services.AddControllers() // Proje kontrol sınıflarının kullanılmasını sağlar.
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.WriteIndented = true; // JSON çıktılarını alt alta okunabilir olmasını sağlar.
    });

var app = builder.Build(); // Web uygulamasını inşa eder.

app.MapControllers(); // URL adreslerini controller sınıfına iletir.

app.Run(); // Sunucuyu başlatır ve gelen istekleri dinler.