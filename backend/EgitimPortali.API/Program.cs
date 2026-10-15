using EgitimPortali.API.Services;
using EgitimPortali.Core;
using Microsoft.EntityFrameworkCore;
using staj_uygulamasi;

var builder = WebApplication.CreateBuilder(args);

// 1. Veritabanı Bağlantısı (MySQL / EF Core)
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString)));

// 2. Controller ve JSON Yapılandırması
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.WriteIndented = true;
    });

// 3. Swagger / OpenAPI Yapılandırması
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// 4. Dependency Injection (Repository Kayıtları)
builder.Services.AddScoped<IEventRepository, EventRepository>();
builder.Services.AddScoped<ICategoryRepository, InMemoryCategoryRepository>();

// 5. Dependency Injection (Service Kayıtları)
builder.Services.AddScoped<IEventService, EventService>();
builder.Services.AddScoped<ICategoryService, CategoryService>();
builder.Services.AddScoped<IAnnouncementService, AnnouncementService>();
builder.Services.AddScoped<IContactMessageService, ContactMessageService>();

var app = builder.Build();

// 6. Middleware Pipeline Yapılandırması
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapControllers();

// Sağlık Kontrolü (Healthcheck) Endpoint'i
app.MapGet("/", () => "Egitim Portali Web API Ayakta ve Sorunsuz Calisiyor!");

app.Run();