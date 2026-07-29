using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LegalFlow.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class addpropertiesDocumentCategory : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "CreatedByUserId",
                table: "Specialization",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "DeletedByUserId",
                table: "Specialization",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "UpdatedByUserId",
                table: "Specialization",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "CreatedByUserId",
                table: "Sessions",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "DeletedByUserId",
                table: "Sessions",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "UpdatedByUserId",
                table: "Sessions",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "CreatedByUserId",
                table: "Review",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "DeletedByUserId",
                table: "Review",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "UpdatedByUserId",
                table: "Review",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "CreatedByUserId",
                table: "Notifications",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "DeletedByUserId",
                table: "Notifications",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "UpdatedByUserId",
                table: "Notifications",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "CreatedByUserId",
                table: "MessageAttachments",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "DeletedByUserId",
                table: "MessageAttachments",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "UpdatedByUserId",
                table: "MessageAttachments",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "CreatedByUserId",
                table: "DocumentSections",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "DeletedByUserId",
                table: "DocumentSections",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "UpdatedByUserId",
                table: "DocumentSections",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "CreatedByUserId",
                table: "Documents",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "DeletedByUserId",
                table: "Documents",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "UpdatedByUserId",
                table: "Documents",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "CreatedByUserId",
                table: "DocumentFieldValues",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "DeletedByUserId",
                table: "DocumentFieldValues",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "UpdatedByUserId",
                table: "DocumentFieldValues",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "CreatedByUserId",
                table: "DocumentFields",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "DeletedByUserId",
                table: "DocumentFields",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "UpdatedByUserId",
                table: "DocumentFields",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "CreatedByUserId",
                table: "DocumentCategories",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "DeletedByUserId",
                table: "DocumentCategories",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsAdmin",
                table: "DocumentCategories",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<Guid>(
                name: "UpdatedByUserId",
                table: "DocumentCategories",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "CreatedByUserId",
                table: "Courts",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "DeletedByUserId",
                table: "Courts",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "UpdatedByUserId",
                table: "Courts",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "CreatedByUserId",
                table: "ConversationLawyerAIs",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "DeletedByUserId",
                table: "ConversationLawyerAIs",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "UpdatedByUserId",
                table: "ConversationLawyerAIs",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "CreatedByUserId",
                table: "ConversationLawyerAIMessages",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "DeletedByUserId",
                table: "ConversationLawyerAIMessages",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "UpdatedByUserId",
                table: "ConversationLawyerAIMessages",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "DeletedByUserId",
                table: "Consultation",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "UpdatedByUserId",
                table: "Consultation",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "CreatedByUserId",
                table: "ClientMessages",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "DeletedByUserId",
                table: "ClientMessages",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "UpdatedByUserId",
                table: "ClientMessages",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "CreatedByUserId",
                table: "Claims",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "DeletedByUserId",
                table: "Claims",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "UpdatedByUserId",
                table: "Claims",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "DeletedByUserId",
                table: "Cases",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "UpdatedByUserId",
                table: "Cases",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "CreatedByUserId",
                table: "CaseParties",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "DeletedByUserId",
                table: "CaseParties",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "UpdatedByUserId",
                table: "CaseParties",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "CreatedByUserId",
                table: "CaseAssignments",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "DeletedByUserId",
                table: "CaseAssignments",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "UpdatedByUserId",
                table: "CaseAssignments",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "DocumentCategories",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111111"),
                columns: new[] { "CreatedAt", "CreatedByUserId", "DeletedByUserId", "IsAdmin", "UpdatedByUserId" },
                values: new object[] { new DateTime(2026, 7, 26, 20, 55, 7, 5, DateTimeKind.Utc).AddTicks(2602), null, null, false, null });

            migrationBuilder.UpdateData(
                table: "DocumentCategories",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222222"),
                columns: new[] { "CreatedAt", "CreatedByUserId", "DeletedByUserId", "IsAdmin", "UpdatedByUserId" },
                values: new object[] { new DateTime(2026, 7, 26, 20, 55, 7, 5, DateTimeKind.Utc).AddTicks(4518), null, null, false, null });

            migrationBuilder.UpdateData(
                table: "DocumentCategories",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-333333333333"),
                columns: new[] { "CreatedAt", "CreatedByUserId", "DeletedByUserId", "IsAdmin", "UpdatedByUserId" },
                values: new object[] { new DateTime(2026, 7, 26, 20, 55, 7, 5, DateTimeKind.Utc).AddTicks(4554), null, null, false, null });

            migrationBuilder.UpdateData(
                table: "DocumentCategories",
                keyColumn: "Id",
                keyValue: new Guid("44444444-4444-4444-4444-444444444444"),
                columns: new[] { "CreatedAt", "CreatedByUserId", "DeletedByUserId", "IsAdmin", "UpdatedByUserId" },
                values: new object[] { new DateTime(2026, 7, 26, 20, 55, 7, 5, DateTimeKind.Utc).AddTicks(4556), null, null, false, null });

            migrationBuilder.UpdateData(
                table: "DocumentCategories",
                keyColumn: "Id",
                keyValue: new Guid("55555555-5555-5555-5555-555555555555"),
                columns: new[] { "CreatedAt", "CreatedByUserId", "DeletedByUserId", "IsAdmin", "UpdatedByUserId" },
                values: new object[] { new DateTime(2026, 7, 26, 20, 55, 7, 5, DateTimeKind.Utc).AddTicks(4559), null, null, false, null });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CreatedByUserId",
                table: "Specialization");

            migrationBuilder.DropColumn(
                name: "DeletedByUserId",
                table: "Specialization");

            migrationBuilder.DropColumn(
                name: "UpdatedByUserId",
                table: "Specialization");

            migrationBuilder.DropColumn(
                name: "CreatedByUserId",
                table: "Sessions");

            migrationBuilder.DropColumn(
                name: "DeletedByUserId",
                table: "Sessions");

            migrationBuilder.DropColumn(
                name: "UpdatedByUserId",
                table: "Sessions");

            migrationBuilder.DropColumn(
                name: "CreatedByUserId",
                table: "Review");

            migrationBuilder.DropColumn(
                name: "DeletedByUserId",
                table: "Review");

            migrationBuilder.DropColumn(
                name: "UpdatedByUserId",
                table: "Review");

            migrationBuilder.DropColumn(
                name: "CreatedByUserId",
                table: "Notifications");

            migrationBuilder.DropColumn(
                name: "DeletedByUserId",
                table: "Notifications");

            migrationBuilder.DropColumn(
                name: "UpdatedByUserId",
                table: "Notifications");

            migrationBuilder.DropColumn(
                name: "CreatedByUserId",
                table: "MessageAttachments");

            migrationBuilder.DropColumn(
                name: "DeletedByUserId",
                table: "MessageAttachments");

            migrationBuilder.DropColumn(
                name: "UpdatedByUserId",
                table: "MessageAttachments");

            migrationBuilder.DropColumn(
                name: "CreatedByUserId",
                table: "DocumentSections");

            migrationBuilder.DropColumn(
                name: "DeletedByUserId",
                table: "DocumentSections");

            migrationBuilder.DropColumn(
                name: "UpdatedByUserId",
                table: "DocumentSections");

            migrationBuilder.DropColumn(
                name: "CreatedByUserId",
                table: "Documents");

            migrationBuilder.DropColumn(
                name: "DeletedByUserId",
                table: "Documents");

            migrationBuilder.DropColumn(
                name: "UpdatedByUserId",
                table: "Documents");

            migrationBuilder.DropColumn(
                name: "CreatedByUserId",
                table: "DocumentFieldValues");

            migrationBuilder.DropColumn(
                name: "DeletedByUserId",
                table: "DocumentFieldValues");

            migrationBuilder.DropColumn(
                name: "UpdatedByUserId",
                table: "DocumentFieldValues");

            migrationBuilder.DropColumn(
                name: "CreatedByUserId",
                table: "DocumentFields");

            migrationBuilder.DropColumn(
                name: "DeletedByUserId",
                table: "DocumentFields");

            migrationBuilder.DropColumn(
                name: "UpdatedByUserId",
                table: "DocumentFields");

            migrationBuilder.DropColumn(
                name: "CreatedByUserId",
                table: "DocumentCategories");

            migrationBuilder.DropColumn(
                name: "DeletedByUserId",
                table: "DocumentCategories");

            migrationBuilder.DropColumn(
                name: "IsAdmin",
                table: "DocumentCategories");

            migrationBuilder.DropColumn(
                name: "UpdatedByUserId",
                table: "DocumentCategories");

            migrationBuilder.DropColumn(
                name: "CreatedByUserId",
                table: "Courts");

            migrationBuilder.DropColumn(
                name: "DeletedByUserId",
                table: "Courts");

            migrationBuilder.DropColumn(
                name: "UpdatedByUserId",
                table: "Courts");

            migrationBuilder.DropColumn(
                name: "CreatedByUserId",
                table: "ConversationLawyerAIs");

            migrationBuilder.DropColumn(
                name: "DeletedByUserId",
                table: "ConversationLawyerAIs");

            migrationBuilder.DropColumn(
                name: "UpdatedByUserId",
                table: "ConversationLawyerAIs");

            migrationBuilder.DropColumn(
                name: "CreatedByUserId",
                table: "ConversationLawyerAIMessages");

            migrationBuilder.DropColumn(
                name: "DeletedByUserId",
                table: "ConversationLawyerAIMessages");

            migrationBuilder.DropColumn(
                name: "UpdatedByUserId",
                table: "ConversationLawyerAIMessages");

            migrationBuilder.DropColumn(
                name: "DeletedByUserId",
                table: "Consultation");

            migrationBuilder.DropColumn(
                name: "UpdatedByUserId",
                table: "Consultation");

            migrationBuilder.DropColumn(
                name: "CreatedByUserId",
                table: "ClientMessages");

            migrationBuilder.DropColumn(
                name: "DeletedByUserId",
                table: "ClientMessages");

            migrationBuilder.DropColumn(
                name: "UpdatedByUserId",
                table: "ClientMessages");

            migrationBuilder.DropColumn(
                name: "CreatedByUserId",
                table: "Claims");

            migrationBuilder.DropColumn(
                name: "DeletedByUserId",
                table: "Claims");

            migrationBuilder.DropColumn(
                name: "UpdatedByUserId",
                table: "Claims");

            migrationBuilder.DropColumn(
                name: "DeletedByUserId",
                table: "Cases");

            migrationBuilder.DropColumn(
                name: "UpdatedByUserId",
                table: "Cases");

            migrationBuilder.DropColumn(
                name: "CreatedByUserId",
                table: "CaseParties");

            migrationBuilder.DropColumn(
                name: "DeletedByUserId",
                table: "CaseParties");

            migrationBuilder.DropColumn(
                name: "UpdatedByUserId",
                table: "CaseParties");

            migrationBuilder.DropColumn(
                name: "CreatedByUserId",
                table: "CaseAssignments");

            migrationBuilder.DropColumn(
                name: "DeletedByUserId",
                table: "CaseAssignments");

            migrationBuilder.DropColumn(
                name: "UpdatedByUserId",
                table: "CaseAssignments");

            migrationBuilder.UpdateData(
                table: "DocumentCategories",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111111"),
                column: "CreatedAt",
                value: new DateTime(2026, 7, 25, 19, 47, 57, 629, DateTimeKind.Utc).AddTicks(5879));

            migrationBuilder.UpdateData(
                table: "DocumentCategories",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222222"),
                column: "CreatedAt",
                value: new DateTime(2026, 7, 25, 19, 47, 57, 629, DateTimeKind.Utc).AddTicks(8001));

            migrationBuilder.UpdateData(
                table: "DocumentCategories",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-333333333333"),
                column: "CreatedAt",
                value: new DateTime(2026, 7, 25, 19, 47, 57, 629, DateTimeKind.Utc).AddTicks(8020));

            migrationBuilder.UpdateData(
                table: "DocumentCategories",
                keyColumn: "Id",
                keyValue: new Guid("44444444-4444-4444-4444-444444444444"),
                column: "CreatedAt",
                value: new DateTime(2026, 7, 25, 19, 47, 57, 629, DateTimeKind.Utc).AddTicks(8023));

            migrationBuilder.UpdateData(
                table: "DocumentCategories",
                keyColumn: "Id",
                keyValue: new Guid("55555555-5555-5555-5555-555555555555"),
                column: "CreatedAt",
                value: new DateTime(2026, 7, 25, 19, 47, 57, 629, DateTimeKind.Utc).AddTicks(8026));
        }
    }
}
