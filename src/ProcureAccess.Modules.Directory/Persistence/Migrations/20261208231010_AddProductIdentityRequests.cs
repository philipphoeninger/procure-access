using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ProcureAccess.Modules.Directory.Persistence.Migrations
{
    /// <summary>
    /// The product requests of Flow D (S8-13b; ARCHITECTURE §5.5, SPEC R-CTR-04): the table
    /// <c>ProductIdentityRequests</c> with the proposed name, vendor and website, the account that
    /// asked, the state and the creation time. A new table: no stored row changes.
    /// </summary>
    internal partial class AddProductIdentityRequests : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ProductIdentityRequests",
                schema: "directory",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    ProposedName = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    ProposedVendor = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    ProposedWebsiteUrl = table.Column<string>(type: "character varying(2048)", maxLength: 2048, nullable: true),
                    RequestedByUserId = table.Column<string>(type: "text", nullable: false),
                    State = table.Column<int>(type: "integer", nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProductIdentityRequests", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ProductIdentityRequests_RequestedByUserId",
                schema: "directory",
                table: "ProductIdentityRequests",
                column: "RequestedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_ProductIdentityRequests_State_CreatedAt",
                schema: "directory",
                table: "ProductIdentityRequests",
                columns: new[] { "State", "CreatedAt" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ProductIdentityRequests",
                schema: "directory");
        }
    }
}
