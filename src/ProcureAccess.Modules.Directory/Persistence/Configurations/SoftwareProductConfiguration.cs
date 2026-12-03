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
/// <c>Name</c> serves the identity resolver (S7-23, PUB-07).
/// </summary>
internal sealed class SoftwareProductConfiguration : IEntityTypeConfiguration<SoftwareProduct>
{
    public const string Table = "SoftwareProducts";

    /// <summary>The trigram index the identity resolver's <c>%</c> comparison uses.</summary>
    public const string NameTrigramIndex = "IX_SoftwareProducts_Name_Trigram";

    /// <summary>The trigram index the directory search's <c>LIKE</c> on the key uses (S7-25).</summary>
    public const string NormalizedKeyTrigramIndex = "IX_SoftwareProducts_NormalizedKey_Trigram";

    /// <summary>The PostgreSQL extension of the trigram functions and the index operator class (contrib, trusted).</summary>
    public const string TrigramExtension = "pg_trgm";

    public void Configure(EntityTypeBuilder<SoftwareProduct> builder)
    {
        builder.ToTable(Table);
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedNever();
        builder.Property(x => x.Name).HasMaxLength(SoftwareProduct.NameMaxLength);
        builder.Property(x => x.VendorName).HasMaxLength(SoftwareProduct.NameMaxLength);
        builder.Property(x => x.WebsiteUrl).HasMaxLength(Text.UrlMaxLength);
        builder.Property(x => x.NormalizedKey).HasMaxLength(SoftwareProduct.NormalizedKeyMaxLength);

        // GIN with pg_trgm's operator class: the index answers `"Name" % @name`. pg_trgm compares
        // without case and ignores punctuation itself, so the stored name is indexed as it is.
        builder.HasIndex(x => x.Name)
               .HasDatabaseName(NameTrigramIndex)
               .HasMethod("gin")
               .HasOperators("gin_trgm_ops");

        // The directory search finds a text in name or vendor as `"NormalizedKey" LIKE '%…%'` (owner
        // decision S7-25 5 (a)); pg_trgm's GIN index answers LIKE for texts of three or more characters.
        builder.HasIndex(x => x.NormalizedKey)
               .HasDatabaseName(NormalizedKeyTrigramIndex)
               .HasMethod("gin")
               .HasOperators("gin_trgm_ops");

        // A merged duplicate points at its target; a target cannot be deleted while one does.
        builder.HasOne<SoftwareProduct>()
               .WithMany()
               .HasForeignKey(x => x.MergedIntoId)
               .OnDelete(DeleteBehavior.Restrict);
    }
}
