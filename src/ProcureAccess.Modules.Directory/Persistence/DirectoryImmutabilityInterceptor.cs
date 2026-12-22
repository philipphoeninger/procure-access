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
/// <para><b>The entry's identity (S7-22).</b> A stored <see cref="PublishedEntry"/> keeps what the
/// factory gave it — product, channel, origin, contributor profile and the first publication
/// (<see cref="EntryIdentityFields"/>) — and is never deleted: withdrawal changes its state. Its
/// state, its current version and its source candidate change by design; a change of the state
/// is refused unless it is a transition of MOD-01 (<see cref="PublishedEntry.Allows"/>; S9-12).
/// <see cref="SoftwareProduct"/> is not guarded here; its foreign key restricts, so the database
/// refuses to delete a product that has entries.</para>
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

    /// <summary>What says whose statement about which product an entry is; fixed once stored (PUB-10 stays true after the factory).</summary>
    internal static readonly IReadOnlySet<string> EntryIdentityFields = new HashSet<string>
    {
        nameof(PublishedEntry.SoftwareProductId),
        nameof(PublishedEntry.Channel),
        nameof(PublishedEntry.OriginKind),
        nameof(PublishedEntry.ContributorProfileId),
        nameof(PublishedEntry.FirstPublishedAt),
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
        ThrowOnChangedEntryIdentity(context);
        ThrowOnChangedAdministrationLog(context);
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

    private static void ThrowOnChangedEntryIdentity(DbContext context)
    {
        foreach (var entry in context.ChangeTracker.Entries<PublishedEntry>())
        {
            if (entry.State == EntityState.Deleted)
            {
                throw new PublishedVersionChangeException("A published entry is never deleted; a withdrawal changes its state.");
            }

            if (entry.State != EntityState.Modified)
            {
                continue;
            }

            var changed = entry.Properties
                .Where(p => p.IsModified && EntryIdentityFields.Contains(p.Metadata.Name))
                .Select(p => p.Metadata.Name)
                .ToList();
            if (changed.Count > 0)
            {
                throw new PublishedVersionChangeException(
                    $"A stored entry keeps its product, channel, origin, profile and first publication ({string.Join(", ", changed)}).");
            }

            // MOD-01 at the save (S8-11 P3): whatever path changed the state, the stored state and
            // the new one are a transition the entity allows — so nothing leaves Withdrawn.
            var state = entry.Property(e => e.State);
            if (state.IsModified && !PublishedEntry.Allows(state.OriginalValue, state.CurrentValue))
            {
                throw new PublishedVersionChangeException(
                    $"An entry cannot go from {state.OriginalValue} to {state.CurrentValue} (MOD-01).");
            }
        }
    }

    /// <summary>The administration log is append-only (SPEC R-ADM-02, owner decision O-S8-5): a row is added and then stays as it is.</summary>
    private static void ThrowOnChangedAdministrationLog(DbContext context)
    {
        if (context.ChangeTracker.Entries<AdministrationLogEntry>().Any(e => e.State is EntityState.Modified or EntityState.Deleted))
        {
            throw new AdministrationLogChangeException();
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

/// <summary>Thrown when a save would change, delete or extend a stored version (PUB-13), or change the identity of a stored entry.</summary>
internal sealed class PublishedVersionChangeException(string message) : InvalidOperationException(message);

/// <summary>Thrown when a save would change or delete a row of the administration log.</summary>
internal sealed class AdministrationLogChangeException()
    : InvalidOperationException("The administration log is append-only: its rows are never changed or deleted.");
