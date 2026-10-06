using staj_uygulamasi;

var builder = WebApplication.CreateBuilder(args);

// Uygulama kapanana kadar aynı listeyi tutar.
builder.Services.AddSingleton<ICategoryRepository, InMemoryCategoryRepository>();

// Her HTTP isteğinde CategoryService nesnesini oluşturur.
builder.Services.AddScoped<ICategoryService, CategoryService>();

// Proje kontrol sınıflarının kullanılmasını sağlar.
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        // JSON çıktılarının alt alta okunabilir olmasını sağlar.
        options.JsonSerializerOptions.WriteIndented = true;
    });

// OpenAPI (Swagger) desteğini ekler (.NET 9 / .NET 10 standart yapısı)
builder.Services.AddEndpointsApiExplorer();

var app = builder.Build();

// URL adreslerini controller sınıfına iletir.
app.MapControllers();

// Sunucuyu başlatır ve gelen istekleri dinler.
app.Run();