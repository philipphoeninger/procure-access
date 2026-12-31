using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ProcureAccess.Modules.Moderation.Persistence.Migrations
{
    /// <summary>
    /// The moderation log (S9-13a; ARCHITECTURE §5.6, SPEC R-MOD-14): the table
    /// <c>ModerationActions</c> — the entry, the version shown, the moderator, the action, the
    /// reason and the time — and the trigger that makes it append-only in the database (MOD-03):
    /// every <c>UPDATE</c> and <c>DELETE</c> of a row is refused, whatever sends it. No foreign
    /// key: the entry lives in the Directory's context, the moderator in IdentityAccess.
    /// </summary>
    internal partial class AddModerationActions : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ModerationActions",
                schema: "moderation",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    PublishedEntryId = table.Column<Guid>(type: "uuid", nullable: false),
                    PublishedEntryVersionId = table.Column<Guid>(type: "uuid", nullable: true),
                    CounterStatementId = table.Column<Guid>(type: "uuid", nullable: true),
                    ModeratorUserId = table.Column<string>(type: "character varying(450)", maxLength: 450, nullable: false),
                    Action = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    ReasonDe = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ModerationActions", x => x.Id);
                    table.CheckConstraint("CK_ModerationActions_ReasonUnlessBeginReview", "(\"Action\" = 'BeginReview') = (\"ReasonDe\" IS NULL)");
                });

            migrationBuilder.CreateIndex(
                name: "IX_ModerationActions_PublishedEntryId_CreatedAt",
                schema: "moderation",
                table: "ModerationActions",
                columns: new[] { "PublishedEntryId", "CreatedAt" });

            // MOD-03: the log is append-only. A row trigger, so the refusal does not depend on the
            // application: a statement of any client that would change or delete a row fails.
            migrationBuilder.Sql(
                """
                CREATE FUNCTION moderation.refuse_moderation_action_change() RETURNS trigger
                LANGUAGE plpgsql AS $$
                BEGIN
                    RAISE EXCEPTION 'moderation."ModerationActions" is append-only: a row is never changed or deleted (MOD-03)'
                        USING ERRCODE = 'restrict_violation';
                END
                $$;

                CREATE TRIGGER "TR_ModerationActions_AppendOnly"
                BEFORE UPDATE OR DELETE ON moderation."ModerationActions"
                FOR EACH ROW EXECUTE FUNCTION moderation.refuse_moderation_action_change();
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ModerationActions",
                schema: "moderation");

            migrationBuilder.Sql("DROP FUNCTION moderation.refuse_moderation_action_change();");
        }
    }
}
