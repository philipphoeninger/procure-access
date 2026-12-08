// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

using System.Security.Claims;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using ProcureAccess.Modules.IdentityAccess.Contracts.Accounts;
using ProcureAccess.Modules.IdentityAccess.Contracts.Contributors;
using ProcureAccess.Modules.Platform.Contracts.Errors;
using ProcureAccess.Modules.Platform.Contracts.RateLimiting;

namespace ProcureAccess.Modules.Directory.Contribution;

/// <summary>
/// <c>POST /api/v1/directory/products/{id}/contributions</c> (ARCHITECTURE §4.5, §7.2; SPEC
/// R-CTR-02 – R-CTR-04, §8.23; S8-13): a signed-in user publishes an experience report about a
/// product of the directory under one of their contributor profiles. Antiforgery by the
/// middleware, a confirmed address (SEC-10) and the two rate limits of SPEC §7.3 (API-05).
/// </summary>
/// <remarks>
/// <para><b>No organisation (PUB-04).</b> Nothing here reads a membership: the caller needs an
/// account with a confirmed address and a contributor profile, nothing else.</para>
/// <para><b>Consent (PRV-09).</b> Without <c>consent.given: true</c> nothing is published: 422
/// <c>consent-required</c> with a field error at <c>consent</c> when everything else is in order,
/// and one more field error of the 400 when it is not, so a form shows all its errors at once.</para>
/// <para><b>Two windows.</b> An endpoint carries one policy of the rate-limit middleware — the
/// hourly one, which counts every request. The daily one is asked through
/// <see cref="IKeyedRateLimiter"/> with the user's id once the body is in order, so it counts the
/// reports a user tried to publish.</para>
/// </remarks>
internal static class ContributionEndpoint
{
    /// <summary>
    /// Without a route constraint, as every write endpoint: an id that is no GUID is a 400
    /// <c>validation</c> from the binding (API-01), not the 404 of a route that does not match.
    /// </summary>
    public const string Path = "/products/{id}/contributions";

    public static void Map(IEndpointRouteBuilder routes)
    {
        routes.MapPost(Path, PublishAsync)
            .RequireAuthorization(IdentityAccessPolicies.ConfirmedEmail)
            .RequireRateLimiting(RateLimitPolicies.ExperienceReport)
            .WithName("PublishExperienceReport")
            .WithSummary("Publishes an experience report about a product of the directory under one of the caller's contributor profiles")
            .WithDescription(
                "200 with softwareProductId, entryId, versionNumber and publishedAt; the same answer again for the same " +
                "clientRequestId with the same body. Every request publishes a new report: a report is not updated but " +
                "withdrawn and written anew. Body { contributorProfileId, clientRequestId, narrative, " +
                "assistiveTechnologyContext?, productVersionUsed?, context?: { appTypeIds[] }, consent: { given, textVersion }, " +
                "assessments?: [{ criterionRevisionId, value, note? }] }; the report is always an independent statement " +
                "without a test status, and a channel or use-case member is refused like every unknown member. 400 " +
                "validation at contributorProfileId (missing, or not a profile of the caller), clientRequestId, narrative, " +
                "assistiveTechnologyContext, productVersionUsed, context.appTypeIds[i], consent.textVersion (not the version " +
                "shown now) or assessments[i] (a criterion or a value the catalog does not offer for the stated app types); " +
                "400 selection-excluded; 400 antiforgery; 401; 403 email-unconfirmed; 404 for a product that is not in the " +
                "directory (propose it with a product request) and while no catalog release is active; 409 request-conflict " +
                "(the clientRequestId was used for another request); 422 consent-required with a field error at consent; 429.")
            .Accepts<ContributionBody>("application/json")
            .Produces<ContributionResponse>()
            .ProducesValidationProblem()
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            .ProducesProblem(StatusCodes.Status403Forbidden)
            .ProducesProblem(StatusCodes.Status404NotFound)
            .ProducesProblem(StatusCodes.Status409Conflict)
            .ProducesProblem(StatusCodes.Status422UnprocessableEntity)
            .ProducesProblem(StatusCodes.Status429TooManyRequests);
    }

    private static async Task<IResult> PublishAsync(
        Guid id,
        ContributionBody body,
        ClaimsPrincipal user,
        ContributionSettings settings,
        ICallerContributorProfiles profiles,
        IKeyedRateLimiter limiter,
        ContributionService contributions,
        CancellationToken cancellationToken)
    {
        var reading = ContributionBodyReader.Read(body, settings);
        var errors = new Dictionary<string, string[]>(reading.Errors, StringComparer.Ordinal);

        // One answer for a missing profile, an unknown one and one of somebody else: which of them
        // it is says something about another user's profiles (PRV-04).
        if (body.ContributorProfileId is { } profileId
            && !errors.ContainsKey(ContributionBodyReader.ProfileField)
            && !await profiles.IsOfCallerAsync(user, profileId, cancellationToken))
        {
            errors[ContributionBodyReader.ProfileField] = [ContributionBodyReader.ProfileMessage];
        }

        if (errors.Count > 0)
        {
            if (!reading.ConsentGiven)
            {
                errors[ContributionBodyReader.ConsentField] = [ContributionBodyReader.ConsentMessage];
            }

            return TypedResults.ValidationProblem(errors, type: ProblemTypes.Validation);
        }

        if (reading.Input is not { } input)
        {
            return TypedResults.Problem(new HttpValidationProblemDetails(
                new Dictionary<string, string[]>(StringComparer.Ordinal)
                {
                    [ContributionBodyReader.ConsentField] = [ContributionBodyReader.ConsentMessage],
                })
            {
                Status = StatusCodes.Status422UnprocessableEntity,
                Type = ProblemTypes.ConsentRequired,
                Detail = "An experience report is published only with the consent of its author.",
            });
        }

        // The second window of SPEC §7.3 (20 per day); throws the 429 of every rate limit.
        limiter.Acquire(
            RateLimitPolicies.ExperienceReportDaily,
            user.FindFirstValue(ClaimTypes.NameIdentifier) ?? throw new InvalidOperationException("The signed-in user has no id."));

        var result = await contributions.ContributeAsync(id, input, cancellationToken);
        return result.Outcome switch
        {
            ContributionOutcome.Done => TypedResults.Ok(result.Contribution),
            ContributionOutcome.ProductUnknown => TypedResults.Problem(
                detail: "This product is not in the directory. An experience report cannot add a product: propose it with a " +
                        "product request (POST /api/v1/directory/product-identity-requests).",
                statusCode: StatusCodes.Status404NotFound,
                type: ProblemTypes.NotFound),
            ContributionOutcome.NoActiveRelease => TypedResults.Problem(
                detail: "No catalog release is active.",
                statusCode: StatusCodes.Status404NotFound,
                type: ProblemTypes.NotFound),
            ContributionOutcome.Invalid => TypedResults.ValidationProblem(
                new Dictionary<string, string[]>(result.Errors, StringComparer.Ordinal), type: ProblemTypes.Validation),
            ContributionOutcome.Excluded => TypedResults.ValidationProblem(
                new Dictionary<string, string[]>(result.Errors, StringComparer.Ordinal),
                detail: "An app type is excluded by another one.",
                type: ProblemTypes.SelectionExcluded),
            ContributionOutcome.RequestConflict => TypedResults.Problem(
                detail: "This clientRequestId was used for another request.",
                statusCode: StatusCodes.Status409Conflict,
                type: ProblemTypes.RequestConflict),
            _ => throw new InvalidOperationException($"Unknown outcome {result.Outcome} of an experience report."),
        };
    }
}
