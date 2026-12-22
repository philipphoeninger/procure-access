using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ProcureAccess.Modules.Moderation.Persistence.Migrations
{
    /// <summary>
    /// The first migration of the Moderation module's own context (ADR-014; S9-12): the schema
    /// <c>moderation</c> and the table <c>ContentReports</c> (ARCHITECTURE §5.6, SPEC §8.33) — the
    /// entry, the version shown, the reporter, reason, description, state and outcome. No foreign
    /// key: the entry lives in the Directory's context, the reporter in IdentityAccess.
    /// </summary>
    internal partial class InitialModeration : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "moderation");

            migrationBuilder.CreateTable(
                name: "ContentReports",
                schema: "moderation",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    PublishedEntryId = table.Column<Guid>(type: "uuid", nullable: false),
                    PublishedEntryVersionId = table.Column<Guid>(type: "uuid", nullable: true),
                    CounterStatementId = table.Column<Guid>(type: "uuid", nullable: true),
                    ReporterUserId = table.Column<string>(type: "character varying(450)", maxLength: 450, nullable: true),
                    Reason = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    Description = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: false),
                    State = table.Column<string>(type: "character varying(16)", maxLength: 16, nullable: false),
                    Outcome = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: true),
                    ClosedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ContentReports", x => x.Id);
                    table.CheckConstraint("CK_ContentReports_ClosedWithOutcome", "(\"State\" = 'Closed') = (\"Outcome\" IS NOT NULL) AND (\"Outcome\" IS NULL) = (\"ClosedAt\" IS NULL)");
                    table.CheckConstraint("CK_ContentReports_VersionOrStatement", "(\"PublishedEntryVersionId\" IS NULL) <> (\"CounterStatementId\" IS NULL)");
                });

            migrationBuilder.CreateIndex(
                name: "IX_ContentReports_OneOpenPerReporterAndEntry",
                schema: "moderation",
                table: "ContentReports",
                columns: new[] { "ReporterUserId", "PublishedEntryId" },
                unique: true,
                filter: "\"State\" = 'Open' AND \"CounterStatementId\" IS NULL AND \"ReporterUserId\" IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_ContentReports_PublishedEntryId_State_CreatedAt",
                schema: "moderation",
                table: "ContentReports",
                columns: new[] { "PublishedEntryId", "State", "CreatedAt" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ContentReports",
                schema: "moderation");
        }
    }
}
