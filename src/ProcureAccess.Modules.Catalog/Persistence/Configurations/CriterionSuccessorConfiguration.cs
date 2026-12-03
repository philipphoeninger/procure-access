// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProcureAccess.Modules.Catalog.Domain;

namespace ProcureAccess.Modules.Catalog.Persistence.Configurations;

internal sealed class CriterionSuccessorConfiguration : IEntityTypeConfiguration<CriterionSuccessor>
{
    public void Configure(EntityTypeBuilder<CriterionSuccessor> builder)
    {
        builder.ToTable("CriterionSuccessors", CatalogDbContext.Schema);
        builder.HasKey(x => new { x.CriterionId, x.SuccessorKey });
        builder.Property(x => x.SuccessorKey).HasMaxLength(Criterion.KeyMaxLength);

        // Catalog rows are never deleted (CAT-05), so nothing cascades.
        builder.HasOne(x => x.Criterion)
            .WithMany(x => x.Successors)
            .HasForeignKey(x => x.CriterionId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
