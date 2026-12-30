// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

using Microsoft.EntityFrameworkCore;
using ProcureAccess.Modules.Moderation.Domain;
using ProcureAccess.Modules.Moderation.Persistence.Configurations;

namespace ProcureAccess.Modules.Moderation.Persistence;

/// <summary>
/// The Moderation module's own database context (ARCHITECTURE ADR-014) in the <c>moderation</c>
/// schema: the content reports (§5.6; S9-12) and the moderation log (S9-13a); the
/// counter-statements follow (S9-16). No other module and no legacy code uses it.
/// </summary>
/// <remarks>
/// <para>Its history table is <c>moderation."__EFMigrationsHistory"</c>.</para>
/// <para><b>No organisation filter (TEN-01).</b> A report belongs to no organisation: it is about
/// a public entry and is read by the platform's moderators only (policy <c>ModerationReview</c>).
/// The context therefore takes no <c>IOrganizationContext</c>.</para>
/// <para><b>The Directory is reached through <c>IEntryModeration</c> only (ARC-04).</b> This
/// context maps no table of another schema; a transaction of it can carry a state transition of
/// an entry through that interface (ADR-014 rule 7).</para>
/// <para><b>The log is append-only (MOD-03).</b> A save that would change or delete a
/// <see cref="ModerationAction"/> is refused here, before any statement is sent; the database
/// refuses the same with a trigger, whatever sends the statement.</para>
/// </remarks>
internal sealed class ModerationDbContext(DbContextOptions<ModerationDbContext> options) : DbContext(options)
{
    public const string Schema = "moderation";
    public const string HistoryTable = "__EFMigrationsHistory";

    /// <summary>Private: only the moderation endpoints read reports, and no answer names a reporter.</summary>
    public DbSet<ContentReport> ContentReports => Set<ContentReport>();

    /// <summary>The moderation log: rows are added, never changed or removed (MOD-03).</summary>
    public DbSet<ModerationAction> ModerationActions => Set<ModerationAction>();

    public override int SaveChanges(bool acceptAllChangesOnSuccess)
    {
        RefuseLogChanges();
        return base.SaveChanges(acceptAllChangesOnSuccess);
    }

    public override Task<int> SaveChangesAsync(bool acceptAllChangesOnSuccess, CancellationToken cancellationToken = default)
    {
        RefuseLogChanges();
        return base.SaveChangesAsync(acceptAllChangesOnSuccess, cancellationToken);
    }

    private void RefuseLogChanges()
    {
        if (ChangeTracker.Entries<ModerationAction>().Any(e => e.State is EntityState.Modified or EntityState.Deleted))
        {
            throw new InvalidOperationException("The moderation log is append-only: a row is never changed or deleted (MOD-03).");
        }
    }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        // As in the other module contexts: set here, so every instance (application, design-time
        // tools, tests) uses the module's history table.
        optionsBuilder.UseNpgsql(npgsql => npgsql.MigrationsHistoryTable(HistoryTable, Schema));
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema(Schema);
        modelBuilder.ApplyConfiguration(new ContentReportConfiguration());
        modelBuilder.ApplyConfiguration(new ModerationActionConfiguration());
    }
}
