using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ProcureAccess.Modules.Workspace.Persistence.Migrations
{
    /// <summary>
    /// <c>StatementChangedAt</c> on candidate products: when something a candidate would publish
    /// last changed (S8-10b; SPEC R-PUB-09). Existing rows start at their last change.
    /// </summary>
    internal partial class CandidateStatementStamp : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "StatementChangedAt",
                schema: "workspace",
                table: "CandidateProducts",
                type: "timestamp with time zone",
                nullable: false,
                defaultValue: new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)));

            // Rows from before: nothing says which change it was, so the last one counts.
            migrationBuilder.Sql("""UPDATE workspace."CandidateProducts" SET "StatementChangedAt" = "ModifiedAt";""");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "StatementChangedAt",
                schema: "workspace",
                table: "CandidateProducts");
        }
    }
}
