using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ProcureAccess.Modules.Directory.Persistence.Migrations
{
    /// <summary>
    /// The identity resolver's index (S7-23, PUB-07; ARCHITECTURE §5.5): the PostgreSQL extension
    /// <c>pg_trgm</c> (contrib, trusted since PostgreSQL 13: the owner of the database or a user
    /// with <c>CREATE</c> on it may create it; docs/TECHNICAL.md §4.3) and a GIN trigram index on
    /// the product name. <c>CREATE EXTENSION IF NOT EXISTS</c>: a server where an administrator
    /// created the extension before is left as it is.
    /// </summary>
    internal partial class AddProductNameTrigramIndex : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterDatabase()
                .Annotation("Npgsql:PostgresExtension:pg_trgm", ",,");

            migrationBuilder.CreateIndex(
                name: "IX_SoftwareProducts_Name_Trigram",
                schema: "directory",
                table: "SoftwareProducts",
                column: "Name")
                .Annotation("Npgsql:IndexMethod", "gin")
                .Annotation("Npgsql:IndexOperators", new[] { "gin_trgm_ops" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_SoftwareProducts_Name_Trigram",
                schema: "directory",
                table: "SoftwareProducts");

            migrationBuilder.AlterDatabase()
                .OldAnnotation("Npgsql:PostgresExtension:pg_trgm", ",,");
        }
    }
}
