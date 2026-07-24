using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LegalFlow.Infrastructure.Data.Migrations
{
    /// <inheritdoc />
    public partial class addchatlawyerwithaiن : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ConversationLawyerAIMessages_ConversationLawyerAIs_ConversationLawyerAIId",
                table: "ConversationLawyerAIMessages");

            migrationBuilder.DropForeignKey(
                name: "FK_ConversationLawyerAIMessages_Conversations_ConversationId",
                table: "ConversationLawyerAIMessages");

            migrationBuilder.DropIndex(
                name: "IX_ConversationLawyerAIMessages_ConversationId",
                table: "ConversationLawyerAIMessages");

            migrationBuilder.DropColumn(
                name: "ConversationId",
                table: "ConversationLawyerAIMessages");

            migrationBuilder.AlterColumn<Guid>(
                name: "ConversationLawyerAIId",
                table: "ConversationLawyerAIMessages",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_ConversationLawyerAIMessages_ConversationLawyerAIs_ConversationLawyerAIId",
                table: "ConversationLawyerAIMessages",
                column: "ConversationLawyerAIId",
                principalTable: "ConversationLawyerAIs",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ConversationLawyerAIMessages_ConversationLawyerAIs_ConversationLawyerAIId",
                table: "ConversationLawyerAIMessages");

            migrationBuilder.AlterColumn<Guid>(
                name: "ConversationLawyerAIId",
                table: "ConversationLawyerAIMessages",
                type: "uniqueidentifier",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier");

            migrationBuilder.AddColumn<Guid>(
                name: "ConversationId",
                table: "ConversationLawyerAIMessages",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.CreateIndex(
                name: "IX_ConversationLawyerAIMessages_ConversationId",
                table: "ConversationLawyerAIMessages",
                column: "ConversationId");

            migrationBuilder.AddForeignKey(
                name: "FK_ConversationLawyerAIMessages_ConversationLawyerAIs_ConversationLawyerAIId",
                table: "ConversationLawyerAIMessages",
                column: "ConversationLawyerAIId",
                principalTable: "ConversationLawyerAIs",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_ConversationLawyerAIMessages_Conversations_ConversationId",
                table: "ConversationLawyerAIMessages",
                column: "ConversationId",
                principalTable: "Conversations",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
