// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using ProcureAccess.Modules.IdentityAccess.Contracts.Accounts;
using ProcureAccess.Modules.IdentityAccess.Contracts.Contributors;
using ProcureAccess.Modules.IdentityAccess.Contracts.Organizations;
using ProcureAccess.Modules.Platform.Contracts.Errors;
using ProcureAccess.Modules.Platform.Contracts.RateLimiting;
using ProcureAccess.Modules.Workspace.Candidates;

namespace ProcureAccess.Modules.Workspace.Publication;

/// <summary>
/// <c>POST /api/v1/candidates/{id}/publication</c> (ARCHITECTURE §7.2; SPEC §8.19, R-PUB-01 –
/// R-PUB-07; S8-10): an Editor or Owner publishes a candidate product into the directory, or
/// publishes it again as a new version of its entry. Antiforgery by the middleware, a confirmed
/// address (SEC-10) and the rate limit of SPEC §7.3 (API-05).
/// </summary>
internal static class PublicationEndpoint
{
    private const string ProfileField = "contributorProfileId";
    private const string ProductField = "productIdentity";
    private const string RequestIdField = "clientRequestId";
    private const string TestStatusField = "testStatus";

    public static IEndpointRouteBuilder Map(IEndpointRouteBuilder routes)
    {
        routes.MapGroup("/candidates").WithTags("Publication").RequireAuthorization()
              .MapPost("/{id}/publication", PublishAsync)
              .RequireAuthorization(IdentityAccessPolicies.ConfirmedEmail)
              .RequireRateLimiting(RateLimitPolicies.WorkspacePublication)
              .WithName("PublishCandidate")
              .WithSummary("Publishes a candidate product in the directory, or its entry again as a new version (Editor or Owner)")
              .WithDescription(
                  "200 with softwareProductId, entryId, versionNumber and publishedAt; the same answer again for the same " +
                  "clientRequestId with the same body. Body { contributorProfileId, productIdentity?: { softwareProductId } | " +
                  "{ createNew: true }, clientRequestId }; the entry is always an independent statement, and a channel member " +
                  "is refused like every unknown member. productIdentity is not read when the candidate is linked to a product " +
                  "or has an entry. 400 validation at contributorProfileId (missing, or not a profile of the caller), " +
                  "clientRequestId or productIdentity (both members, none where one is needed, or an unknown product); 400 " +
                  "antiforgery; 401; 403 email-unconfirmed or below Editor; 404; 409 project-archived, profile-mismatch (the " +
                  "entry was published under another profile), request-conflict (the clientRequestId was used for another " +
                  "request) or conflict (another request changes the entry right now); 422 test-status-unknown with a field " +
                  "error at testStatus; 422 no-criteria-list; 429.")
              .Accepts<PublicationBody>("application/json")
              .Produces<PublicationResponse>()
              .ProducesValidationProblem()
              .ProducesProblem(StatusCodes.Status403Forbidden)
              .ProducesProblem(StatusCodes.Status404NotFound)
              .ProducesProblem(StatusCodes.Status409Conflict)
              .ProducesProblem(StatusCodes.Status422UnprocessableEntity)
              .ProducesProblem(StatusCodes.Status429TooManyRequests);
        return routes;
    }

    private static async Task<IResult> PublishAsync(
        Guid id,
        PublicationBody body,
        ClaimsPrincipal user,
        IAuthorizationService authorization,
        CandidateService candidates,
        ICallerContributorProfiles profiles,
        CandidatePublicationService publications,
        CancellationToken cancellationToken)
    {
        var organizationId = await candidates.OrganizationOfCandidateAsync(id, cancellationToken);
        if (await WorkspaceAccess.RefusedAsync(authorization, user, organizationId, OrganizationRoleRequirement.Editor) is { } refused)
        {
            return refused;
        }

        var errors = new Dictionary<string, string[]>(StringComparer.Ordinal);
        if (body.ClientRequestId is null || body.ClientRequestId == Guid.Empty)
        {
            errors[RequestIdField] = ["The id of the form instance is required."];
        }

        var product = body.ProductIdentity;
        var chosenProduct = product?.SoftwareProductId;
        var createNew = product?.CreateNew == true;
        if (product is not null && (chosenProduct is null) == !createNew)
        {
            errors[ProductField] = ["Name a product of the directory or ask for a new one, not both."];
        }

        // One answer for a missing profile, an unknown one and one of somebody else: which of them
        // it is says something about another user's profiles (PRV-04).
        if (body.ContributorProfileId is not { } profileId
            || !await profiles.IsOfCallerAsync(user, profileId, cancellationToken))
        {
            errors[ProfileField] = ["One of your contributor profiles is required."];
        }

        if (errors.Count > 0)
        {
            return TypedResults.ValidationProblem(errors, type: ProblemTypes.Validation);
        }

        var result = await publications.PublishAsync(
            id,
            new PublicationInput(body.ContributorProfileId!.Value, body.ClientRequestId!.Value, chosenProduct, createNew),
            WorkspaceAccess.UserIdOf(user),
            cancellationToken);
        return result.Outcome switch
        {
            CandidatePublicationOutcome.Done => TypedResults.Ok(result.Publication),
            CandidatePublicationOutcome.NotFound => WorkspaceAccess.NotFound(),
            CandidatePublicationOutcome.ProjectArchived => WorkspaceAccess.ProjectArchived(),
            CandidatePublicationOutcome.TestStatusUnknown => TypedResults.Problem(new HttpValidationProblemDetails(
                new Dictionary<string, string[]>(StringComparer.Ordinal)
                {
                    [TestStatusField] = ["State whether the product was tested: tested or notTested."],
                })
            {
                Status = StatusCodes.Status422UnprocessableEntity,
                Type = ProblemTypes.TestStatusUnknown,
                Detail = "A candidate whose test status is unknown is never published.",
            }),
            CandidatePublicationOutcome.NoCriteriaList => TypedResults.Problem(
                detail: "The project has no criteria list; an entry always shows how the product meets one.",
                statusCode: StatusCodes.Status422UnprocessableEntity,
                type: ProblemTypes.NoCriteriaList),
            CandidatePublicationOutcome.ProfileMismatch => TypedResults.Problem(
                detail: "The entry of this candidate was published under another contributor profile; only that profile can update it.",
                statusCode: StatusCodes.Status409Conflict,
                type: ProblemTypes.ProfileMismatch),
            CandidatePublicationOutcome.ProductUnknown => TypedResults.ValidationProblem(
                new Dictionary<string, string[]>(StringComparer.Ordinal)
                {
                    [ProductField] = ["Name a product of the directory or ask for a new one."],
                },
                type: ProblemTypes.Validation),
            CandidatePublicationOutcome.RequestConflict => TypedResults.Problem(
                detail: "This clientRequestId was used for another request.",
                statusCode: StatusCodes.Status409Conflict,
                type: ProblemTypes.RequestConflict),
            CandidatePublicationOutcome.EntryBusy => TypedResults.Problem(
                detail: "Another request changes the entry at this moment.",
                statusCode: StatusCodes.Status409Conflict,
                type: ProblemTypes.Conflict,
                extensions: new Dictionary<string, object?>(StringComparer.Ordinal) { ["editorDisplayName"] = null }),
            _ => throw new InvalidOperationException($"Unknown outcome {result.Outcome} of a publication."),
        };
    }
}
