// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

using ProcureAccess.Modules.Catalog.Contracts;
using ProcureAccess.Modules.Catalog.Reading;

namespace ProcureAccess.Modules.Catalog.Criteria;

/// <summary>
/// <see cref="ICatalogReportCriteria"/> on the resolution of the criteria list
/// (<see cref="CriteriaResolver.ResolveCriteria"/>, S8-13): the stated app types with <b>every</b>
/// product part selected and no test procedure, so which criterion applies and which levels it
/// allows can never differ from what S11 shows for the same app types (CAT-15).
/// </summary>
internal sealed class CatalogReportCriteriaReader(CatalogReader reader) : ICatalogReportCriteria
{
    public async Task<CatalogReportCriteria?> GetAsync(IReadOnlyList<string> appTypeKeys, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(appTypeKeys);
        var release = await reader.GetActiveReleaseAsync(cancellationToken);
        if (release is null)
        {
            return null;
        }

        var values = await reader.GetFilterValuesAsync(cancellationToken);
        return new CatalogReportCriteria(release.Version, Resolve(values, release, appTypeKeys), release.Criteria.Count);
    }

    /// <summary>Pure: the criteria of <paramref name="release"/> for a report that states <paramref name="appTypeKeys"/>.</summary>
    internal static IReadOnlyList<CatalogReportCriterion> Resolve(
        CatalogFilterValues values, CatalogReleaseSnapshot release, IReadOnlyList<string> appTypeKeys)
    {
        ArgumentNullException.ThrowIfNull(values);
        ArgumentNullException.ThrowIfNull(appTypeKeys);
        var stated = appTypeKeys.Distinct(StringComparer.Ordinal).ToList();

        // No statement: the criteria of all app types, and no procedure decides the levels (D5).
        var selection = new CriteriaSelection(
            UseCase: null,
            AppTypes: stated.Count > 0 ? stated : [.. values.AppTypes.Select(a => a.Key)],
            ProductParts: [.. values.ProductParts.Select(p => p.Key)],
            TestTypes: []);
        var partNames = values.ProductParts.ToDictionary(p => p.Key, p => p.NameDe, StringComparer.Ordinal);
        return [.. CriteriaResolver.ResolveCriteria(values, release, selection)
            .Select(c => new CatalogReportCriterion(
                c.Criterion.RevisionId,
                c.Criterion.Rules.Key,
                c.Number,
                c.Criterion.TitleDe,
                c.Criterion.PlainLanguageDe,
                c.ProductPart is null ? null : new CatalogValueName(c.ProductPart, partNames[c.ProductPart]),
                stated.Count > 0 ? c.AllowedRatings : Rating.All))];
    }
}
