// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

using Microsoft.AspNetCore.Builder;
using System.Globalization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.Options;
using ProcureAccess.Modules.Directory.Search;
using ProcureAccess.Modules.Platform.Contracts.Errors;
using HttpJsonOptions = Microsoft.AspNetCore.Http.Json.JsonOptions;

namespace ProcureAccess.Modules.Directory.Entries;

/// <summary>
/// <c>GET /api/v1/directory/products/{id}</c>, <c>…/products/{id}/entries</c> and
/// <c>…/entries/{id}</c>: the product page S41 and the entry detail S42 (ARCHITECTURE §7.2, §7.3;
/// SPEC R-ENT-01 – R-ENT-09). Read only. A product that is unknown or without a visible entry,
/// and an entry that is unknown, hidden or an experience report, answer 404. The id of a product
/// merged into another answers that product, with its id (S8-22b).
/// </summary>
/// <remarks>
/// <para><b>Two variants of the entries and of the entry detail.</b> Without
/// <see cref="ConfigurationParameter"/> the request is public: anonymous, projected against each
/// entry's own scope, cached as a public directory answer (<see cref="DirectoryJsonAnswer"/>,
/// TEN-04). With the parameter it is the comparison with a criteria list (R-ENT-04; TEN-03):
/// authenticated — anonymous 401 —, the list read through the organisation filter of the caller, so
/// another organisation's list is 404 like one that does not exist, never 403; the answer leaves
/// with the platform's <c>no-store</c>.</para>
/// <para><b>Never let a request with the parameter reach the public answer</b> (owner decision
/// S7-27 6 (a)): the id of a private list must not sit in a URL a cache may store.
/// <see cref="ReadComparisonAsync"/> decides the variant from the presence of the parameter, not
/// from its value.</para>
/// </remarks>
internal static class ProductPageEndpoints
{
    public const string ProductPath = "/products/{id:guid}";

    public const string EntriesPath = "/products/{id:guid}/entries";

    public const string EntryPath = "/entries/{id:guid}";

    /// <summary>The query parameter that names the criteria list to compare with.</summary>
    public const string ConfigurationParameter = "configurationId";

    /// <summary>The query parameter that names an earlier version of an entry (<c>/eintraege/:id?fassung=n</c>).</summary>
    public const string VersionParameter = "version";

    private const string ComparisonDescription =
        "With configurationId the request is the comparison with a criteria list of the caller's organisation: " +
        "authenticated (401 when anonymous), 404 for a list that does not exist for the caller, never cached. " +
        "fulfillment then counts the list's included requirement criteria (notCovered = criteria the entry's catalog " +
        "release did not have), procedureAnswers derive „Geprüft nach …“ from the evidences, and comparison names the list.";

    public static void Map(IEndpointRouteBuilder routes)
    {
        routes.MapGet(ProductPath, GetProductAsync)
            .WithName("GetDirectoryProduct")
            .WithSummary("The header of a product page: the identity and the number of visible statements of each kind")
            .WithDescription(
                "Public. Facts only: no value says anything about the accessibility of the product. " +
                "The id of a product merged into another answers that product, with its id and with the statements of " +
                "both. 404 for a product that is unknown or has no visible entry.")
            .Produces<DirectoryProductResponse>(StatusCodes.Status200OK, "application/json")
            .Produces(StatusCodes.Status304NotModified)
            .ProducesProblem(StatusCodes.Status404NotFound);

        routes.MapGet(EntriesPath, GetEntriesAsync)
            .WithName("GetDirectoryProductEntries")
            .WithSummary("The visible statements about a product: test-result entries of both channels and, apart, the experience reports")
            .WithDescription(
                "Public. Every entry names its channel (vendorOrAuditor first) and always carries wasTested; documentation " +
                "(stored evidence) and fulfillment (the eight counts against the entry's own criterion scope, null without " +
                "assessments) are separate branches. Experience reports have no test status, no documentation and no counts. " +
                "No score, rating, percentage or total exists. " + ComparisonDescription)
            .Produces<ProductEntriesResponse>(StatusCodes.Status200OK, "application/json")
            .Produces(StatusCodes.Status304NotModified)
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            .ProducesProblem(StatusCodes.Status404NotFound)
            .ProducesValidationProblem();

        routes.MapGet(EntryPath, GetEntryAsync)
            .WithName("GetDirectoryEntry")
            .WithSummary("One test-result entry in full: the entry, its assessment per criterion and its versions")
            .WithDescription(
                "Public. The entry as on the product page, the table of assessments in catalog order (null without " +
                "assessments) and every version by number and date; version shows an earlier one. 404 for an entry that is " +
                "unknown, hidden or an experience report, and for a version it does not have. " + ComparisonDescription +
                " The table then lists the list's criteria, with notCovered where the entry's release did not have one.")
            .Produces<EntryDetailResponse>(StatusCodes.Status200OK, "application/json")
            .Produces(StatusCodes.Status304NotModified)
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            .ProducesProblem(StatusCodes.Status404NotFound)
            .ProducesValidationProblem();
    }

