using EgitimPortali.API.Services;
using EgitimPortali.Core;
using EgitimPortali.Core.Models;
using EgitimPortali.Core.Repositories;
using Microsoft.EntityFrameworkCore;
using System.Text.Json.Serialization;
using EgitimPortali.API.Middlewares;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString)));


builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.WriteIndented = true;
        options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
    });

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddScoped<IEventRepository, EfEventRepository>();
builder.Services.AddScoped<EgitimPortali.Core.Repositories.ICategoryRepository, EgitimPortali.Core.Repositories.CategoryRepository>();

builder.Services.AddScoped<IEventService, EventService>();
builder.Services.AddScoped<ICategoryService, CategoryService>();
builder.Services.AddScoped<IAnnouncementService, AnnouncementService>();
builder.Services.AddScoped<IContactMessageService, ContactMessageService>();

try
{
    var app = builder.Build();
    app.UseMiddleware<ExceptionMiddleware>();

    if (app.Environment.IsDevelopment())
    {
        app.UseSwagger();
        app.UseSwaggerUI();
    }

    app.MapControllers();
    app.MapGet("/", () => "Egitim Portali Web API Ayakta ve Sorunsuz Calisiyor!");

    app.Run();
}
catch (Exception ex)
{
    Console.WriteLine("KRÝTÝK HATA: " + (ex.InnerException?.Message ?? ex.Message));
    throw;
}