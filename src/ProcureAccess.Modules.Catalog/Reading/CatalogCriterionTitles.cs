// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

using ProcureAccess.Modules.Catalog.Contracts;

namespace ProcureAccess.Modules.Catalog.Reading;

/// <summary>
/// <see cref="ICatalogCriterionTitles"/> from the cached snapshot of the release
/// (<see cref="CatalogReader"/>; releases are immutable, so no query after the first call).
/// </summary>
internal sealed class CatalogCriterionTitles(CatalogReader reader) : ICatalogCriterionTitles
{
    public async Task<IReadOnlyList<CatalogCriterionTitle>?> GetAsync(string releaseVersion, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(releaseVersion);
        var release = await reader.GetReleaseByVersionAsync(releaseVersion, cancellationToken);
        if (release is null)
        {
            return null;
        }

        // The number of a requirement criterion is its key, as the criteria endpoint names it (SPEC §8.2).
        return [.. release.Criteria.Select(c =>
        {
            var isProcedure = c.Rules.Kind == CriterionKind.TestProcedure;
            return new CatalogCriterionTitle(
                c.RevisionId,
                c.Rules.Key,
                c.Rules.Kind,
                isProcedure ? null : c.Rules.Key,
                c.TitleDe,
                c.PlainLanguageDe,
                isProcedure ? c.TestType : null);
        })];
    }
}