    private static async Task<IResult> GetProductAsync(
        Guid id,
        ProductPage page,
        DirectoryEntrySettings settings,
        IOptions<HttpJsonOptions> jsonOptions,
        HttpContext context,
        CancellationToken cancellationToken)
    {
        var product = await page.FindProductAsync(id, cancellationToken);
        return product is null
            ? NotFound()
            : DirectoryJsonAnswer.Create(product, jsonOptions.Value.SerializerOptions, context, settings.CacheAge);
    }

    private static async Task<IResult> GetEntriesAsync(
        Guid id,
        ProductPage page,
        ComparisonLoader comparisons,
        DirectoryEntrySettings settings,
        IOptions<HttpJsonOptions> jsonOptions,
        HttpContext context,
        CancellationToken cancellationToken)
    {
        var comparison = await ReadComparisonAsync(context, comparisons, cancellationToken);
        if (comparison.Refused is { } refused)
        {
            return refused;
        }

        var entries = await page.FindEntriesAsync(id, comparison.List, cancellationToken);
        return Answer(entries, comparison, settings, jsonOptions, context);
    }

    private static async Task<IResult> GetEntryAsync(
        Guid id,
        ProductPage page,
        ComparisonLoader comparisons,
        DirectoryEntrySettings settings,
        IOptions<HttpJsonOptions> jsonOptions,
        HttpContext context,
        CancellationToken cancellationToken)
    {
        var comparison = await ReadComparisonAsync(context, comparisons, cancellationToken);
        if (comparison.Refused is { } refused)
        {
            return refused;
        }

        int? version = null;
        if (context.Request.Query.TryGetValue(VersionParameter, out var values))
        {
            if (values.Count != 1
                || !int.TryParse(values[0], NumberStyles.None, CultureInfo.InvariantCulture, out var number)
                || number < 1)
            {
                return Invalid(VersionParameter, "The version is a whole number from 1.");
            }

            version = number;
        }

        var entry = await page.FindEntryAsync(id, version, comparison.List, cancellationToken);
        return Answer(entry, comparison, settings, jsonOptions, context);
    }

    /// <summary>
    /// Which variant the request is. Without <see cref="ConfigurationParameter"/>: public. With it —
    /// also empty or repeated —: the comparison, which either has its list or is refused; it is
    /// never the public variant.
    /// </summary>
    private static async Task<ComparisonRequest> ReadComparisonAsync(
        HttpContext context, ComparisonLoader comparisons, CancellationToken cancellationToken)
    {
        if (!context.Request.Query.TryGetValue(ConfigurationParameter, out var values))
        {
            return new ComparisonRequest(IsComparison: false, List: null, Refused: null);
        }

        if (context.User.Identity?.IsAuthenticated != true)
        {
            return Refuse(TypedResults.Problem(statusCode: StatusCodes.Status401Unauthorized));
        }

        if (values.Count != 1 || !Guid.TryParse(values[0], out var configurationId))
        {
            return Refuse(Invalid(ConfigurationParameter, "The id of one criteria list."));
        }

        // Through the organisation filter: a list of another organisation is not found (404, not 403).
        var list = await comparisons.FindAsync(configurationId, cancellationToken);
        return list is null ? Refuse(NotFound()) : new ComparisonRequest(IsComparison: true, list, Refused: null);

        static ComparisonRequest Refuse(IResult result) => new(IsComparison: true, List: null, result);
    }

    /// <summary>
    /// 404, the public answer cached for the 🔧 age of the entry reads (O-S8-4), or — for a
    /// comparison — a plain 200 that keeps the platform's <c>no-store</c> and gets no <c>ETag</c>.
    /// </summary>
    private static IResult Answer<T>(
        T? response, ComparisonRequest comparison, DirectoryEntrySettings settings, IOptions<HttpJsonOptions> jsonOptions, HttpContext context)
        where T : class
    {
        if (response is null)
        {
            return NotFound();
        }

        return comparison.IsComparison
            ? TypedResults.Ok(response)
            : DirectoryJsonAnswer.Create(response, jsonOptions.Value.SerializerOptions, context, settings.CacheAge);
    }

    private static IResult Invalid(string parameter, string message) =>
        TypedResults.ValidationProblem(new Dictionary<string, string[]>(StringComparer.Ordinal) { [parameter] = [message] });

    private static IResult NotFound() =>
        TypedResults.Problem(statusCode: StatusCodes.Status404NotFound, type: ProblemTypes.NotFound);

    /// <param name="IsComparison">The request carries the parameter; then it has <paramref name="List"/> or is <paramref name="Refused"/>.</param>
    private sealed record ComparisonRequest(bool IsComparison, ComparisonList? List, IResult? Refused);
}
