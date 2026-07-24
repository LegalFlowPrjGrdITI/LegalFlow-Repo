using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LegalFlow.Infrastructure.Data.Migrations
{
    /// <inheritdoc />
    public partial class UpdateClientChat : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ClientMessages_Conversations_ConversationId",
                table: "ClientMessages");

            migrationBuilder.DropTable(
                name: "Conversations");

            migrationBuilder.DropIndex(
                name: "IX_ClientMessages_ConversationId_CreatedAt",
                table: "ClientMessages");

            migrationBuilder.DropColumn(
                name: "MessageType",
                table: "ClientMessages");

            migrationBuilder.RenameColumn(
                name: "ConversationId",
                table: "ClientMessages",
                newName: "LawyerId");

            migrationBuilder.RenameIndex(
                name: "IX_ClientMessages_ConversationId",
                table: "ClientMessages",
                newName: "IX_ClientMessages_LawyerId");

            migrationBuilder.AddColumn<string>(
                name: "StoredFileName",
                table: "MessageAttachments",
                type: "nvarchar(255)",
                maxLength: 255,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AlterColumn<string>(
                name: "Text",
                table: "ClientMessages",
                type: "nvarchar(4000)",
                maxLength: 4000,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(4000)",
                oldMaxLength: 4000);

            migrationBuilder.AddColumn<Guid>(
                name: "ClientId",
                table: "ClientMessages",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<bool>(
                name: "IsRead",
                table: "ClientMessages",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.CreateIndex(
                name: "IX_ClientMessages_ClientId_LawyerId_CreatedAt",
                table: "ClientMessages",
                columns: new[] { "ClientId", "LawyerId", "CreatedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_ClientMessages_ClientId_LawyerId_IsRead",
                table: "ClientMessages",
                columns: new[] { "ClientId", "LawyerId", "IsRead" });

            migrationBuilder.AddForeignKey(
                name: "FK_ClientMessages_AspNetUsers_ClientId",
                table: "ClientMessages",
                column: "ClientId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ClientMessages_Lawyers_LawyerId",
                table: "ClientMessages",
                column: "LawyerId",
                principalTable: "Lawyers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ClientMessages_AspNetUsers_ClientId",
                table: "ClientMessages");

            migrationBuilder.DropForeignKey(
                name: "FK_ClientMessages_Lawyers_LawyerId",
                table: "ClientMessages");

            migrationBuilder.DropIndex(
                name: "IX_ClientMessages_ClientId_LawyerId_CreatedAt",
                table: "ClientMessages");

            migrationBuilder.DropIndex(
                name: "IX_ClientMessages_ClientId_LawyerId_IsRead",
                table: "ClientMessages");

            migrationBuilder.DropColumn(
                name: "StoredFileName",
                table: "MessageAttachments");

            migrationBuilder.DropColumn(
                name: "ClientId",
                table: "ClientMessages");

            migrationBuilder.DropColumn(
                name: "IsRead",
                table: "ClientMessages");

            migrationBuilder.RenameColumn(
                name: "LawyerId",
                table: "ClientMessages",
                newName: "ConversationId");

            migrationBuilder.RenameIndex(
                name: "IX_ClientMessages_LawyerId",
                table: "ClientMessages",
                newName: "IX_ClientMessages_ConversationId");

            migrationBuilder.AlterColumn<string>(
                name: "Text",
                table: "ClientMessages",
                type: "nvarchar(4000)",
                maxLength: 4000,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(4000)",
                oldMaxLength: 4000,
                oldNullable: true);

            migrationBuilder.AddColumn<int>(
                name: "MessageType",
                table: "ClientMessages",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "Conversations",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ClientId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    LawyerId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    LastMessageAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Conversations", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Conversations_Clients_ClientId",
                        column: x => x.ClientId,
                        principalTable: "Clients",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Conversations_Lawyers_LawyerId",
                        column: x => x.LawyerId,
                        principalTable: "Lawyers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ClientMessages_ConversationId_CreatedAt",
                table: "ClientMessages",
                columns: new[] { "ConversationId", "CreatedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_Conversations_ClientId_LawyerId",
                table: "Conversations",
                columns: new[] { "ClientId", "LawyerId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Conversations_LawyerId",
                table: "Conversations",
                column: "LawyerId");

            migrationBuilder.AddForeignKey(
                name: "FK_ClientMessages_Conversations_ConversationId",
                table: "ClientMessages",
                column: "ConversationId",
                principalTable: "Conversations",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
