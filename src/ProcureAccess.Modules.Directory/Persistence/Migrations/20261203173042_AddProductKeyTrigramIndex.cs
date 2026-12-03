using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ProcureAccess.Modules.Directory.Persistence.Migrations
{
    /// <summary>
    /// The directory search's index (S7-25, owner decision 5 (a); ARCHITECTURE §5.5): a GIN trigram
    /// index on <c>NormalizedKey</c> (name and vendor, lower case), which answers the search's
    /// <c>LIKE '%…%'</c>. The extension <c>pg_trgm</c> exists since <c>AddProductNameTrigramIndex</c>.
    /// </summary>
    internal partial class AddProductKeyTrigramIndex : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_SoftwareProducts_NormalizedKey_Trigram",
                schema: "directory",
                table: "SoftwareProducts",
                column: "NormalizedKey")
                .Annotation("Npgsql:IndexMethod", "gin")
                .Annotation("Npgsql:IndexOperators", new[] { "gin_trgm_ops" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_SoftwareProducts_NormalizedKey_Trigram",
                schema: "directory",
                table: "SoftwareProducts");
        }
    }
}
