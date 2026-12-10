using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ProcureAccess.Modules.Directory.Persistence.Migrations
{
    /// <summary>
    /// The administration log of S81 (S8-22a; SPEC R-ADM-02, owner decision O-S8-5 (a)): the table
    /// <c>AdministrationLog</c> with the action, the account of the PlatformAdmin, the time, the
    /// request and products the action names and the reason of a rejection. A new table: no stored
    /// row changes. The concurrency token on the state of a product request changes the model
    /// only, not its column.
    /// </summary>
    internal partial class AddAdministrationLog : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AdministrationLog",
                schema: "directory",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Action = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    PerformedByUserId = table.Column<string>(type: "text", nullable: false),
                    PerformedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    ProductIdentityRequestId = table.Column<Guid>(type: "uuid", nullable: true),
                    SoftwareProductId = table.Column<Guid>(type: "uuid", nullable: true),
                    TargetSoftwareProductId = table.Column<Guid>(type: "uuid", nullable: true),
                    Reason = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AdministrationLog", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_AdministrationLog_PerformedAt",
                schema: "directory",
                table: "AdministrationLog",
                column: "PerformedAt");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AdministrationLog",
                schema: "directory");
        }
    }
}
