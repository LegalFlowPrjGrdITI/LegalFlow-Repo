using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LegalFlow.Infrastructure.Data.Migrations
{
    /// <inheritdoc />
    public partial class addchatlawyerwithai : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ConversationLawyerAIs",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    LawyerId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ConversationLawyerAIs", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ConversationLawyerAIs_Lawyers_LawyerId",
                        column: x => x.LawyerId,
                        principalTable: "Lawyers",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "ConversationLawyerAIMessages",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ConversationId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Role = table.Column<int>(type: "int", nullable: false),
                    Content = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ConversationLawyerAIId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ConversationLawyerAIMessages", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ConversationLawyerAIMessages_ConversationLawyerAIs_ConversationLawyerAIId",
                        column: x => x.ConversationLawyerAIId,
                        principalTable: "ConversationLawyerAIs",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_ConversationLawyerAIMessages_Conversations_ConversationId",
                        column: x => x.ConversationId,
                        principalTable: "Conversations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ConversationLawyerAIMessages_ConversationId",
                table: "ConversationLawyerAIMessages",
                column: "ConversationId");

            migrationBuilder.CreateIndex(
                name: "IX_ConversationLawyerAIMessages_ConversationLawyerAIId",
                table: "ConversationLawyerAIMessages",
                column: "ConversationLawyerAIId");

            migrationBuilder.CreateIndex(
                name: "IX_ConversationLawyerAIs_LawyerId",
                table: "ConversationLawyerAIs",
                column: "LawyerId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ConversationLawyerAIMessages");

            migrationBuilder.DropTable(
                name: "ConversationLawyerAIs");
        }
    }
}
