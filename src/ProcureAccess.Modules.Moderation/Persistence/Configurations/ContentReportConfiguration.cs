// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProcureAccess.Modules.Moderation.Domain;

namespace ProcureAccess.Modules.Moderation.Persistence.Configurations;

/// <summary>
/// Table <c>moderation."ContentReports"</c> (ARCHITECTURE §5.6; S9-12). No foreign key: the entry
/// and its version live in the Directory's context, the reporter in IdentityAccess (ADR-014).
/// </summary>
internal sealed class ContentReportConfiguration : IEntityTypeConfiguration<ContentReport>
{
    public const string Table = "ContentReports";

    /// <summary>At most one open report per reporter and entry (SPEC R-MOD-03; 409 <c>report-exists</c>).</summary>
    public const string OneOpenReportPerReporterIndex = "IX_ContentReports_OneOpenPerReporterAndEntry";

    public const string ClosedCheck = "CK_ContentReports_ClosedWithOutcome";

    public const string ItemCheck = "CK_ContentReports_VersionOrStatement";

    public void Configure(EntityTypeBuilder<ContentReport> builder)
    {
        builder.ToTable(Table, table =>
        {
            // A closed report has its outcome and its moment, an open one neither.
            table.HasCheckConstraint(
                ClosedCheck,
                $"""("State" = '{nameof(ReportState.Closed)}') = ("Outcome" IS NOT NULL) AND ("Outcome" IS NULL) = ("ClosedAt" IS NULL)""");
            // The report of an entry names the version shown (MOD-06), the report of a statement the statement.
            table.HasCheckConstraint(ItemCheck, """("PublishedEntryVersionId" IS NULL) <> ("CounterStatementId" IS NULL)""");
        });
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedNever();
        builder.Property(x => x.ReporterUserId).HasMaxLength(450);
        builder.Property(x => x.Reason).HasConversion<string>().HasMaxLength(32);
        builder.Property(x => x.Description).HasMaxLength(ContentReport.DescriptionMaxLength);
        builder.Property(x => x.State).HasConversion<string>().HasMaxLength(16);
        builder.Property(x => x.Outcome).HasConversion<string>().HasMaxLength(32);

        // The open reports of an entry, the oldest first: the queue and the case (S82, S83).
        builder.HasIndex(x => new { x.PublishedEntryId, x.State, x.CreatedAt });
        // The database's own word on „one open report per user and entry“; the service checks first
        // under the entry's row lock, so this refuses only what got past it.
        builder.HasIndex(x => new { x.ReporterUserId, x.PublishedEntryId })
            .IsUnique()
            .HasDatabaseName(OneOpenReportPerReporterIndex)
            .HasFilter($"""
                "State" = '{nameof(ReportState.Open)}' AND "CounterStatementId" IS NULL AND "ReporterUserId" IS NOT NULL
                """.Trim());
    }
}
