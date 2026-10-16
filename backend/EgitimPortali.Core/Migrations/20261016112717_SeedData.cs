using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace EgitimPortali.Core.Migrations
{
    /// <inheritdoc />
    public partial class SeedData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "Id", "DeletedAt", "IsActive", "IsDeleted", "Name" },
                values: new object[,]
                {
                    { 1, null, true, false, "Eğitim" },
                    { 2, null, true, false, "Seminer" },
                    { 3, null, true, false, "Toplantı" }
                });

            migrationBuilder.InsertData(
                table: "Events",
                columns: new[] { "Id", "CategoryId", "DeletedAt", "Description", "EndDate", "IsDeleted", "LocationType", "OnlineMeetingUrl", "OrganizerUnitId", "PhysicalAddress", "Quota", "Slug", "StartDate", "Title" },
                values: new object[,]
                {
                    { 1, 1, null, "Sıfırdan ileri seviyeye .NET 10 eğitimi.", new DateTime(2026, 12, 5, 17, 0, 0, 0, DateTimeKind.Unspecified), false, "Fiziksel", null, 1, "BİM Ana Konferans Salonu", 50, "csharp-net-10-bootcamp", new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified), "C# ve .NET 10 Bootcamp" },
                    { 2, 2, null, "Katmanlı mimari ve en iyi pratikler.", new DateTime(2026, 12, 10, 16, 0, 0, 0, DateTimeKind.Unspecified), false, "Online", "https://zoom.us/j/123456", 1, null, 200, "clean-architecture-semineri", new DateTime(2026, 12, 10, 14, 0, 0, 0, DateTimeKind.Unspecified), "Clean Architecture Semineri" },
                    { 3, 3, null, "2026 yılı projelerinin genel değerlendirmesi.", new DateTime(2026, 12, 25, 12, 0, 0, 0, DateTimeKind.Unspecified), false, "Fiziksel", null, 2, "Toplantı Odası A", 30, "yil-sonu-degerlendirme-2026", new DateTime(2026, 12, 25, 10, 0, 0, 0, DateTimeKind.Unspecified), "Yıl Sonu Değerlendirme Toplantısı" },
                    { 4, 1, null, "React ve Web API entegrasyon uygulamaları.", new DateTime(2026, 12, 15, 17, 0, 0, 0, DateTimeKind.Unspecified), false, "Online", "https://meet.google.com/abc-defg-hij", 1, null, 100, "frontend-entegrasyonu-atolyesi", new DateTime(2026, 12, 15, 9, 0, 0, 0, DateTimeKind.Unspecified), "Frontend Entegrasyonu Atölyesi" },
                    { 5, 2, null, "EF Core ve MySQL performans ipuçları.", new DateTime(2026, 12, 20, 15, 0, 0, 0, DateTimeKind.Unspecified), false, "Online", "https://zoom.us/j/987654", 1, null, null, "veritabani-optimizasyonu", new DateTime(2026, 12, 20, 13, 0, 0, 0, DateTimeKind.Unspecified), "Veritabanı Optimizasyonu" },
                    { 6, 1, null, "Konteyner mimarisine giriş.", new DateTime(2026, 12, 22, 12, 0, 0, 0, DateTimeKind.Unspecified), false, "Fiziksel", null, 1, "Eğitim Sınıfı 1", 40, "docker-temelleri", new DateTime(2026, 12, 22, 10, 0, 0, 0, DateTimeKind.Unspecified), "Docker Temelleri" },
                    { 7, 2, null, "Kurum içi güvenlik kuralları.", new DateTime(2026, 12, 28, 16, 0, 0, 0, DateTimeKind.Unspecified), false, "Online", "https://zoom.us/j/112233", 2, null, 500, "siber-guvenlik-farkindaligi", new DateTime(2026, 12, 28, 14, 0, 0, 0, DateTimeKind.Unspecified), "Siber Güvenlik Farkındalığı" },
                    { 8, 3, null, "Stajyerlerin geliştirdiği Eğitim Portalı demosu.", new DateTime(2026, 12, 31, 14, 0, 0, 0, DateTimeKind.Unspecified), false, "Fiziksel", null, 1, "BİM Ana Konferans Salonu", 150, "stajyer-proje-sunumlari", new DateTime(2026, 12, 31, 10, 0, 0, 0, DateTimeKind.Unspecified), "Stajyer Proje Sunumları" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Events",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Events",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Events",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Events",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Events",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Events",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Events",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Events",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 3);
        }
    }
}
