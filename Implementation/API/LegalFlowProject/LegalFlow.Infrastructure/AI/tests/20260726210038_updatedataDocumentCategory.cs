using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LegalFlow.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class updatedataDocumentCategory : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "DocumentCategories",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111111"),
                columns: new[] { "CreatedAt", "IsAdmin", "Name", "StorageFolder" },
                values: new object[] { new DateTime(2026, 7, 26, 21, 0, 36, 379, DateTimeKind.Utc).AddTicks(2513), true, "مذكرة دفاع", "DefenseMemos" });

            migrationBuilder.UpdateData(
                table: "DocumentCategories",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222222"),
                columns: new[] { "CreatedAt", "IsAdmin", "Name", "StorageFolder" },
                values: new object[] { new DateTime(2026, 7, 26, 21, 0, 36, 379, DateTimeKind.Utc).AddTicks(5443), true, "مذكرة جواب", "ReplyMemos" });

            migrationBuilder.UpdateData(
                table: "DocumentCategories",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-333333333333"),
                columns: new[] { "CreatedAt", "IsAdmin", "Name", "StorageFolder" },
                values: new object[] { new DateTime(2026, 7, 26, 21, 0, 36, 379, DateTimeKind.Utc).AddTicks(5464), true, "عقد إيجار", "LeaseContracts" });

            migrationBuilder.UpdateData(
                table: "DocumentCategories",
                keyColumn: "Id",
                keyValue: new Guid("44444444-4444-4444-4444-444444444444"),
                columns: new[] { "CreatedAt", "IsAdmin", "Name", "StorageFolder" },
                values: new object[] { new DateTime(2026, 7, 26, 21, 0, 36, 379, DateTimeKind.Utc).AddTicks(5472), true, "عقد عمل", "EmploymentContracts" });

            migrationBuilder.UpdateData(
                table: "DocumentCategories",
                keyColumn: "Id",
                keyValue: new Guid("55555555-5555-5555-5555-555555555555"),
                columns: new[] { "CreatedAt", "IsAdmin", "Name", "StorageFolder" },
                values: new object[] { new DateTime(2026, 7, 26, 21, 0, 36, 379, DateTimeKind.Utc).AddTicks(5475), true, "دعوى قضائية", "Lawsuits" });

            migrationBuilder.InsertData(
                table: "DocumentCategories",
                columns: new[] { "Id", "CreatedAt", "CreatedByUserId", "DeletedByUserId", "IsAdmin", "Name", "StorageFolder", "UpdatedByUserId" },
                values: new object[] { new Guid("66666666-6666-6666-6666-666666666666"), new DateTime(2026, 7, 26, 21, 0, 36, 379, DateTimeKind.Utc).AddTicks(5478), null, null, true, "لائحة اعتراضية", "ObjectionPleadings", null });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "DocumentCategories",
                keyColumn: "Id",
                keyValue: new Guid("66666666-6666-6666-6666-666666666666"));

            migrationBuilder.UpdateData(
                table: "DocumentCategories",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111111"),
                columns: new[] { "CreatedAt", "IsAdmin", "Name", "StorageFolder" },
                values: new object[] { new DateTime(2026, 7, 26, 20, 55, 7, 5, DateTimeKind.Utc).AddTicks(2602), false, "صحيفة دعوى", "Statements" });

            migrationBuilder.UpdateData(
                table: "DocumentCategories",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222222"),
                columns: new[] { "CreatedAt", "IsAdmin", "Name", "StorageFolder" },
                values: new object[] { new DateTime(2026, 7, 26, 20, 55, 7, 5, DateTimeKind.Utc).AddTicks(4518), false, "عقد", "Contracts" });

            migrationBuilder.UpdateData(
                table: "DocumentCategories",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-333333333333"),
                columns: new[] { "CreatedAt", "IsAdmin", "Name", "StorageFolder" },
                values: new object[] { new DateTime(2026, 7, 26, 20, 55, 7, 5, DateTimeKind.Utc).AddTicks(4554), false, "حكم", "Judgments" });

            migrationBuilder.UpdateData(
                table: "DocumentCategories",
                keyColumn: "Id",
                keyValue: new Guid("44444444-4444-4444-4444-444444444444"),
                columns: new[] { "CreatedAt", "IsAdmin", "Name", "StorageFolder" },
                values: new object[] { new DateTime(2026, 7, 26, 20, 55, 7, 5, DateTimeKind.Utc).AddTicks(4556), false, "إيصال", "Receipts" });

            migrationBuilder.UpdateData(
                table: "DocumentCategories",
                keyColumn: "Id",
                keyValue: new Guid("55555555-5555-5555-5555-555555555555"),
                columns: new[] { "CreatedAt", "IsAdmin", "Name", "StorageFolder" },
                values: new object[] { new DateTime(2026, 7, 26, 20, 55, 7, 5, DateTimeKind.Utc).AddTicks(4559), false, "أخرى", "Others" });
        }
    }
}
