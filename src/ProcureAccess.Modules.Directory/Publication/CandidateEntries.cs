// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

using Microsoft.EntityFrameworkCore;
using ProcureAccess.Modules.Directory.Contracts;
using ProcureAccess.Modules.Directory.Domain;
using ProcureAccess.Modules.Directory.Persistence;

namespace ProcureAccess.Modules.Directory.Publication;

/// <inheritdoc cref="ICandidateEntries"/>
/// <remarks>
/// „The entry of a candidate“ is the same here as in <see cref="PublicationService"/>: the one
/// that names it and is not withdrawn, the oldest should there ever be two.
/// </remarks>
internal sealed class CandidateEntries(DirectoryDbContext db) : ICandidateEntries
{
    public async Task<IReadOnlyDictionary<Guid, CandidateEntry>> FindAsync(
        IReadOnlyCollection<Guid> candidateProductIds, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(candidateProductIds);
        if (candidateProductIds.Count == 0)
        {
            return new Dictionary<Guid, CandidateEntry>();
        }

        var ids = candidateProductIds.Distinct().Cast<Guid?>().ToList();
        var found = await (from entry in db.PublishedEntries.AsNoTracking()
                           where ids.Contains(entry.SourceCandidateProductId) && entry.State != EntryState.Withdrawn
                           join version in db.PublishedEntryVersions.AsNoTracking() on entry.CurrentVersionId equals version.Id
                           join product in db.SoftwareProducts.AsNoTracking() on entry.SoftwareProductId equals product.Id
                           orderby entry.FirstPublishedAt
                           select new
                           {
                               CandidateId = entry.SourceCandidateProductId!.Value,
                               Entry = new CandidateEntry(
                                   entry.Id,
                                   // Where the directory shows the entry: the target of a merged duplicate (S8-22b).
                                   product.MergedIntoId ?? product.Id,
                                   entry.ContributorProfileId,
                                   entry.FirstPublishedAt,
                                   version.VersionNumber,
                                   version.PublishedAt),
                           }).ToListAsync(cancellationToken);
        return found.GroupBy(f => f.CandidateId).ToDictionary(group => group.Key, group => group.First().Entry);
    }

    public async Task ForgetAsync(IReadOnlyCollection<Guid> candidateProductIds, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(candidateProductIds);
        if (candidateProductIds.Count == 0)
        {
            return;
        }

        // Entities and a save, never a bulk statement: the immutability interceptor sees it (PUB-13).
        var ids = candidateProductIds.Distinct().Cast<Guid?>().ToList();
        var entries = await db.PublishedEntries.Where(e => ids.Contains(e.SourceCandidateProductId)).ToListAsync(cancellationToken);
        foreach (var entry in entries)
        {
            entry.ForgetSourceCandidate();
        }

        await db.SaveChangesAsync(cancellationToken);
    }
}
