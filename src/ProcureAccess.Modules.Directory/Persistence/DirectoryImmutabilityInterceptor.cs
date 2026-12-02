// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Diagnostics;
using ProcureAccess.Modules.Directory.Domain;

namespace ProcureAccess.Modules.Directory.Persistence;

/// <summary>
/// Keeps stored versions as they were published (PUB-13; ARCHITECTURE §5.5, C66): for
/// <see cref="PublishedEntryVersion"/> and its children (<see cref="ImmutableTypes"/>) it refuses
/// changes, deletes and additions once the version is stored.
/// </summary>
/// <remarks>
/// It refuses:
/// <list type="bullet">
/// <item>every <b>delete</b>, also inside a content purge — published content is never hard-deleted;</item>
/// <item>every <b>change</b>, also one EF allows around the entities
/// (<c>Entry(…).Property(…).CurrentValue</c>), except the content purge below;</item>
/// <item>a <b>child added to a stored version</b>: a child is stored only in the save that stores
/// its version.</item>
/// </list>
/// <para><b>Content purge (C56, PRV-10).</b> While <see cref="DirectoryDbContext.BeginContentPurge"/>
/// is open, a change is allowed that sets only <see cref="ExperienceReport.NarrativeDe"/>,
/// <see cref="ExperienceReport.AssistiveTechnologyContext"/> and
/// <see cref="ExperienceReport.ProductVersionUsed"/> to <c>null</c>, or only
/// <see cref="PublishedAssessment.EvidenceNote"/> of an assessment whose version has an experience
/// report tracked by the same context. A test-result version has no report, so its notes can
/// never be purged.</para>
/// <para><see cref="PublishedEntry"/> and <see cref="SoftwareProduct"/> are not guarded here: the
/// entry's state and current version change by design. Their foreign keys restrict, so the
/// database refuses to delete an entry or a product that has versions or entries.</para>
/// </remarks>
internal sealed class DirectoryImmutabilityInterceptor : SaveChangesInterceptor
{
    public static readonly DirectoryImmutabilityInterceptor Instance = new();

    /// <summary>The version and every child type of it (ARCHITECTURE §5.5; an architecture test compares it with the model).</summary>
    internal static readonly IReadOnlySet<Type> ImmutableTypes = new HashSet<Type>
    {
        typeof(PublishedEntryVersion),
        typeof(PublishedEntryAppType),
        typeof(PublishedEntryUseCase),
        typeof(PublishedAssessment),
        typeof(PublishedTestEvidence),
        typeof(ExperienceReport),
        typeof(PublicationConsent),
    };

    private static readonly IReadOnlySet<string> PurgeableReportFields = new HashSet<string>
    {
        nameof(ExperienceReport.NarrativeDe),
        nameof(ExperienceReport.AssistiveTechnologyContext),
        nameof(ExperienceReport.ProductVersionUsed),
    };

    private DirectoryImmutabilityInterceptor()
    {
    }

    public override InterceptionResult<int> SavingChanges(DbContextEventData eventData, InterceptionResult<int> result)
    {
        ThrowOnForbiddenChanges(eventData.Context);
        return base.SavingChanges(eventData, result);
    }

    public override ValueTask<InterceptionResult<int>> SavingChangesAsync(
        DbContextEventData eventData,
        InterceptionResult<int> result,
        CancellationToken cancellationToken = default)
    {
        ThrowOnForbiddenChanges(eventData.Context);
        return base.SavingChangesAsync(eventData, result, cancellationToken);
    }

    private static void ThrowOnForbiddenChanges(DbContext? context)
    {
        if (context is null)
        {
            return;
        }

        context.ChangeTracker.DetectChanges();
        var entries = context.ChangeTracker.Entries().Where(e => ImmutableTypes.Contains(e.Metadata.ClrType)).ToList();
        var newVersions = entries
            .Where(e => e is { Entity: PublishedEntryVersion, State: EntityState.Added })
            .Select(e => ((PublishedEntryVersion)e.Entity).Id)
            .ToHashSet();
        var isPurge = context is DirectoryDbContext { IsContentPurge: true };
        var trackedReports = entries
            .Where(e => e.Entity is ExperienceReport && (e.State is EntityState.Unchanged or EntityState.Modified))
            .Select(e => ((ExperienceReport)e.Entity).PublishedEntryVersionId)
            .ToHashSet();

        foreach (var entry in entries)
        {
            var type = entry.Metadata.ClrType.Name;
            switch (entry.State)
            {
                case EntityState.Deleted:
                    throw new PublishedVersionChangeException($"Published versions and their content are never deleted ({type}).");
                case EntityState.Added when entry.Entity is not PublishedEntryVersion && !newVersions.Contains(VersionIdOf(entry)):
                    throw new PublishedVersionChangeException($"Nothing is added to a stored version ({type}); republish as a new version.");
                case EntityState.Modified when !(isPurge && IsPurge(entry, trackedReports)):
                    var properties = string.Join(", ", entry.Properties.Where(p => p.IsModified).Select(p => p.Metadata.Name));
                    throw new PublishedVersionChangeException(
                        $"Stored versions cannot be changed ({type}: {properties}); republish as a new version.");
            }
        }
    }

    /// <summary>The version a child row belongs to; every child names it in <c>PublishedEntryVersionId</c>.</summary>
    private static Guid VersionIdOf(EntityEntry child) =>
        (Guid)child.Property(nameof(PublishedAssessment.PublishedEntryVersionId)).CurrentValue!;

    private static bool IsPurge(EntityEntry entry, HashSet<Guid> trackedReports)
    {
        var modified = entry.Properties.Where(p => p.IsModified).ToList();
        return entry.Entity switch
        {
            ExperienceReport => modified.All(p => PurgeableReportFields.Contains(p.Metadata.Name) && p.CurrentValue is null),
            PublishedAssessment assessment =>
                trackedReports.Contains(assessment.PublishedEntryVersionId)
                && modified.All(p => p.Metadata.Name == nameof(PublishedAssessment.EvidenceNote) && p.CurrentValue is null),
            _ => false,
        };
    }
}

/// <summary>Thrown when a save would change, delete or extend a stored version (PUB-13).</summary>
internal sealed class PublishedVersionChangeException(string message) : InvalidOperationException(message);
