using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EgitimPortali.Core.Migrations
{
    /// <inheritdoc />
    public partial class DuyuruTablosunuGuncelle : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Announcements_Categories_CategoryId",
                table: "Announcements");

            migrationBuilder.DropIndex(
                name: "IX_Announcements_CategoryId",
                table: "Announcements");

            migrationBuilder.DropColumn(
                name: "DeletedAt",
                table: "ContactMessages");

            migrationBuilder.DropColumn(
                name: "IsPinned",
                table: "Announcements");

            migrationBuilder.DropColumn(
                name: "OrganizerUnitId",
                table: "Announcements");

            migrationBuilder.DropColumn(
                name: "PriorityLevel",
                table: "Announcements");

            migrationBuilder.RenameColumn(
                name: "PublishDate",
                table: "Announcements",
                newName: "CreatedAt");

            migrationBuilder.RenameColumn(
                name: "IsSilent",
                table: "Announcements",
                newName: "IsActive");

            migrationBuilder.UpdateData(
                table: "Announcements",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.UpdateData(
                table: "Announcements",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.UpdateData(
                table: "Announcements",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "IsActive",
                table: "Announcements",
                newName: "IsSilent");

            migrationBuilder.RenameColumn(
                name: "CreatedAt",
                table: "Announcements",
                newName: "PublishDate");

            migrationBuilder.AddColumn<DateTime>(
                name: "DeletedAt",
                table: "ContactMessages",
                type: "datetime(6)",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsPinned",
                table: "Announcements",
                type: "tinyint(1)",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "OrganizerUnitId",
                table: "Announcements",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "PriorityLevel",
                table: "Announcements",
                type: "longtext",
                nullable: false)
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.UpdateData(
                table: "Announcements",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "IsPinned", "OrganizerUnitId", "PriorityLevel", "PublishDate" },
                values: new object[] { false, 0, "Normal", new DateTime(2026, 11, 2, 11, 21, 14, 930, DateTimeKind.Local).AddTicks(4663) });

            migrationBuilder.UpdateData(
                table: "Announcements",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "IsPinned", "OrganizerUnitId", "PriorityLevel", "PublishDate" },
                values: new object[] { false, 0, "Normal", new DateTime(2026, 11, 2, 11, 21, 14, 930, DateTimeKind.Local).AddTicks(8589) });

            migrationBuilder.UpdateData(
                table: "Announcements",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "IsPinned", "OrganizerUnitId", "PriorityLevel", "PublishDate" },
                values: new object[] { false, 0, "Normal", new DateTime(2026, 11, 2, 11, 21, 14, 930, DateTimeKind.Local).AddTicks(8596) });

            migrationBuilder.CreateIndex(
                name: "IX_Announcements_CategoryId",
                table: "Announcements",
                column: "CategoryId");

            migrationBuilder.AddForeignKey(
                name: "FK_Announcements_Categories_CategoryId",
                table: "Announcements",
                column: "CategoryId",
                principalTable: "Categories",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
