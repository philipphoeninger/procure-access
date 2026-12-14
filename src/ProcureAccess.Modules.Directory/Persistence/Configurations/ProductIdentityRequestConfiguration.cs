// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProcureAccess.Modules.Directory.Domain;

namespace ProcureAccess.Modules.Directory.Persistence.Configurations;

/// <summary>
/// Table <c>directory."ProductIdentityRequests"</c> (ARCHITECTURE §5.5; S8-13b). <c>RequestedByUserId</c>
/// has no foreign key, because users live in another context (ADR-014). The index on the state
/// with the creation time serves the list of open requests (S81, S8-22), the one on the user the
/// account deletion, which deletes the user's requests (S8-24).
/// </summary>
internal sealed class ProductIdentityRequestConfiguration : IEntityTypeConfiguration<ProductIdentityRequest>
{
    public const string Table = "ProductIdentityRequests";

    public void Configure(EntityTypeBuilder<ProductIdentityRequest> builder)
    {
        builder.ToTable(Table);
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedNever();
        builder.Property(x => x.ProposedName).HasMaxLength(SoftwareProduct.NameMaxLength);
        builder.Property(x => x.ProposedVendor).HasMaxLength(SoftwareProduct.NameMaxLength);
        builder.Property(x => x.ProposedWebsiteUrl).HasMaxLength(Text.UrlMaxLength);
        builder.Property(x => x.RequestedByUserId).IsRequired();
        // Two administrators deciding the same request: the second save finds another state and fails (409, S8-22a).
        builder.Property(x => x.State).IsConcurrencyToken();
        builder.HasIndex(x => new { x.State, x.CreatedAt });
        builder.HasIndex(x => x.RequestedByUserId);
    }
}
