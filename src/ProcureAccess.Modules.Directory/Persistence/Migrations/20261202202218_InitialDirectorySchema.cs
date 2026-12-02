using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ProcureAccess.Modules.Directory.Persistence.Migrations
{
    /// <summary>
    /// The directory (S7-21, ARCHITECTURE §5.5): product identities, published entries and their
    /// versions with context, assessments, test evidences, experience reports and consent records.
    /// No foreign key leaves the schema (ADR-014) and none cascades (PUB-13); no table has an
    /// organisation column (PRV-03) or a column for a score (SIG-01). One foreign key is written
    /// by hand: <c>PublishedEntries.CurrentVersionId</c>, deferred to the commit (see <c>Up</c>).
    /// </summary>
    internal partial class InitialDirectorySchema : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "directory");

            migrationBuilder.CreateTable(
                name: "SoftwareProducts",
                schema: "directory",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    VendorName = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    WebsiteUrl = table.Column<string>(type: "character varying(2048)", maxLength: 2048, nullable: true),
                    NormalizedKey = table.Column<string>(type: "character varying(401)", maxLength: 401, nullable: false),
                    MergedIntoId = table.Column<Guid>(type: "uuid", nullable: true),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SoftwareProducts", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SoftwareProducts_SoftwareProducts_MergedIntoId",
                        column: x => x.MergedIntoId,
                        principalSchema: "directory",
                        principalTable: "SoftwareProducts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ExperienceReports",
                schema: "directory",
                columns: table => new
                {
                    PublishedEntryVersionId = table.Column<Guid>(type: "uuid", nullable: false),
                    NarrativeDe = table.Column<string>(type: "character varying(5000)", maxLength: 5000, nullable: true),
                    AssistiveTechnologyContext = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    ProductVersionUsed = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    ConsentedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    ConsentTextVersion = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ExperienceReports", x => x.PublishedEntryVersionId);
                });

            migrationBuilder.CreateTable(
                name: "PublicationConsents",
                schema: "directory",
                columns: table => new
                {
                    PublishedEntryVersionId = table.Column<Guid>(type: "uuid", nullable: false),
                    ConsentGivenBy = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    OnBehalfOf = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    ConsentedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    EvidenceNote = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PublicationConsents", x => x.PublishedEntryVersionId);
                });

            migrationBuilder.CreateTable(
                name: "PublishedAssessments",
                schema: "directory",
                columns: table => new
                {
                    PublishedEntryVersionId = table.Column<Guid>(type: "uuid", nullable: false),
                    CriterionRevisionId = table.Column<int>(type: "integer", nullable: false),
                    Fulfillment = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    EvidenceNote = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PublishedAssessments", x => new { x.PublishedEntryVersionId, x.CriterionRevisionId });
                });

            migrationBuilder.CreateTable(
                name: "PublishedEntries",
                schema: "directory",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    SoftwareProductId = table.Column<Guid>(type: "uuid", nullable: false),
                    Channel = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    OriginKind = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    ContributorProfileId = table.Column<Guid>(type: "uuid", nullable: false),
                    State = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    CurrentVersionId = table.Column<Guid>(type: "uuid", nullable: true),
                    SourceCandidateProductId = table.Column<Guid>(type: "uuid", nullable: true),
                    FirstPublishedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PublishedEntries", x => x.Id);
                    table.CheckConstraint("CK_PublishedEntries_Channel_OriginKind", "(\"Channel\" = 'VendorOrAuditor') = (\"OriginKind\" = 'VendorPublication')");
                    table.ForeignKey(
                        name: "FK_PublishedEntries_SoftwareProducts_SoftwareProductId",
                        column: x => x.SoftwareProductId,
                        principalSchema: "directory",
                        principalTable: "SoftwareProducts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PublishedEntryVersions",
                schema: "directory",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    PublishedEntryId = table.Column<Guid>(type: "uuid", nullable: false),
                    VersionNumber = table.Column<int>(type: "integer", nullable: false),
                    PublishedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    CatalogReleaseVersion = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    WasTested = table.Column<bool>(type: "boolean", nullable: true),
                    ContextSource = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: true),
                    ClientRequestId = table.Column<Guid>(type: "uuid", nullable: false),
                    RequestHash = table.Column<byte[]>(type: "bytea", maxLength: 32, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PublishedEntryVersions", x => x.Id);
                    table.CheckConstraint("CK_PublishedEntryVersions_VersionNumber", "\"VersionNumber\" >= 1");
                    table.ForeignKey(
                        name: "FK_PublishedEntryVersions_PublishedEntries_PublishedEntryId",
                        column: x => x.PublishedEntryId,
                        principalSchema: "directory",
                        principalTable: "PublishedEntries",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PublishedEntryAppTypes",
                schema: "directory",
                columns: table => new
                {
                    PublishedEntryVersionId = table.Column<Guid>(type: "uuid", nullable: false),
                    AppTypeKey = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PublishedEntryAppTypes", x => new { x.PublishedEntryVersionId, x.AppTypeKey });
                    table.ForeignKey(
                        name: "FK_PublishedEntryAppTypes_PublishedEntryVersions_PublishedEntr~",
                        column: x => x.PublishedEntryVersionId,
                        principalSchema: "directory",
                        principalTable: "PublishedEntryVersions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PublishedEntryUseCases",
                schema: "directory",
                columns: table => new
                {
                    PublishedEntryVersionId = table.Column<Guid>(type: "uuid", nullable: false),
                    UseCaseTemplateKey = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PublishedEntryUseCases", x => new { x.PublishedEntryVersionId, x.UseCaseTemplateKey });
                    table.ForeignKey(
                        name: "FK_PublishedEntryUseCases_PublishedEntryVersions_PublishedEntr~",
                        column: x => x.PublishedEntryVersionId,
                        principalSchema: "directory",
                        principalTable: "PublishedEntryVersions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PublishedTestEvidences",
                schema: "directory",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    PublishedEntryVersionId = table.Column<Guid>(type: "uuid", nullable: false),
                    TestKind = table.Column<string>(type: "character varying(16)", maxLength: 16, nullable: false),
                    TestTypeKey = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: true),
                    OtherTestTypeName = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: true),
                    TestedByName = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    TestDate = table.Column<DateOnly>(type: "date", nullable: true),
                    TestedVersion = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    EvidenceUrl = table.Column<string>(type: "character varying(2048)", maxLength: 2048, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PublishedTestEvidences", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PublishedTestEvidences_PublishedEntryVersions_PublishedEntr~",
                        column: x => x.PublishedEntryVersionId,
                        principalSchema: "directory",
                        principalTable: "PublishedEntryVersions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_PublishedEntries_ContributorProfileId",
                schema: "directory",
                table: "PublishedEntries",
                column: "ContributorProfileId");

            migrationBuilder.CreateIndex(
                name: "IX_PublishedEntries_CurrentVersionId",
                schema: "directory",
                table: "PublishedEntries",
                column: "CurrentVersionId");

            migrationBuilder.CreateIndex(
                name: "IX_PublishedEntries_SoftwareProductId",
                schema: "directory",
                table: "PublishedEntries",
                column: "SoftwareProductId");

            migrationBuilder.CreateIndex(
                name: "IX_PublishedEntries_SourceCandidateProductId",
                schema: "directory",
                table: "PublishedEntries",
                column: "SourceCandidateProductId",
                filter: "\"SourceCandidateProductId\" IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_PublishedEntryVersions_ClientRequestId",
                schema: "directory",
                table: "PublishedEntryVersions",
                column: "ClientRequestId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_PublishedEntryVersions_PublishedEntryId_VersionNumber",
                schema: "directory",
                table: "PublishedEntryVersions",
                columns: new[] { "PublishedEntryId", "VersionNumber" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_PublishedTestEvidences_PublishedEntryVersionId",
                schema: "directory",
                table: "PublishedTestEvidences",
                column: "PublishedEntryVersionId");

            migrationBuilder.CreateIndex(
                name: "IX_PublishedTestEvidences_PublishedEntryVersionId_TestTypeKey",
                schema: "directory",
                table: "PublishedTestEvidences",
                columns: new[] { "PublishedEntryVersionId", "TestTypeKey" },
                unique: true,
                filter: "\"TestTypeKey\" IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_SoftwareProducts_MergedIntoId",
                schema: "directory",
                table: "SoftwareProducts",
                column: "MergedIntoId");

            migrationBuilder.AddForeignKey(
                name: "FK_ExperienceReports_PublishedEntryVersions_PublishedEntryVers~",
                schema: "directory",
                table: "ExperienceReports",
                column: "PublishedEntryVersionId",
                principalSchema: "directory",
                principalTable: "PublishedEntryVersions",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_PublicationConsents_PublishedEntryVersions_PublishedEntryVe~",
                schema: "directory",
                table: "PublicationConsents",
                column: "PublishedEntryVersionId",
                principalSchema: "directory",
                principalTable: "PublishedEntryVersions",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_PublishedAssessments_PublishedEntryVersions_PublishedEntryV~",
                schema: "directory",
                table: "PublishedAssessments",
                column: "PublishedEntryVersionId",
                principalSchema: "directory",
                principalTable: "PublishedEntryVersions",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            // Written by hand (S7-21): the version an entry shows. The model has no relationship for
            // it, because entry and version name each other and EF cannot insert such a pair in one
            // save (PublishedEntryConfiguration). Checked at commit, so the entry is inserted with
            // its current version already named; a delete of the version is refused at once.
            migrationBuilder.Sql(
                """
                ALTER TABLE directory."PublishedEntries"
                    ADD CONSTRAINT "FK_PublishedEntries_PublishedEntryVersions_CurrentVersionId"
                    FOREIGN KEY ("CurrentVersionId") REFERENCES directory."PublishedEntryVersions" ("Id")
                    ON DELETE RESTRICT DEFERRABLE INITIALLY DEFERRED;
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PublishedEntries_PublishedEntryVersions_CurrentVersionId",
                schema: "directory",
                table: "PublishedEntries");

            migrationBuilder.DropTable(
                name: "ExperienceReports",
                schema: "directory");

            migrationBuilder.DropTable(
                name: "PublicationConsents",
                schema: "directory");

            migrationBuilder.DropTable(
                name: "PublishedAssessments",
                schema: "directory");

            migrationBuilder.DropTable(
                name: "PublishedEntryAppTypes",
                schema: "directory");

            migrationBuilder.DropTable(
                name: "PublishedEntryUseCases",
                schema: "directory");

            migrationBuilder.DropTable(
                name: "PublishedTestEvidences",
                schema: "directory");

            migrationBuilder.DropTable(
                name: "PublishedEntryVersions",
                schema: "directory");

            migrationBuilder.DropTable(
                name: "PublishedEntries",
                schema: "directory");

            migrationBuilder.DropTable(
                name: "SoftwareProducts",
                schema: "directory");
        }
    }
}
