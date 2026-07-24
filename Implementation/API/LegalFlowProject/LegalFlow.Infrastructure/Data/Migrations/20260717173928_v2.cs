using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LegalFlow.Infrastructure.Data.Migrations
{
    /// <inheritdoc />
    public partial class v2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CaseAssignments_Clients_ClientId",
                table: "CaseAssignments");
            migrationBuilder.DropIndex(
                name: "IX_Clients_NationalId",
                table: "Clients");
            migrationBuilder.AlterColumn<string>(
                name: "NationalId",
                table: "Clients",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(20)",
                oldMaxLength: 20);
            migrationBuilder.CreateIndex(
                name: "IX_Clients_NationalId",
                table: "Clients",
                column: "NationalId",
                unique: true,
                filter: "[NationalId] IS NOT NULL");

            migrationBuilder.AddForeignKey(
                name: "FK_CaseAssignments_Clients_ClientId",
                table: "CaseAssignments",
                column: "ClientId",
                principalTable: "Clients",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CaseAssignments_Clients_ClientId",
                table: "CaseAssignments");
            migrationBuilder.DropIndex(
                name: "IX_Clients_NationalId",
                table: "Clients");

            migrationBuilder.AlterColumn<string>(
                name: "NationalId",
                table: "Clients",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(20)",
                oldMaxLength: 20,
                oldNullable: true);
            migrationBuilder.CreateIndex(
                name: "IX_Clients_NationalId",
                table: "Clients",
                column: "NationalId",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_CaseAssignments_Clients_ClientId",
                table: "CaseAssignments",
                column: "ClientId",
                principalTable: "Clients",
                principalColumn: "Id");
        }
    }
}
