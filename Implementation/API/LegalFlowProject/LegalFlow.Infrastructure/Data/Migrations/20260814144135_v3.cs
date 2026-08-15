using Microsoft.EntityFrameworkCore.Migrations;
using System;

#nullable disable

namespace LegalFlow.Infrastructure.Data.Migrations
{
    /// <inheritdoc />
    public partial class v3 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
             name: "ReminderSent",
             table: "Sessions",
             type: "bit",
             nullable: true);

            migrationBuilder.UpdateData(
                table: "DocumentCategories",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111111"),
                column: "CreatedAt",
                value: new DateTime(2026, 8, 14, 14, 41, 32, 907, DateTimeKind.Utc).AddTicks(9368));

            migrationBuilder.UpdateData(
                table: "DocumentCategories",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222222"),
                column: "CreatedAt",
                value: new DateTime(2026, 8, 14, 14, 41, 32, 908, DateTimeKind.Utc).AddTicks(2244));

            migrationBuilder.UpdateData(
                table: "DocumentCategories",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-333333333333"),
                column: "CreatedAt",
                value: new DateTime(2026, 8, 14, 14, 41, 32, 908, DateTimeKind.Utc).AddTicks(2262));

            migrationBuilder.UpdateData(
                table: "DocumentCategories",
                keyColumn: "Id",
                keyValue: new Guid("44444444-4444-4444-4444-444444444444"),
                column: "CreatedAt",
                value: new DateTime(2026, 8, 14, 14, 41, 32, 908, DateTimeKind.Utc).AddTicks(2266));

            migrationBuilder.UpdateData(
                table: "DocumentCategories",
                keyColumn: "Id",
                keyValue: new Guid("55555555-5555-5555-5555-555555555555"),
                column: "CreatedAt",
                value: new DateTime(2026, 8, 14, 14, 41, 32, 908, DateTimeKind.Utc).AddTicks(2269));

            migrationBuilder.UpdateData(
                table: "DocumentCategories",
                keyColumn: "Id",
                keyValue: new Guid("66666666-6666-6666-6666-666666666666"),
                column: "CreatedAt",
                value: new DateTime(2026, 8, 14, 14, 41, 32, 908, DateTimeKind.Utc).AddTicks(2272));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "DocumentCategories",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111111"),
                column: "CreatedAt",
                value: new DateTime(2026, 8, 14, 14, 38, 11, 155, DateTimeKind.Utc).AddTicks(4411));

            migrationBuilder.UpdateData(
                table: "DocumentCategories",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222222"),
                column: "CreatedAt",
                value: new DateTime(2026, 8, 14, 14, 38, 11, 155, DateTimeKind.Utc).AddTicks(8315));

            migrationBuilder.UpdateData(
                table: "DocumentCategories",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-333333333333"),
                column: "CreatedAt",
                value: new DateTime(2026, 8, 14, 14, 38, 11, 155, DateTimeKind.Utc).AddTicks(8340));

            migrationBuilder.UpdateData(
                table: "DocumentCategories",
                keyColumn: "Id",
                keyValue: new Guid("44444444-4444-4444-4444-444444444444"),
                column: "CreatedAt",
                value: new DateTime(2026, 8, 14, 14, 38, 11, 155, DateTimeKind.Utc).AddTicks(8345));

            migrationBuilder.UpdateData(
                table: "DocumentCategories",
                keyColumn: "Id",
                keyValue: new Guid("55555555-5555-5555-5555-555555555555"),
                column: "CreatedAt",
                value: new DateTime(2026, 8, 14, 14, 38, 11, 155, DateTimeKind.Utc).AddTicks(8350));

            migrationBuilder.UpdateData(
                table: "DocumentCategories",
                keyColumn: "Id",
                keyValue: new Guid("66666666-6666-6666-6666-666666666666"),
                column: "CreatedAt",
                value: new DateTime(2026, 8, 14, 14, 38, 11, 155, DateTimeKind.Utc).AddTicks(8370));
        }
    }
}
