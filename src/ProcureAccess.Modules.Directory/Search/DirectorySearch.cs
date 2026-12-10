// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

using Microsoft.EntityFrameworkCore;
using ProcureAccess.Modules.Catalog.Contracts;
using ProcureAccess.Modules.Directory.Contracts;
using ProcureAccess.Modules.Directory.Domain;
using ProcureAccess.Modules.Directory.Identity;
using ProcureAccess.Modules.Directory.Persistence;

namespace ProcureAccess.Modules.Directory.Search;

/// <summary>
/// The query behind <c>GET /api/v1/directory/products</c> (Flow C, ARCHITECTURE §5.5, §7.2; SPEC
/// R-DIR-01 – R-DIR-06; DIR-01, DIR-02). A product is listed iff it is not merged into another one
/// (owner decision S7-25 4 (b)), its name or vendor contains the search text, and **one** of its
/// visible entries (<see cref="EntryVisibility"/>) meets every filter that is set (decision 6 (a)).
/// Its entries are its own and those of the duplicates merged into it
/// (<see cref="MergedProducts"/>, S8-22b); the name and vendor of a duplicate are not searched:
/// <list type="bullet">
/// <item>use case: the entry's current version names it — entries without a use case, experience
/// reports among them, never match (C32, C57);</item>
/// <item>app types: it names one of them — experience reports count (C32);</item>
/// <item>test procedures: it has a published evidence of one of the procedures, or of a selected
/// test kind („Andere Prüfung“, „Eigene Prüfung“), as alternatives (C46, C67) — experience reports
/// have no evidence and never match;</item>
/// <item>channel: the entry is of that channel.</item>
/// </list>
/// The counts of a result cover every visible entry of the product, not only the matching ones.
/// Nothing is ordered or filtered by fulfilment (D3): the query does not read an assessment.
/// </summary>
/// <remarks>
/// „Mit Konformitätsbericht“ (<c>hasReport</c>) is not offered until <c>ConformanceReport</c>
/// exists (P1, step 7; owner decision S7-25 2 (a)).
/// </remarks>
internal sealed class DirectorySearch(DirectoryDbContext db)
{
    public async Task<DirectorySearchResponse> SearchAsync(
        DirectorySearchRequest request,
        CatalogFilterCheckResult filter,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        ArgumentNullException.ThrowIfNull(filter);
        if (filter.Outcome != CatalogFilterCheckOutcome.Valid)
        {
            throw new ArgumentException("Search only with a valid filter.", nameof(filter));
        }

        // Each visible entry with the product it counts for: its own, or the target of a merged duplicate (S8-22b).
        var visible = MergedProducts.Fold(db, db.PublishedEntries.AsNoTracking().Where(EntryVisibility.IsVisible))
            .Join(
                db.PublishedEntryVersions.AsNoTracking(),
                folded => folded.Entry.CurrentVersionId,
                version => (Guid?)version.Id,
                (folded, version) => new VisibleEntry { Entry = folded.Entry, Version = version, ProductId = folded.ProductId });

        var matching = Matching(visible, request, filter);
        var products = db.SoftwareProducts.AsNoTracking()
            .Where(product => product.MergedIntoId == null)
            .Where(product => matching.Any(x => x.ProductId == product.Id));
        if (request.KeyPattern is { } pattern)
        {
            // Answered by the trigram index on the key (IX_SoftwareProducts_NormalizedKey_Trigram).
            products = products.Where(product =>
                EF.Functions.Like(product.NormalizedKey, pattern, DirectorySearchRequest.LikeEscape));
        }

        var total = await products.CountAsync(cancellationToken);

        var useCase = filter.UseCase;
        var rows = products.Select(product => new ProductRow
        {
            Id = product.Id,
            Name = product.Name,
            Vendor = product.VendorName,
            VendorEntries = visible.Count(x => x.ProductId == product.Id
                && x.Entry.OriginKind == OriginKind.VendorPublication),
            IndependentEntries = visible.Count(x => x.ProductId == product.Id
                && x.Entry.OriginKind == OriginKind.WorkspacePublication),
            Reports = visible.Count(x => x.ProductId == product.Id
                && x.Entry.OriginKind == OriginKind.DirectContribution),
            AllEntries = visible.Count(x => x.ProductId == product.Id),
            LastPublishedAt = visible.Where(x => x.ProductId == product.Id)
                .Max(x => (DateTimeOffset?)x.Version.PublishedAt),
            UseCaseEntries = useCase == null
                ? 0
                : visible.Count(x => x.ProductId == product.Id
                    && x.Version.UseCases.Any(u => u.UseCaseTemplateKey == useCase)),
        });

        // Ties end with the id, so the pages of one search never overlap or leave a product out.
        var ordered = request.Sort switch
        {
            DirectorySort.Recent => rows.OrderByDescending(r => r.LastPublishedAt).ThenBy(r => r.Name).ThenBy(r => r.Vendor),
            DirectorySort.Entries => rows.OrderByDescending(r => r.AllEntries).ThenBy(r => r.Name).ThenBy(r => r.Vendor),
            _ => rows.OrderBy(r => r.Name).ThenBy(r => r.Vendor),
        };
        var page = await ordered.ThenBy(r => r.Id)
            .Skip((int)Math.Min((long)(request.Page - 1) * request.PageSize, int.MaxValue))
            .Take(request.PageSize)
            .ToListAsync(cancellationToken);

        var ids = page.Select(r => r.Id).ToList();
        var appTypeRows = await visible
            .Where(x => ids.Contains(x.ProductId))
            .SelectMany(x => x.Version.AppTypes, (x, appType) => new { SoftwareProductId = x.ProductId, appType.AppTypeKey })
            .Distinct()
            .ToListAsync(cancellationToken);
        var appTypesOf = appTypeRows.ToLookup(r => r.SoftwareProductId, r => r.AppTypeKey);

        var items = page.Select(r => new DirectoryProductSummary(
                r.Id,
                r.Name,
                r.Vendor,
                InCatalogOrder(appTypesOf[r.Id], filter.AppTypes),
                r.VendorEntries,
                r.IndependentEntries,
                r.Reports,
                r.LastPublishedAt ?? throw new InvalidOperationException($"Product {r.Id} is listed without a visible entry."),
                useCase is null ? null : r.UseCaseEntries))
            .ToList();
        return new DirectorySearchResponse(total, request.Page, request.PageSize, items);
    }

