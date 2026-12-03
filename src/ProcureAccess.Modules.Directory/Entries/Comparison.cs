// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

using ProcureAccess.Modules.Catalog.Contracts;
using ProcureAccess.Modules.Configurator.Contracts.Configurations;
using ProcureAccess.Modules.Directory.Contracts;
using ProcureAccess.Modules.Directory.Domain;
using ProcureAccess.Modules.Directory.Projection;

namespace ProcureAccess.Modules.Directory.Entries;

/// <summary>
/// The criteria list a signed-in user compares published statements with (Flow C, ARCHITECTURE
/// §4.4, §7.3; SPEC R-ENT-04; S7-27b): its name, its catalog release and its **included** criteria
/// in list order — the requirement criteria, which are projected and counted, and the procedure
/// criteria („Geprüft nach …“), whose answer is derived and never counted (CAT-17).
/// </summary>
internal sealed record ComparisonList(
    Guid Id,
    string Name,
    string Release,
    IReadOnlyList<CatalogCriterionTitle> Requirements,
    IReadOnlyList<CatalogCriterionTitle> Procedures);

/// <summary>One criterion of the compared list with what a version says about it.</summary>
/// <param name="Note">The published rationale of the matched assessment; none without one.</param>
internal sealed record ComparedCriterion(CatalogCriterionTitle Criterion, ProjectedFulfillment Value, string? Note);

/// <summary>
/// Loads the list of a comparison and matches catalog releases for it. Scoped: the matches of one
/// request are read once per release of a statement.
/// </summary>
/// <remarks>
/// <b>Whose list.</b> <see cref="IConfigurationReader"/> reads through the organisation filter of
/// the request (TEN-01), so a list of an organisation the caller is no member of — like one that
/// does not exist — is <c>null</c>, and the endpoint answers 404 for both (TEN-03). Nothing here
/// takes an organisation from the request.
/// </remarks>
internal sealed class ComparisonLoader(
    IConfigurationReader configurations,
    ICatalogCriterionTitles criterionTitles,
    ICatalogReleaseMatching matching)
{
    private readonly Dictionary<string, CatalogReleaseMatch> _matches = new(StringComparer.Ordinal);

    /// <summary>The list <paramref name="configurationId"/>, or <c>null</c> when it does not exist for the request.</summary>
    public async Task<ComparisonList?> FindAsync(Guid configurationId, CancellationToken cancellationToken)
    {
        var saved = await configurations.FindAsync(configurationId, cancellationToken);
        if (saved is null)
        {
            return null;
        }

        var release = await criterionTitles.GetAsync(saved.ReleaseVersion, cancellationToken)
            ?? throw new InvalidOperationException(
                $"The criteria list {saved.Id} is pinned to the catalog release {saved.ReleaseVersion}, which is not stored.");
        var included = saved.Criteria.Where(c => c.IsIncluded).Select(c => c.CriterionRevisionId).ToHashSet();
        var criteria = release.Where(c => included.Contains(c.RevisionId)).ToList();
        if (criteria.Count != included.Count)
        {
            throw new InvalidOperationException(
                $"The criteria list {saved.Id} names a criterion that is not part of its catalog release {saved.ReleaseVersion}.");
        }

        return new ComparisonList(
            saved.Id,
            saved.Name,
            saved.ReleaseVersion,
            [.. criteria.Where(c => c.Kind == CriterionKind.Requirement)],
            [.. criteria.Where(c => c.Kind == CriterionKind.TestProcedure)]);
    }

    /// <summary>The catalog's match of a statement's release with the list's release (CAT-03).</summary>
    public async Task<CatalogReleaseMatch> MatchAsync(string statementRelease, ComparisonList list, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(list);
        if (!_matches.TryGetValue(statementRelease, out var match))
        {
            match = await matching.MatchAsync(statementRelease, list.Release, cancellationToken)
                ?? throw new InvalidOperationException(
                    $"The catalog release {statementRelease} of a published version or {list.Release} of the list is not stored.");
            _matches[statementRelease] = match;
        }

        return match;
    }
}

/// <summary>The rules of a comparison, without a database (unit tested).</summary>
internal static class Comparison
{
    /// <summary>
    /// Every requirement criterion of the list with the version's statement about it, in list order
    /// (<see cref="CrossReleaseProjection"/>): the stored level of the matched criterion,
    /// <see cref="ProjectedFulfillment.Unknown"/> for a matched criterion without a row, and
    /// <see cref="ProjectedFulfillment.NotCoveredByThisRelease"/> where the version's release has no
    /// match — never folded into another value (CAT-04).
    /// </summary>
    public static IReadOnlyList<ComparedCriterion> Rows(ComparisonList list, CatalogReleaseMatch match, PublishedEntryVersion version)
    {
        ArgumentNullException.ThrowIfNull(list);
        ArgumentNullException.ThrowIfNull(match);
        ArgumentNullException.ThrowIfNull(version);
        var assessments = version.Assessments.ToDictionary(a => a.CriterionRevisionId);
        var projected = CrossReleaseProjection.Project(
            list.Requirements.Select(c => c.RevisionId),
            match,
            assessments.ToDictionary(a => a.Key, a => a.Value.Fulfillment));
        var matched = match.Criteria.ToDictionary(c => c.RevisionId, c => c.MatchedRevisionId);
        return [.. list.Requirements.Select(criterion => new ComparedCriterion(
            criterion,
            projected[criterion.RevisionId],
            matched[criterion.RevisionId] is { } revision && assessments.TryGetValue(revision, out var assessment)
                ? assessment.EvidenceNote
                : null))];
    }

    /// <summary>
    /// The derived answer of each procedure criterion of the list (C67, CAT-17): <c>yes</c> when the
    /// version has a published evidence of that procedure, <c>no</c> when it says „nicht geprüft“,
    /// else <c>notStated</c> — tested, but not by this procedure, says nothing about it.
    /// </summary>
    public static IReadOnlyList<EntryProcedureAnswerResponse> ProcedureAnswers(ComparisonList list, PublishedEntryVersion version)
    {
        ArgumentNullException.ThrowIfNull(list);
        ArgumentNullException.ThrowIfNull(version);
        var evidenced = version.TestEvidences
            .Where(e => e.TestKind == TestKind.Procedure && e.TestTypeKey is not null)
            .Select(e => e.TestTypeKey!)
            .ToHashSet(StringComparer.Ordinal);
        return [.. list.Procedures.Select(criterion =>
        {
            var testType = criterion.TestTypeKey
                ?? throw new InvalidOperationException($"The procedure criterion {criterion.Key} names no test procedure.");
            var answer = evidenced.Contains(testType)
                ? EntryWireNames.AnswerYes
                : version.WasTested == false ? EntryWireNames.AnswerNo : EntryWireNames.AnswerNotStated;
            return new EntryProcedureAnswerResponse(criterion.RevisionId, testType, criterion.Title, answer);
        })];
    }
}
