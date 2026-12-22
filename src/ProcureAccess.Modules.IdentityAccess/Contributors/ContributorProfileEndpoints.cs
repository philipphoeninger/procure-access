// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

using System.Security.Claims;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Routing;
using ProcureAccess.Modules.IdentityAccess.Contracts.Accounts;
using ProcureAccess.Modules.IdentityAccess.Domain;
using ProcureAccess.Modules.Platform.Contracts.Errors;
using ProcureAccess.Modules.Platform.Contracts.RateLimiting;

namespace ProcureAccess.Modules.IdentityAccess.Contributors;

/// <summary>
/// The signed-in user's contributor profiles (SPEC R-CTR-01, §8.6; ARCHITECTURE §5.2, §7.2; S8-12):
/// the profiles S35, S51 and S55 offer for „Veröffentlichen als“, and S50 „Beitragsprofil anlegen“.
/// </summary>
/// <remarks>
/// <para>Both endpoints need a sign-in (401) and <b>no organisation</b> (PUB-04): nothing here
/// reads a membership. Creating also needs a confirmed address
/// (<see cref="IdentityAccessPolicies.ConfirmedEmail"/>, SEC-10) and is validated against
/// antiforgery like every state-changing endpoint (SEC-02). It is limited to 5 requests per day
/// per user 🔧 (<see cref="RateLimitPolicies.ContributorProfileCreation"/>, SPEC §7.3; S9-06,
/// #526): a display name is unique and permanent, so no account may reserve many. The limit counts
/// every request that passed authorization, also one refused for its name, as the limit on
/// creating organisations does.</para>
/// <para><b>Never a user (PRV-04).</b> The answers name profiles — id, display name, kind,
/// creation time — and nothing of the account. The id is given to the profile's own user only, who
/// sends it back when publishing; the directory never shows it. A user may hold several profiles;
/// only this list, private to the user, shows them together.</para>
/// <para>No endpoint changes or deletes a profile: name and kind are fixed after creation
/// (SPEC R-CTR-01 names no change; account deletion detaches profiles and leaves them as they are, S8-24).</para>
/// </remarks>
internal static class ContributorProfileEndpoints
{
    public const string GroupPath = "/contributor-profiles";

    /// <summary>The kinds as the API names them, as in the directory answers and the data export.</summary>
    private static readonly IReadOnlyDictionary<string, ContributorKind> Kinds =
        new Dictionary<string, ContributorKind>(StringComparer.Ordinal)
        {
            ["individual"] = ContributorKind.Individual,
            ["institution"] = ContributorKind.Institution,
            ["vendor"] = ContributorKind.Vendor,
            ["auditor"] = ContributorKind.Auditor,
        };

    /// <summary>Maps the endpoints below <c>/contributor-profiles</c> of <paramref name="routes"/>, the versioned group.</summary>
    public static IEndpointRouteBuilder MapContributorProfileEndpoints(this IEndpointRouteBuilder routes)
    {
        var profiles = routes.MapGroup(GroupPath).WithTags("ContributorProfiles").RequireAuthorization();

        profiles.MapGet("", ListMineAsync)
                .WithName("GetContributorProfiles")
                .WithSummary("The signed-in user's contributor profiles")
                .WithDescription("200 [ { id, displayName, kind, createdAt } ], oldest first; an empty list without a profile; 401.")
                .Produces<IReadOnlyList<ContributorProfileResponse>>();

        profiles.MapPost("", CreateAsync)
                .RequireAuthorization(IdentityAccessPolicies.ConfirmedEmail)
                .RequireRateLimiting(RateLimitPolicies.ContributorProfileCreation)
                .WithName("PostContributorProfile")
                .WithSummary("Creates a contributor profile of the signed-in user")
                .WithDescription(
                    "201 { id, displayName, kind, createdAt } with the display name in its normal form (trimmed, " +
                    "runs of white space as one space, NFC). 400 validation at 'displayName' (required, at most 60 " +
                    "characters in normal form, no control characters) or 'kind' (individual, institution, vendor, auditor); 400 antiforgery; " +
                    "401; 403 email-unconfirmed; 409 display-name-taken when a profile of that name exists, " +
                    "compared without case; 429 rate-limit with retryAfterMinutes after 5 requests per day per user " +
                    "(configurable).")
                .Accepts<CreateContributorProfileBody>("application/json")
                .Produces<ContributorProfileResponse>(StatusCodes.Status201Created)
                .ProducesValidationProblem()
                .ProducesProblem(StatusCodes.Status409Conflict)
                .ProducesProblem(StatusCodes.Status429TooManyRequests);

        return routes;
    }

