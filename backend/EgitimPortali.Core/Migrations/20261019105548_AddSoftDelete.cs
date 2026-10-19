using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EgitimPortali.Core.Migrations
{
    /// <inheritdoc />
    public partial class AddSoftDelete : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "FullName",
                table: "ContactMessages",
                newName: "SenderName");

            migrationBuilder.RenameColumn(
                name: "Email",
                table: "ContactMessages",
                newName: "SenderEmail");

            migrationBuilder.UpdateData(
                table: "ContactMessages",
                keyColumn: "Subject",
                keyValue: null,
                column: "Subject",
                value: "");

            migrationBuilder.AlterColumn<string>(
                name: "Subject",
                table: "ContactMessages",
                type: "longtext",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "longtext",
                oldNullable: true)
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<DateTime>(
                name: "DeletedAt",
                table: "ContactMessages",
                type: "datetime(6)",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsDeleted",
                table: "ContactMessages",
                type: "tinyint(1)",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsRead",
                table: "ContactMessages",
                type: "tinyint(1)",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsPinned",
                table: "Announcements",
                type: "tinyint(1)",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsSilent",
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

            migrationBuilder.UpdateData(
                table: "Announcements",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "IsPinned", "IsSilent", "OrganizerUnitId", "PublishDate" },
                values: new object[] { false, false, 0, new DateTime(2026, 10, 19, 13, 55, 47, 300, DateTimeKind.Local).AddTicks(5071) });

            migrationBuilder.UpdateData(
                table: "Announcements",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "IsPinned", "IsSilent", "OrganizerUnitId", "PublishDate" },
                values: new object[] { false, false, 0, new DateTime(2026, 10, 19, 13, 55, 47, 300, DateTimeKind.Local).AddTicks(7648) });

            migrationBuilder.UpdateData(
                table: "Announcements",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "IsPinned", "IsSilent", "OrganizerUnitId", "PublishDate" },
                values: new object[] { false, false, 0, new DateTime(2026, 10, 19, 13, 55, 47, 300, DateTimeKind.Local).AddTicks(7654) });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DeletedAt",
                table: "ContactMessages");

            migrationBuilder.DropColumn(
                name: "IsDeleted",
                table: "ContactMessages");

            migrationBuilder.DropColumn(
                name: "IsRead",
                table: "ContactMessages");

            migrationBuilder.DropColumn(
                name: "IsPinned",
                table: "Announcements");

            migrationBuilder.DropColumn(
                name: "IsSilent",
                table: "Announcements");

            migrationBuilder.DropColumn(
                name: "OrganizerUnitId",
                table: "Announcements");

            migrationBuilder.RenameColumn(
                name: "SenderName",
                table: "ContactMessages",
                newName: "FullName");

            migrationBuilder.RenameColumn(
                name: "SenderEmail",
                table: "ContactMessages",
                newName: "Email");

            migrationBuilder.AlterColumn<string>(
                name: "Subject",
                table: "ContactMessages",
                type: "longtext",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "longtext")
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.UpdateData(
                table: "Announcements",
                keyColumn: "Id",
                keyValue: 1,
                column: "PublishDate",
                value: new DateTime(2026, 10, 16, 15, 17, 19, 343, DateTimeKind.Local).AddTicks(8204));

            migrationBuilder.UpdateData(
                table: "Announcements",
                keyColumn: "Id",
                keyValue: 2,
                column: "PublishDate",
                value: new DateTime(2026, 10, 16, 15, 17, 19, 344, DateTimeKind.Local).AddTicks(2510));

            migrationBuilder.UpdateData(
                table: "Announcements",
                keyColumn: "Id",
                keyValue: 3,
                column: "PublishDate",
                value: new DateTime(2026, 10, 16, 15, 17, 19, 344, DateTimeKind.Local).AddTicks(2517));
        }
    }
}
