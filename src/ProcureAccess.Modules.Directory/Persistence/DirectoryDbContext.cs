// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

using Microsoft.EntityFrameworkCore;
using ProcureAccess.Modules.Directory.Domain;
using ProcureAccess.Modules.Directory.Persistence.Configurations;

namespace ProcureAccess.Modules.Directory.Persistence;

/// <summary>
/// The Directory module's own database context (ARCHITECTURE ADR-014) in the <c>directory</c>
/// schema: the product identities, the published entries and their immutable versions with
/// context, assessments, test evidences, experience reports and consent records (§5.5; S7-21).
/// No other module and no legacy code uses it.
/// </summary>
/// <remarks>
/// <para>Its history table is <c>directory."__EFMigrationsHistory"</c>.</para>
/// <para><b>Public data, no organisation filter (TEN-01, PRV-03).</b> No entity of this context
/// carries <c>OrganizationId</c>, and none has a query filter: the directory is the same for every
/// reader, signed in or not. That is why the context takes no <c>IOrganizationContext</c>. What
/// must not be shown (a withdrawn entry, the consent records, the source candidate) is the read
/// projections' rule, not a tenant rule. <c>DirectoryPublicDataTests</c> lists every entity with
/// its reason and fails for an entity that gains an organisation.</para>
/// <para><b>Immutable versions (PUB-13).</b> <see cref="DirectoryImmutabilityInterceptor"/> refuses
/// changes to stored versions and their children, except inside <see cref="BeginContentPurge"/>.
/// It sees what goes through <c>SaveChanges</c> only: bulk statements (<c>ExecuteUpdate</c>,
/// <c>ExecuteDelete</c>) and raw SQL are not used in this module, which architecture tests check.</para>
/// </remarks>
internal sealed class DirectoryDbContext(DbContextOptions<DirectoryDbContext> options) : DbContext(options)
{
    public const string Schema = "directory";
    public const string HistoryTable = "__EFMigrationsHistory";

    public DbSet<SoftwareProduct> SoftwareProducts => Set<SoftwareProduct>();

    public DbSet<PublishedEntry> PublishedEntries => Set<PublishedEntry>();

    public DbSet<PublishedEntryVersion> PublishedEntryVersions => Set<PublishedEntryVersion>();

    public DbSet<PublishedEntryAppType> PublishedEntryAppTypes => Set<PublishedEntryAppType>();

    public DbSet<PublishedEntryUseCase> PublishedEntryUseCases => Set<PublishedEntryUseCase>();

    public DbSet<PublishedAssessment> PublishedAssessments => Set<PublishedAssessment>();

    public DbSet<PublishedTestEvidence> PublishedTestEvidences => Set<PublishedTestEvidence>();

    public DbSet<ExperienceReport> ExperienceReports => Set<ExperienceReport>();

    public DbSet<PublicationConsent> PublicationConsents => Set<PublicationConsent>();

    /// <summary>Proposals of products that are not listed (Flow D, S8-13b); not public, and no read of the directory returns them.</summary>
    public DbSet<ProductIdentityRequest> ProductIdentityRequests => Set<ProductIdentityRequest>();

    /// <summary>What the platform's administration did (S81, S8-22a): append-only, not public, read by no endpoint.</summary>
    public DbSet<AdministrationLogEntry> AdministrationLog => Set<AdministrationLogEntry>();

    /// <summary>Whether a content purge is open on this context instance (<see cref="BeginContentPurge"/>).</summary>
    internal bool IsContentPurge { get; private set; }

    /// <summary>
    /// Opens the one exception to the immutability of versions (ARCHITECTURE C56, PRV-10): until
    /// the returned scope is disposed, a save may set the personal content of an experience report
    /// (<see cref="ExperienceReport.Purge"/>) and the notes of that report's assessments
    /// (<see cref="PublishedAssessment.PurgeNote"/>) to <c>null</c> — nothing else, and no delete.
    /// The caller tracks the report together with the assessments it purges. Only the withdrawal
    /// of an experience report opens it.
    /// </summary>
    public IDisposable BeginContentPurge()
    {
        if (IsContentPurge)
        {
            throw new InvalidOperationException("A content purge is already open on this context.");
        }

        IsContentPurge = true;
        return new ContentPurgeScope(this);
    }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        // As in the other module contexts: set here, so every instance (application, design-time
        // tools, tests) uses the module's history table and the immutability guard.
        optionsBuilder.UseNpgsql(npgsql => npgsql.MigrationsHistoryTable(HistoryTable, Schema));
        optionsBuilder.AddInterceptors(DirectoryImmutabilityInterceptor.Instance);
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema(Schema);

        // The trigram functions and the index of the identity resolver (S7-23). The extension is
        // created in the database's default schema (public), where every context finds it; what
        // the database user needs for it: docs/TECHNICAL.md §4.3.
        modelBuilder.HasPostgresExtension(SoftwareProductConfiguration.TrigramExtension);
        modelBuilder.ApplyConfiguration(new SoftwareProductConfiguration());
        modelBuilder.ApplyConfiguration(new PublishedEntryConfiguration());
        modelBuilder.ApplyConfiguration(new PublishedEntryVersionConfiguration());
        modelBuilder.ApplyConfiguration(new PublishedEntryAppTypeConfiguration());
        modelBuilder.ApplyConfiguration(new PublishedEntryUseCaseConfiguration());
        modelBuilder.ApplyConfiguration(new PublishedAssessmentConfiguration());
        modelBuilder.ApplyConfiguration(new PublishedTestEvidenceConfiguration());
        modelBuilder.ApplyConfiguration(new ExperienceReportConfiguration());
        modelBuilder.ApplyConfiguration(new PublicationConsentConfiguration());
        modelBuilder.ApplyConfiguration(new ProductIdentityRequestConfiguration());
        modelBuilder.ApplyConfiguration(new AdministrationLogEntryConfiguration());
    }

    private sealed class ContentPurgeScope(DirectoryDbContext context) : IDisposable
    {
        public void Dispose() => context.IsContentPurge = false;
    }
}