    private static async Task<Ok<List<ContributorProfileResponse>>> ListMineAsync(
        ClaimsPrincipal user,
        ContributorProfileService profiles,
        CancellationToken cancellationToken)
    {
        var mine = await profiles.ListOfAsync(UserIdOf(user), cancellationToken);
        return TypedResults.Ok(mine.Select(ResponseOf).ToList());
    }

    private static async Task<Results<Created<ContributorProfileResponse>, ValidationProblem, ProblemHttpResult>> CreateAsync(
        CreateContributorProfileBody body,
        ClaimsPrincipal user,
        ContributorProfileService profiles,
        CancellationToken cancellationToken)
    {
        var errors = new Dictionary<string, string[]>(StringComparer.Ordinal);
        var name = ContributorProfile.NormalizeDisplayName(body.DisplayName);
        if (name.Length == 0)
        {
            errors["displayName"] = ["The display name is required."];
        }
        else if (name.Length > ContributorProfile.DisplayNameMaxLength)
        {
            errors["displayName"] = [$"The display name has at most {ContributorProfile.DisplayNameMaxLength} characters."];
        }
        else if (name.Any(char.IsControl))
        {
            // Also U+0000, which PostgreSQL does not store: a 400 here, not a 500 at the insert.
            errors["displayName"] = ["The display name must not contain control characters."];
        }

        if (body.Kind is null || !Kinds.TryGetValue(body.Kind, out var kind))
        {
            errors["kind"] = ["The kind is required: individual, institution, vendor or auditor."];
            kind = default;
        }

        if (errors.Count > 0)
        {
            return TypedResults.ValidationProblem(errors, type: ProblemTypes.Validation);
        }

        var profile = await profiles.CreateAsync(UserIdOf(user), name, kind, cancellationToken);
        if (profile is null)
        {
            return TypedResults.Problem(
                statusCode: StatusCodes.Status409Conflict,
                type: ProblemTypes.DisplayNameTaken,
                title: "The display name is taken",
                detail: "A contributor profile with this display name exists. Choose another name.");
        }

        return TypedResults.Created($"/api/v1{GroupPath}", ResponseOf(profile));
    }

    private static ContributorProfileResponse ResponseOf(ContributorProfile profile) =>
        new(profile.Id, profile.DisplayName, Kinds.Single(k => k.Value == profile.Kind).Key, profile.CreatedAt);

    /// <summary>The signed-in user's id; the group requires a sign-in, so it is always there.</summary>
    private static string UserIdOf(ClaimsPrincipal user) =>
        user.FindFirstValue(ClaimTypes.NameIdentifier)
        ?? throw new InvalidOperationException("A signed-in principal without a user id reached a contributor-profile endpoint.");
}

/// <summary>Body of <c>POST /api/v1/contributor-profiles</c>; both fields are checked by the endpoint.</summary>
internal sealed record CreateContributorProfileBody(string? DisplayName, string? Kind);

/// <summary>
/// One contributor profile of the signed-in user. It names no user and no account (PRV-04): the
/// scan of <c>ContributorProfileEndpointsTests</c> fails for a field that does.
/// </summary>
/// <param name="Id">What the user sends as <c>contributorProfileId</c> when publishing.</param>
/// <param name="Kind"><c>individual</c>, <c>institution</c>, <c>vendor</c> or <c>auditor</c>.</param>
internal sealed record ContributorProfileResponse(Guid Id, string DisplayName, string Kind, DateTimeOffset CreatedAt);
