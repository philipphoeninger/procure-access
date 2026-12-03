// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

using Microsoft.EntityFrameworkCore;
using ProcureAccess.Modules.Catalog.Contracts;
using ProcureAccess.Modules.Catalog.Persistence;
using ProcureAccess.Modules.Catalog.Reading;

namespace ProcureAccess.Modules.Catalog.Criteria;

/// <inheritdoc cref="ICatalogReleaseMatching"/>
/// <remarks>
/// The successors are read from the database on every call, not from the release cache: a
/// criterion gets them when a later release is imported, by another process (as in
/// <see cref="CatalogReleaseCarryOver"/>). The rule itself is <see cref="MatchKeys"/>.
/// </remarks>
internal sealed class CatalogReleaseMatching(CatalogReader reader, CatalogDbContext db) : ICatalogReleaseMatching
{
    public async Task<CatalogReleaseMatch?> MatchAsync(
        string statementReleaseVersion,
        string listReleaseVersion,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(statementReleaseVersion);
        ArgumentNullException.ThrowIfNull(listReleaseVersion);

        var statement = await reader.GetReleaseByVersionAsync(statementReleaseVersion, cancellationToken);
        var list = await reader.GetReleaseByVersionAsync(listReleaseVersion, cancellationToken);
        if (statement is null || list is null)
        {
            return null;
        }

        var statementRevisions = statement.Criteria.ToDictionary(c => c.Rules.Key, c => c.RevisionId, StringComparer.Ordinal);
        var successors = statement.Id == list.Id
            ? []
            : await db.CriterionSuccessors.AsNoTracking()
                .Select(s => new CriterionReplacement(s.Criterion.Key, s.SuccessorKey))
                .ToListAsync(cancellationToken);
        var matched = MatchKeys(list.CriterionKeys, statementRevisions.Keys, successors);

        return new CatalogReleaseMatch([.. list.Criteria.Select(c =>
            matched[c.Rules.Key] is { } key
                ? new CatalogCriterionMatch(c.Rules.Key, c.RevisionId, key, statementRevisions[key])
                : new CatalogCriterionMatch(c.Rules.Key, c.RevisionId, null, null))]);
    }

    /// <summary>
    /// For each of <paramref name="listKeys"/> the key of <paramref name="statementKeys"/> it is
    /// compared with, or <c>null</c> (CAT-03): its own key, else the key a chain of 1:1
    /// replacements leads to, backwards (the statement is older) or forwards (it is newer).
    /// <paramref name="replacements"/> are all successor rows of the catalog.
    /// </summary>
    internal static Dictionary<string, string?> MatchKeys(
        IEnumerable<string> listKeys,
        IEnumerable<string> statementKeys,
        IReadOnlyCollection<CriterionReplacement> replacements)
    {
        var inStatement = statementKeys.ToHashSet(StringComparer.Ordinal);
        var successorCount = replacements.GroupBy(r => r.Key, StringComparer.Ordinal)
            .ToDictionary(g => g.Key, g => g.Count(), StringComparer.Ordinal);
        var predecessorCount = replacements.GroupBy(r => r.SuccessorKey, StringComparer.Ordinal)
            .ToDictionary(g => g.Key, g => g.Count(), StringComparer.Ordinal);

        // Only renames: one successor that has this one predecessor. A split (several successors)
        // and a merge (several predecessors) are no step of a chain.
        var renames = replacements
            .Where(r => successorCount[r.Key] == 1 && predecessorCount[r.SuccessorKey] == 1)
            .ToList();
        var newerOf = renames.ToDictionary(r => r.Key, r => r.SuccessorKey, StringComparer.Ordinal);
        var olderOf = renames.ToDictionary(r => r.SuccessorKey, r => r.Key, StringComparer.Ordinal);

        return listKeys.ToDictionary(
            key => key,
            key => inStatement.Contains(key) ? key : Follow(key, olderOf) ?? Follow(key, newerOf),
            StringComparer.Ordinal);

        string? Follow(string from, Dictionary<string, string> step)
        {
            var seen = new HashSet<string>(StringComparer.Ordinal) { from };
            var key = from;
            while (step.TryGetValue(key, out var next) && seen.Add(next))
            {
                if (inStatement.Contains(next))
                {
                    return next;
                }

                key = next;
            }

            return null;
        }
    }
}

/// <summary>One successor row: <paramref name="SuccessorKey"/> replaces <paramref name="Key"/> in a later release.</summary>
internal sealed record CriterionReplacement(string Key, string SuccessorKey);
