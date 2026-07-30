using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LegalFlow.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class v3 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Courts_Cases_CaseId",
                table: "Courts");

            migrationBuilder.DropIndex(
                name: "IX_Courts_CaseId",
                table: "Courts");

            migrationBuilder.DropColumn(
                name: "CaseId",
                table: "Courts");

            migrationBuilder.AddColumn<Guid>(
                name: "CourtId",
                table: "Cases",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "DocumentCategories",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111111"),
                column: "CreatedAt",
                value: new DateTime(2026, 7, 30, 4, 52, 11, 926, DateTimeKind.Utc).AddTicks(4821));

            migrationBuilder.UpdateData(
                table: "DocumentCategories",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222222"),
                column: "CreatedAt",
                value: new DateTime(2026, 7, 30, 4, 52, 11, 926, DateTimeKind.Utc).AddTicks(7452));

            migrationBuilder.UpdateData(
                table: "DocumentCategories",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-333333333333"),
                column: "CreatedAt",
                value: new DateTime(2026, 7, 30, 4, 52, 11, 926, DateTimeKind.Utc).AddTicks(7467));

            migrationBuilder.UpdateData(
                table: "DocumentCategories",
                keyColumn: "Id",
                keyValue: new Guid("44444444-4444-4444-4444-444444444444"),
                column: "CreatedAt",
                value: new DateTime(2026, 7, 30, 4, 52, 11, 926, DateTimeKind.Utc).AddTicks(7470));

            migrationBuilder.UpdateData(
                table: "DocumentCategories",
                keyColumn: "Id",
                keyValue: new Guid("55555555-5555-5555-5555-555555555555"),
                column: "CreatedAt",
                value: new DateTime(2026, 7, 30, 4, 52, 11, 926, DateTimeKind.Utc).AddTicks(7485));

            migrationBuilder.UpdateData(
                table: "DocumentCategories",
                keyColumn: "Id",
                keyValue: new Guid("66666666-6666-6666-6666-666666666666"),
                column: "CreatedAt",
                value: new DateTime(2026, 7, 30, 4, 52, 11, 926, DateTimeKind.Utc).AddTicks(7488));

            migrationBuilder.CreateIndex(
                name: "IX_Cases_CourtId",
                table: "Cases",
                column: "CourtId");

            migrationBuilder.AddForeignKey(
                name: "FK_Cases_Courts_CourtId",
                table: "Cases",
                column: "CourtId",
                principalTable: "Courts",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Cases_Courts_CourtId",
                table: "Cases");

            migrationBuilder.DropIndex(
                name: "IX_Cases_CourtId",
                table: "Cases");

            migrationBuilder.DropColumn(
                name: "CourtId",
                table: "Cases");

            migrationBuilder.AddColumn<Guid>(
                name: "CaseId",
                table: "Courts",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.UpdateData(
                table: "DocumentCategories",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111111"),
                column: "CreatedAt",
                value: new DateTime(2026, 7, 29, 0, 46, 23, 763, DateTimeKind.Utc).AddTicks(1104));

            migrationBuilder.UpdateData(
                table: "DocumentCategories",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222222"),
                column: "CreatedAt",
                value: new DateTime(2026, 7, 29, 0, 46, 23, 763, DateTimeKind.Utc).AddTicks(3723));

            migrationBuilder.UpdateData(
                table: "DocumentCategories",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-333333333333"),
                column: "CreatedAt",
                value: new DateTime(2026, 7, 29, 0, 46, 23, 763, DateTimeKind.Utc).AddTicks(3742));

            migrationBuilder.UpdateData(
                table: "DocumentCategories",
                keyColumn: "Id",
                keyValue: new Guid("44444444-4444-4444-4444-444444444444"),
                column: "CreatedAt",
                value: new DateTime(2026, 7, 29, 0, 46, 23, 763, DateTimeKind.Utc).AddTicks(3745));

            migrationBuilder.UpdateData(
                table: "DocumentCategories",
                keyColumn: "Id",
                keyValue: new Guid("55555555-5555-5555-5555-555555555555"),
                column: "CreatedAt",
                value: new DateTime(2026, 7, 29, 0, 46, 23, 763, DateTimeKind.Utc).AddTicks(3749));

            migrationBuilder.UpdateData(
                table: "DocumentCategories",
                keyColumn: "Id",
                keyValue: new Guid("66666666-6666-6666-6666-666666666666"),
                column: "CreatedAt",
                value: new DateTime(2026, 7, 29, 0, 46, 23, 763, DateTimeKind.Utc).AddTicks(3752));

            migrationBuilder.CreateIndex(
                name: "IX_Courts_CaseId",
                table: "Courts",
                column: "CaseId");

            migrationBuilder.AddForeignKey(
                name: "FK_Courts_Cases_CaseId",
                table: "Courts",
                column: "CaseId",
                principalTable: "Cases",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
