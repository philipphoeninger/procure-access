using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ProcureAccess.Modules.Directory.Persistence.Migrations
{
    /// <summary>
    /// The date of a withdrawal (S8-11; ARCHITECTURE §5.5, SPEC R-CTR-05, PRV-10): the nullable
    /// column <c>WithdrawnAt</c> of an entry and the CHECK constraint that exactly a withdrawn
    /// entry has it. No stored entry is withdrawn before this migration — the withdrawal comes
    /// with it —, so existing rows keep <c>null</c> and meet the constraint.
    /// </summary>
    internal partial class AddEntryWithdrawnAt : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "WithdrawnAt",
                schema: "directory",
                table: "PublishedEntries",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddCheckConstraint(
                name: "CK_PublishedEntries_State_WithdrawnAt",
                schema: "directory",
                table: "PublishedEntries",
                sql: "(\"State\" = 'Withdrawn') = (\"WithdrawnAt\" IS NOT NULL)");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "CK_PublishedEntries_State_WithdrawnAt",
                schema: "directory",
                table: "PublishedEntries");

            migrationBuilder.DropColumn(
                name: "WithdrawnAt",
                schema: "directory",
                table: "PublishedEntries");
        }
    }
}
