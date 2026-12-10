// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProcureAccess.Modules.Directory.Domain;

namespace ProcureAccess.Modules.Directory.Persistence.Configurations;

/// <summary>
/// Table <c>directory."AdministrationLog"</c> (SPEC R-ADM-02; owner decision O-S8-5 (a); S8-22a).
/// No foreign key: the account lives in another context (ADR-014), and the row keeps the ids of
/// the request and the products as they were. The index on the time serves an operator who reads
/// the newest rows.
/// </summary>
internal sealed class AdministrationLogEntryConfiguration : IEntityTypeConfiguration<AdministrationLogEntry>
{
    public const string Table = "AdministrationLog";

    public void Configure(EntityTypeBuilder<AdministrationLogEntry> builder)
    {
        builder.ToTable(Table);
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedNever();
        builder.Property(x => x.Action).HasConversion<string>().HasMaxLength(32);
        builder.Property(x => x.PerformedByUserId).IsRequired();
        builder.Property(x => x.Reason).HasMaxLength(AdministrationLogEntry.ReasonMaxLength);
        builder.HasIndex(x => x.PerformedAt);
    }
}
