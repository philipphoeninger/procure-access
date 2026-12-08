// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProcureAccess.Modules.Directory.Contracts;
using ProcureAccess.Modules.Directory.Domain;

namespace ProcureAccess.Modules.Directory.Persistence.Configurations;

/// <summary>
/// Table <c>directory."PublishedEntries"</c> (ARCHITECTURE §5.5, C42; S7-21). No
/// <c>OrganizationId</c> (PRV-03). Channel, origin and state are stored by name; a CHECK constraint
/// keeps Kanal 1 and the origin <c>VendorPublication</c> together (PUB-10), another the state
/// <c>Withdrawn</c> and its date (S8-11).
/// </summary>
/// <remarks>
/// <c>ContributorProfileId</c> (IdentityAccess) and <c>SourceCandidateProductId</c> (Workspace) are
/// ids without a foreign key (ADR-014 rule 5); both are indexed, because a republication looks the
/// entry up by its candidate and its profile (C55). No foreign key cascades: nothing published is
/// deleted with something else.
/// </remarks>
internal sealed class PublishedEntryConfiguration : IEntityTypeConfiguration<PublishedEntry>
{
    public const string Table = "PublishedEntries";

    /// <summary>The CHECK constraint of PUB-10.</summary>
    public const string ChannelOriginCheck = "CK_PublishedEntries_Channel_OriginKind";

    /// <summary>The CHECK constraint that a withdrawn entry, and only a withdrawn one, has its date (S8-11).</summary>
    public const string WithdrawnAtCheck = "CK_PublishedEntries_State_WithdrawnAt";

    /// <summary>
    /// The foreign key from <c>CurrentVersionId</c> to the versions, written by hand in the
    /// migration <c>InitialDirectorySchema</c> because the model cannot hold it (see <see cref="Configure"/>).
    /// A later migration that renames either table or column has to carry it along by hand.
    /// </summary>
    public const string CurrentVersionForeignKey = "FK_PublishedEntries_PublishedEntryVersions_CurrentVersionId";

    public void Configure(EntityTypeBuilder<PublishedEntry> builder)
    {
        builder.ToTable(Table, table =>
        {
            table.HasCheckConstraint(
                ChannelOriginCheck,
                $"""("Channel" = '{nameof(Channel.VendorOrAuditor)}') = ("OriginKind" = '{nameof(OriginKind.VendorPublication)}')""");
            table.HasCheckConstraint(
                WithdrawnAtCheck,
                $"""("State" = '{nameof(EntryState.Withdrawn)}') = ("WithdrawnAt" IS NOT NULL)""");
        });
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedNever();
        builder.Property(x => x.Channel).HasConversion<string>().HasMaxLength(32);
        builder.Property(x => x.OriginKind).HasConversion<string>().HasMaxLength(32);
        builder.Property(x => x.State).HasConversion<string>().HasMaxLength(32);

        builder.HasOne<SoftwareProduct>()
               .WithMany()
               .HasForeignKey(x => x.SoftwareProductId)
               .OnDelete(DeleteBehavior.Restrict);

        // CurrentVersionId has no relationship in the model on purpose: entry and version name each
        // other, and EF cannot insert both in one save when both keys are in its model (it reports
        // a circular dependency). The foreign key exists in the database all the same — the
        // migration adds CurrentVersionForeignKey by SQL, checked at commit (DEFERRABLE INITIALLY
        // DEFERRED), so the entry is stored with its current version already named.
        // DirectoryMigrationTests checks that it exists and refuses an unknown version.
        builder.HasIndex(x => x.CurrentVersionId);

        builder.HasIndex(x => x.ContributorProfileId);
        builder.HasIndex(x => x.SourceCandidateProductId).HasFilter("\"SourceCandidateProductId\" IS NOT NULL");
    }
}
