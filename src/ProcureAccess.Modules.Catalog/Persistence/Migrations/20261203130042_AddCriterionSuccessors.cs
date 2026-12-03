using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ProcureAccess.Modules.Catalog.Persistence.Migrations
{
    /// <summary>
    /// A criterion can name several successors, so a split can be stored (TD-31, owner decision
    /// O-S7-10, S7-20): the single column <c>Criteria."SupersededByKey"</c> becomes the table
    /// <c>CriterionSuccessors</c>, one row per successor.
    /// </summary>
    /// <remarks>
    /// <para><b>Existing rows.</b> Every stored successor is copied into one row before the column
    /// goes, so a rename or a merge reads as before. Releases, revisions and the rows that join
    /// them are not touched: what a stored release contains does not change (CAT-05).</para>
    /// <para><b>Down.</b> The column holds one key, so of a split only the first successor in key
    /// order comes back; go down only before a release with a split is imported.</para>
    /// </remarks>
    internal partial class AddCriterionSuccessors : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "CriterionSuccessors",
                schema: "catalog",
                columns: table => new
                {
                    CriterionId = table.Column<int>(type: "integer", nullable: false),
                    SuccessorKey = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CriterionSuccessors", x => new { x.CriterionId, x.SuccessorKey });
                    table.ForeignKey(
                        name: "FK_CriterionSuccessors_Criteria_CriterionId",
                        column: x => x.CriterionId,
                        principalSchema: "catalog",
                        principalTable: "Criteria",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            // Carry the stored successors over before the column goes.
            migrationBuilder.Sql(
                """
                INSERT INTO catalog."CriterionSuccessors" ("CriterionId", "SuccessorKey")
                SELECT "Id", "SupersededByKey" FROM catalog."Criteria" WHERE "SupersededByKey" IS NOT NULL;
                """);

            migrationBuilder.DropColumn(
                name: "SupersededByKey",
                schema: "catalog",
                table: "Criteria");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "SupersededByKey",
                schema: "catalog",
                table: "Criteria",
                type: "character varying(64)",
                maxLength: 64,
                nullable: true);

            migrationBuilder.Sql(
                """
                UPDATE catalog."Criteria" AS c
                SET "SupersededByKey" = s."SuccessorKey"
                FROM (
                    SELECT "CriterionId", MIN("SuccessorKey" COLLATE "C") AS "SuccessorKey"
                    FROM catalog."CriterionSuccessors"
                    GROUP BY "CriterionId"
                ) AS s
                WHERE s."CriterionId" = c."Id";
                """);

            migrationBuilder.DropTable(
                name: "CriterionSuccessors",
                schema: "catalog");
        }
    }
}
