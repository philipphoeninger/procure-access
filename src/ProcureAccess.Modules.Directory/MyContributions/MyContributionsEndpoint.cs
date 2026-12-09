// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

using System.Security.Claims;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using ProcureAccess.Modules.IdentityAccess.Contracts.Contributors;

namespace ProcureAccess.Modules.Directory.MyContributions;

/// <summary>
/// <c>GET /api/v1/directory/my-contributions</c>: everything the signed-in account published
/// across its contributor profiles, for „Meine Beiträge“ S53 (SPEC R-CTR-05, §8.28; ARCHITECTURE
/// §7.2; S8-18a) — experience reports, test results and entries published from projects under the
/// account's profiles, withdrawn ones included.
/// </summary>
/// <remarks>
/// <para><b>Only the caller's own (PRV-04, TEN-10):</b> IdentityAccess names the caller's profiles;
/// no parameter can name another account or profile, so the list never holds somebody else's
/// item. An entry of a project that the caller may withdraw as an Editor without its profile is
/// not listed: it is not the caller's contribution (SPEC R-CTR-05).</para>
/// <para><b>Who:</b> every signed-in user — no organisation, no confirmed address (reading
/// writes nothing). No rate limit (SPEC §7.3 names none). Never cached: the answer leaves with
/// <c>no-store</c> from the platform's default (TEN-04).</para>
/// </remarks>
internal static class MyContributionsEndpoint
{
    public const string Path = "/my-contributions";

    public static RouteHandlerBuilder Map(IEndpointRouteBuilder routes) =>
        routes.MapGet(Path, HandleAsync)
            .RequireAuthorization()
            .WithName("ListMyContributions")
            .WithSummary("Everything the signed-in account published across its contributor profiles")
            .WithDescription(
                "Signed in. Experience reports, test results and entries published from projects under the caller's own " +
                "contributor profiles, withdrawn ones included, the newest publication first. Each item: entryId, " +
                "softwareProductId, productName, kind (projectEntry | testResult | experienceReport), profile " +
                "{ displayName, kind }, publishedAt and versionNumber of the version the directory shows, state " +
                "(published | restricted | withdrawn), withdrawnAt. No id of a profile or an account. 401 anonymous.")
            .Produces<MyContributionsResponse>(StatusCodes.Status200OK, "application/json")
            .ProducesProblem(StatusCodes.Status401Unauthorized);

    private static async Task<IResult> HandleAsync(
        ClaimsPrincipal user,
        ICallerContributorProfiles profiles,
        MyContributionList list,
        CancellationToken cancellationToken)
    {
        var own = await profiles.OfCallerAsync(user, cancellationToken);
        return TypedResults.Ok(new MyContributionsResponse(await list.ReadAsync(own, cancellationToken)));
    }
}

/// <summary>The answer of <see cref="MyContributionsEndpoint"/>: the caller's contributions, the newest first.</summary>
internal sealed record MyContributionsResponse(IReadOnlyList<MyContributionResponse> Items);
