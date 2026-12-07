using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace DAL.ProcureAccess.Migrations
{
    /// <summary>
    /// Retires the legacy products (S8-25, ARCHITECTURE §12 step 6, M6.6d): the tables
    /// <c>public."ProductCriteriaFilters"</c> and <c>public."Products"</c> go with their rows. They
    /// held only the seed of <c>AddSeedData</c>: the generic write endpoints went with S3-07, and
    /// since S7-26 the directory module owns the products (<c>directory."SoftwareProducts"</c>).
    /// Criteria, criteria filters and filter types stay for the legacy filter until S8-31.
    /// </summary>
    /// <remarks>
    /// <c>Down</c> creates both tables again with the seed rows of <c>AddSeedData</c>; rows stored
    /// later do not come back.
    /// </remarks>
    public partial class RetireLegacyProducts : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ProductCriteriaFilters",
                schema: "public");

            migrationBuilder.DropTable(
                name: "Products",
                schema: "public");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Products",
                schema: "public",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    Description = table.Column<string>(type: "text", maxLength: 200, nullable: true),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false),
                    Link = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    Name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Products", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ProductCriteriaFilters",
                schema: "public",
                columns: table => new
                {
                    ProductId = table.Column<int>(type: "integer", nullable: false),
                    CriteriaFilterId = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProductCriteriaFilters", x => new { x.ProductId, x.CriteriaFilterId });
                    table.ForeignKey(
                        name: "FK_ProductCriteriaFilters_CriteriaFilters_CriteriaFilterId",
                        column: x => x.CriteriaFilterId,
                        principalSchema: "public",
                        principalTable: "CriteriaFilters",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ProductCriteriaFilters_Products_ProductId",
                        column: x => x.ProductId,
                        principalSchema: "public",
                        principalTable: "Products",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                schema: "public",
                table: "Products",
                columns: new[] { "Id", "Description", "IsDeleted", "Link", "Name" },
                values: new object[,]
                {
                    { 1, "Keine Beschreibung vorhanden", false, "www.coreflow.org", "CoreFlow" },
                    { 2, "Keine Beschreibung vorhanden", false, "www.intrasphere.com", "IntraSphere" },
                    { 3, "Keine Beschreibung vorhanden", false, "www.proximasuite.com", "ProximaSuite" },
                    { 4, "Keine Beschreibung vorhanden", false, "www.workbridge.com", "WorkBridge" },
                    { 5, "Keine Beschreibung vorhanden", false, "www.syntralogic.it", "SyntraLogic" },
                    { 6, "Keine Beschreibung vorhanden", false, "www.nexaro.de", "Nexaro" },
                    { 7, "Keine Beschreibung vorhanden", false, "www.flowmatrix.com", "FlowMatrix" },
                    { 8, "Keine Beschreibung vorhanden", false, "www.opticore.com", "OptiCore" },
                    { 9, "Keine Beschreibung vorhanden", false, "www.bizstream.ru", "BizStream" },
                    { 10, "Keine Beschreibung vorhanden", false, "www.novadesk.at", "NovaDesk" },
                    { 11, "Keine Beschreibung vorhanden", false, "www.clarioone.fr", "ClarioOne" },
                    { 12, "Keine Beschreibung vorhanden", false, "www.flexisuite.com", "FlexiSuite" },
                    { 13, "Keine Beschreibung vorhanden", false, "www.evomanage.com", "EvoManage" },
                    { 14, "Keine Beschreibung vorhanden", false, "www.taskfusion.com", "TaskFusion" },
                    { 15, "Keine Beschreibung vorhanden", false, "www.primehub.org", "PrimeHub" },
                    { 16, "Keine Beschreibung vorhanden", false, "www.worklineos.de", "WorklineOS" },
                    { 17, "Keine Beschreibung vorhanden", false, "www.aquilaware.com", "AquilaWare" }
                });

            migrationBuilder.InsertData(
                schema: "public",
                table: "ProductCriteriaFilters",
                columns: new[] { "CriteriaFilterId", "ProductId" },
                values: new object[,]
                {
                    { 1, 1 },
                    { 2, 1 },
                    { 3, 1 },
                    { 8, 1 },
                    { 23, 1 },
                    { 24, 1 },
                    { 1, 2 },
                    { 14, 2 },
                    { 24, 2 },
                    { 1, 3 },
                    { 15, 3 },
                    { 23, 3 },
                    { 24, 3 },
                    { 25, 3 },
                    { 1, 4 },
                    { 11, 4 },
                    { 26, 4 },
                    { 1, 5 },
                    { 4, 5 },
                    { 5, 5 },
                    { 6, 5 },
                    { 12, 5 },
                    { 23, 5 },
                    { 1, 6 },
                    { 2, 6 },
                    { 3, 6 },
                    { 8, 6 },
                    { 1, 7 },
                    { 9, 7 },
                    { 25, 7 },
                    { 26, 7 },
                    { 1, 8 },
                    { 15, 8 },
                    { 1, 9 },
                    { 2, 9 },
                    { 3, 9 },
                    { 8, 9 },
                    { 1, 10 },
                    { 2, 10 },
                    { 3, 10 },
                    { 8, 10 },
                    { 24, 10 },
                    { 26, 10 },
                    { 1, 11 },
                    { 2, 11 },
                    { 3, 11 },
                    { 8, 11 },
                    { 26, 11 },
                    { 1, 12 },
                    { 4, 12 },
                    { 5, 12 },
                    { 6, 12 },
                    { 13, 12 },
                    { 25, 12 },
                    { 1, 13 },
                    { 7, 13 },
                    { 10, 13 },
                    { 17, 13 },
                    { 1, 14 },
                    { 2, 14 },
                    { 3, 14 },
                    { 8, 14 },
                    { 23, 14 },
                    { 1, 15 },
                    { 2, 15 },
                    { 3, 15 },
                    { 8, 15 },
                    { 24, 15 },
                    { 1, 16 },
                    { 14, 16 },
                    { 1, 17 },
                    { 9, 17 },
                    { 23, 17 },
                    { 26, 17 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_ProductCriteriaFilters_CriteriaFilterId",
                schema: "public",
                table: "ProductCriteriaFilters",
                column: "CriteriaFilterId");

            migrationBuilder.CreateIndex(
                name: "IX_ProductCriteriaFilters_ProductId_CriteriaFilterId",
                schema: "public",
                table: "ProductCriteriaFilters",
                columns: new[] { "ProductId", "CriteriaFilterId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Products_Link",
                schema: "public",
                table: "Products",
                column: "Link",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Products_Name",
                schema: "public",
                table: "Products",
                column: "Name",
                unique: true);
        }
    }
}
