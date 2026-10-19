using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace EgitimPortali.Core.Migrations
{
    /// <inheritdoc />
    public partial class AddSeedDataFixed : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Announcements",
                columns: new[] { "Id", "CategoryId", "Content", "IsDeleted", "PriorityLevel", "PublishDate", "Title" },
                values: new object[,]
                {
                    { 1, 1, "Kurum içi tüm eğitim ve etkinlik kayıtlarını artık bu sistem üzerinden yapabilirsiniz.", false, "Normal", new DateTime(2026, 10, 16, 15, 17, 19, 343, DateTimeKind.Local).AddTicks(8204), "Yeni Eğitim Portalı Yayında!" },
                    { 2, 1, "Backend yeteneklerinizi geliştirmek için planlanan .NET 10 Bootcamp kayıtlarını kaçırmayın.", false, "Normal", new DateTime(2026, 10, 16, 15, 17, 19, 344, DateTimeKind.Local).AddTicks(2510), "C# Kampı Kayıtları Başladı" },
                    { 3, 1, "Yıl sonu proje demoları 31 Aralık tarihinde BİM Ana Konferans Salonunda gerçekleştirilecektir.", false, "Normal", new DateTime(2026, 10, 16, 15, 17, 19, 344, DateTimeKind.Local).AddTicks(2517), "Stajyer Sunumları Geri Sayım" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Announcements",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Announcements",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Announcements",
                keyColumn: "Id",
                keyValue: 3);
        }
    }
}
