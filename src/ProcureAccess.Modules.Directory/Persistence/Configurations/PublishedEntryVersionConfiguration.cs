// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProcureAccess.Modules.Directory.Domain;

namespace ProcureAccess.Modules.Directory.Persistence.Configurations;

/// <summary>
/// Table <c>directory."PublishedEntryVersions"</c> (ARCHITECTURE §5.5, C42, C64; S7-21): the
/// version number is unique per entry, <c>ClientRequestId</c> unique on its own (PUB-06).
/// <c>WasTested</c> is nullable, because an experience report has none; that it is definite for a
/// test-result entry is a factory rule (C66). No foreign key of the version or of a child
/// cascades (PUB-13): the database refuses to delete a row that still has children.
/// </summary>
internal sealed class PublishedEntryVersionConfiguration : IEntityTypeConfiguration<PublishedEntryVersion>
{
    public const string Table = "PublishedEntryVersions";

    public void Configure(EntityTypeBuilder<PublishedEntryVersion> builder)
    {
        builder.ToTable(Table, table => table.HasCheckConstraint(
            "CK_PublishedEntryVersions_VersionNumber", "\"VersionNumber\" >= 1"));
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedNever();
        builder.Property(x => x.CatalogReleaseVersion).HasMaxLength(PublishedEntryVersion.CatalogReleaseVersionMaxLength);
        builder.Property(x => x.ContextSource).HasConversion<string>().HasMaxLength(32);
        builder.Property(x => x.RequestHash).HasMaxLength(PublishedEntryVersion.RequestHashLength);

        builder.HasOne<PublishedEntry>()
               .WithMany()
               .HasForeignKey(x => x.PublishedEntryId)
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => new { x.PublishedEntryId, x.VersionNumber }).IsUnique();
        builder.HasIndex(x => x.ClientRequestId).IsUnique();

        builder.HasMany(x => x.AppTypes).WithOne().HasForeignKey(x => x.PublishedEntryVersionId).OnDelete(DeleteBehavior.Restrict);
        builder.HasMany(x => x.UseCases).WithOne().HasForeignKey(x => x.PublishedEntryVersionId).OnDelete(DeleteBehavior.Restrict);
        builder.HasMany(x => x.Assessments).WithOne().HasForeignKey(x => x.PublishedEntryVersionId).OnDelete(DeleteBehavior.Restrict);
        builder.HasMany(x => x.TestEvidences).WithOne().HasForeignKey(x => x.PublishedEntryVersionId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(x => x.ExperienceReport)
               .WithOne()
               .HasForeignKey<ExperienceReport>(x => x.PublishedEntryVersionId)
               .OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(x => x.Consent)
               .WithOne()
               .HasForeignKey<PublicationConsent>(x => x.PublishedEntryVersionId)
               .OnDelete(DeleteBehavior.Restrict);

        foreach (var navigation in new[]
                 {
                     nameof(PublishedEntryVersion.AppTypes), nameof(PublishedEntryVersion.UseCases),
                     nameof(PublishedEntryVersion.Assessments), nameof(PublishedEntryVersion.TestEvidences),
                 })
        {
            builder.Navigation(navigation).UsePropertyAccessMode(PropertyAccessMode.Field);
        }
    }
}
