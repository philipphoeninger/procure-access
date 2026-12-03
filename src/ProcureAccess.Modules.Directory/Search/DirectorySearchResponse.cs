// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

namespace ProcureAccess.Modules.Directory.Search;

/// <summary>
/// One page of the directory search (offset paging, ARCHITECTURE §7.1; SPEC R-DIR-06).
/// <see cref="Total"/> counts every product that matches, not only this page.
/// </summary>
internal sealed record DirectorySearchResponse(
    int Total,
    int Page,
    int PageSize,
    IReadOnlyList<DirectoryProductSummary> Items);

/// <summary>
/// A search result, <c>pa-product-result</c> (Handoff §4.9, SPEC R-DIR-05): **facts only**. Never add
/// a tested ratio, a fulfilment number, a score, a badge, an organisation or a user (SIG-01, D3,
/// PRV-04): a test compares the serialised fields with this list.
/// </summary>
/// <param name="Id">The product identity, the address of its page (S41).</param>
/// <param name="Vendor">The vendor as stated; a product may have none.</param>
/// <param name="AppTypes">The app types of its visible entries, in catalog order (C32).</param>
/// <param name="VendorEntryCount">Visible entries of Kanal 1 (Flow E).</param>
/// <param name="IndependentEntryCount">Visible test-result entries of Kanal 2 (Flow B); experience reports apart.</param>
/// <param name="ReportCount">Visible experience reports (Flow D, Kanal 2).</param>
/// <param name="LastPublishedAt">When the newest current version of a visible entry was published.</param>
/// <param name="UseCaseEntryCount">Visible entries for the use case of the filter; <c>null</c> without one (`directory.result.useCaseLine`).</param>
internal sealed record DirectoryProductSummary(
    Guid Id,
    string Name,
    string? Vendor,
    IReadOnlyList<DirectoryValueName> AppTypes,
    int VendorEntryCount,
    int IndependentEntryCount,
    int ReportCount,
    DateTimeOffset LastPublishedAt,
    int? UseCaseEntryCount);

/// <summary>A catalog value by key and name, as the catalog's filter options name it (SPEC §8.1).</summary>
internal sealed record DirectoryValueName(string Id, string Name);
