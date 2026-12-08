// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using ProcureAccess.Modules.Directory.Entries;
using ProcureAccess.Modules.Directory.Publication;
using ProcureAccess.Modules.Directory.Search;
using ProcureAccess.Modules.Platform.Contracts.Errors;

namespace ProcureAccess.Modules.Directory.Contribution;

/// <summary>
/// <c>GET /api/v1/directory/contribution-criteria?appTypeIds[]=</c> (SPEC R-CTR-03, §8.25;
/// ARCHITECTURE §4.5, §7.2; CAT-15; S8-13b): the criteria an experience report may assess for the
/// app types it states, with the levels each allows — the list S51 offers in K6. It is answered
/// by <see cref="ContributionService.OfferAsync"/>, the resolution the report endpoint checks
/// against, so a form built from this answer is never refused for a criterion or a level.
/// </summary>
/// <remarks>
/// Catalog data only: nothing about a product, an entry or a person. Signed in, like S51 (owner
/// decision S8-13b 1 (a)); the platform's <c>no-store</c>, because which release is active is
/// never cached; no rate limit of its own — the answer comes from the cached release.
/// </remarks>
internal static class ContributionCriteriaEndpoint
{
    public const string Path = "/contribution-criteria";

    public const string AppTypesParameter = "appTypeIds[]";

    public static void Map(IEndpointRouteBuilder routes)
    {
        routes.MapGet(Path, HandleAsync)
            .RequireAuthorization()
            .WithName("GetExperienceReportCriteria")
            .WithSummary("The requirement criteria an experience report may assess for the stated app types, with their allowed levels")
            .WithDescription(
                "Signed in. Under the active catalog release: with appTypeIds[] the requirement criteria that apply to one of " +
                "these app types, across all product parts, each with the levels its procedures allow for them; without " +
                "appTypeIds[] every requirement criterion with all six levels. In catalog order. 400 validation at " +
                "appTypeIds[i] for an unknown key; 400 selection-excluded; 401; 404 while no catalog release is active.")
            .Produces<ContributionCriteriaResponse>(StatusCodes.Status200OK, "application/json")
            .ProducesValidationProblem()
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            .ProducesProblem(StatusCodes.Status404NotFound);
    }

    private static async Task<IResult> HandleAsync(
        [FromQuery(Name = AppTypesParameter)] string?[]? appTypeIds,
        ContributionService contributions,
        CancellationToken cancellationToken)
    {
        var offer = await contributions.OfferAsync(appTypeIds ?? [], cancellationToken);
        if (offer.Criteria is not { } offered)
        {
            var errors = new Dictionary<string, string[]>(offer.Errors, StringComparer.Ordinal);
            return offer.Outcome switch
            {
                ContributionOutcome.Invalid => TypedResults.ValidationProblem(errors, type: ProblemTypes.Validation),
                ContributionOutcome.Excluded => TypedResults.ValidationProblem(
                    errors, detail: "An app type is excluded by another one.", type: ProblemTypes.SelectionExcluded),
                ContributionOutcome.NoActiveRelease => TypedResults.Problem(
                    detail: "No catalog release is active.", statusCode: StatusCodes.Status404NotFound, type: ProblemTypes.NotFound),
                _ => throw new InvalidOperationException($"Unknown outcome {offer.Outcome} of the criteria of a report."),
            };
        }

        return TypedResults.Ok(new ContributionCriteriaResponse(
            offered.ReleaseVersion,
            [.. offered.Criteria.Select(c => new ContributionCriterionResponse(
                c.RevisionId,
                c.Number,
                c.Title,
                c.PlainLanguageTitle,
                c.ProductPart is null ? null : new DirectoryValueName(c.ProductPart.Key, c.ProductPart.Name),
                [.. ScopeRatings.Of(c.AllowedRatings).Select(EntryWireNames.Of)]))]));
    }
}

/// <summary>The criteria a report may assess under <paramref name="Release"/>, the active catalog release, in catalog order.</summary>
internal sealed record ContributionCriteriaResponse(string Release, IReadOnlyList<ContributionCriterionResponse> Criteria);

/// <summary>One requirement criterion a report may assess. Catalog data only.</summary>
/// <param name="CriterionRevisionId">What an assessment of the report names.</param>
/// <param name="ProductPart">The product part the list groups it under; <c>null</c> for a criterion of no particular part.</param>
/// <param name="AllowedValues">
/// The levels an assessment may have as its <c>value</c>, in the order of the scale; never
/// <c>unknown</c>. Not named after the catalog's „ratings“: no answer of the directory has a
/// member that reads as a rating of a product (SIG-02).
/// </param>
internal sealed record ContributionCriterionResponse(
    int CriterionRevisionId,
    string? Number,
    string Title,
    string? PlainLanguageTitle,
    DirectoryValueName? ProductPart,
    IReadOnlyList<string> AllowedValues);