    private static IQueryable<VisibleEntry> Matching(
        IQueryable<VisibleEntry> visible,
        DirectorySearchRequest request,
        CatalogFilterCheckResult filter)
    {
        var matching = visible;
        if (filter.UseCase is { } useCase)
        {
            matching = matching.Where(x => x.Version.UseCases.Any(u => u.UseCaseTemplateKey == useCase));
        }

        if (filter.AppTypeKeys.Count > 0)
        {
            var appTypes = filter.AppTypeKeys.ToList();
            matching = matching.Where(x => x.Version.AppTypes.Any(a => appTypes.Contains(a.AppTypeKey)));
        }

        if (filter.TestTypeKeys.Count > 0 || request.OtherTests || request.OwnTests)
        {
            var testTypes = filter.TestTypeKeys.ToList();
            var other = request.OtherTests;
            var own = request.OwnTests;
            matching = matching.Where(x => x.Version.TestEvidences.Any(t =>
                (t.TestKind == TestKind.Procedure && testTypes.Contains(t.TestTypeKey!))
                || (other && t.TestKind == TestKind.Other)
                || (own && t.TestKind == TestKind.Own)));
        }

        if (request.Channel is { } channel)
        {
            matching = matching.Where(x => x.Entry.Channel == channel);
        }

        return matching;
    }

    /// <summary>
    /// The app types named by their catalog name in catalog order. A key the catalog does not know
    /// (a publication checks its keys, so only after a catalog change) keeps its key as its name,
    /// after the known ones — the fact is still shown.
    /// </summary>
    private static List<DirectoryValueName> InCatalogOrder(IEnumerable<string> keys, IReadOnlyList<CatalogValueName> catalog)
    {
        var position = catalog.Select((value, index) => (value, index)).ToDictionary(p => p.value.Key, StringComparer.Ordinal);
        return [.. keys
            .OrderBy(k => position.TryGetValue(k, out var p) ? p.index : int.MaxValue)
            .ThenBy(k => k, StringComparer.Ordinal)
            .Select(k => new DirectoryValueName(k, position.TryGetValue(k, out var p) ? p.value.Name : k))];
    }

    /// <summary>An entry with its current version. A class with an initializer, not a record constructor, so EF Core can translate access to its members.</summary>
    private sealed class VisibleEntry
    {
        public required PublishedEntry Entry { get; init; }

        public required PublishedEntryVersion Version { get; init; }

        /// <summary>The product the entry counts for (<see cref="MergedProducts.Fold"/>).</summary>
        public required Guid ProductId { get; init; }
    }

    private sealed class ProductRow
    {
        public Guid Id { get; init; }

        public string Name { get; init; } = null!;

        public string? Vendor { get; init; }

        public int VendorEntries { get; init; }

        public int IndependentEntries { get; init; }

        public int Reports { get; init; }

        public int AllEntries { get; init; }

        public DateTimeOffset? LastPublishedAt { get; init; }

        public int UseCaseEntries { get; init; }
    }
}
