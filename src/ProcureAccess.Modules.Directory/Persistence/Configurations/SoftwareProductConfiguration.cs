// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProcureAccess.Modules.Directory.Domain;

namespace ProcureAccess.Modules.Directory.Persistence.Configurations;

/// <summary>
/// Table <c>directory."SoftwareProducts"</c> (ARCHITECTURE §5.5; S7-21): the identity only — no
/// column for an app type, a use case, a count or a rating (PUB-11, SIG-01). The trigram index on
/// <c>NormalizedKey</c> comes with the identity resolver (S7-23).
/// </summary>
internal sealed class SoftwareProductConfiguration : IEntityTypeConfiguration<SoftwareProduct>
{
    public const string Table = "SoftwareProducts";

    public void Configure(EntityTypeBuilder<SoftwareProduct> builder)
    {
        builder.ToTable(Table);
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedNever();
        builder.Property(x => x.Name).HasMaxLength(SoftwareProduct.NameMaxLength);
        builder.Property(x => x.VendorName).HasMaxLength(SoftwareProduct.NameMaxLength);
        builder.Property(x => x.WebsiteUrl).HasMaxLength(Text.UrlMaxLength);
        builder.Property(x => x.NormalizedKey).HasMaxLength(SoftwareProduct.NormalizedKeyMaxLength);

        // A merged duplicate points at its target; a target cannot be deleted while one does.
        builder.HasOne<SoftwareProduct>()
               .WithMany()
               .HasForeignKey(x => x.MergedIntoId)
               .OnDelete(DeleteBehavior.Restrict);
    }
}
