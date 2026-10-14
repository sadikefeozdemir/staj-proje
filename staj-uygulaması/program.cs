using staj_uygulamasi;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton<ICategoryRepository, InMemoryCategoryRepository>();
builder.Services.AddScoped<ICategoryService, CategoryService>();
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.WriteIndented = true;
    });
builder.Services.AddScoped<IAnnouncementService, AnnouncementService>();
builder.Services.AddScoped<IContactMessageService, ContactMessageService>();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(); // EKSİK OLAN 1. KISIM: Swagger servisi eklendi

var app = builder.Build();

// EKSİK OLAN 2. KISIM: Swagger arayüzü aktif edildi
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapControllers();
app.Run();