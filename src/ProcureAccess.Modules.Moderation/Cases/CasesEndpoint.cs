// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace ProcureAccess.Modules.Moderation.Cases;

/// <summary>
/// <c>GET /api/v1/moderation/cases</c> (SPEC R-MOD-06, R-MOD-07, §8.34; TEN-06; S9-12): the
/// moderator's queue, since S9-13a with the restricted entries. The group requires the policy <c>ModerationReview</c> — the role
/// <c>Moderator</c> alone. Never cached (Platform's <c>no-store</c>).
/// </summary>
internal static class CasesEndpoint
{
    public const string Path = "/cases";

    public static void Map(IEndpointRouteBuilder routes)
    {
        routes.MapGet(Path, ListAsync)
            .WithName("ListModerationCases")
            .WithSummary("The open moderation cases, the oldest first report first")
            .WithDescription(
                "Moderator. At most 50 cases; openTotal counts all. A case names the kind of entry, the product, the " +
                "publishing profile, its state (flagged, underReview, restrictedNewVersion), the number of open reports and " +
                "the moment of the first. restricted lists the restricted entries, the newest restriction first, with " +
                "hasNewVersion; restrictedTotal counts all. Nothing of a reporter and no description is returned. 401; 403 " +
                "for every other user, a PlatformAdmin without the role too.")
            .Produces<ModerationCasesResponse>(StatusCodes.Status200OK, "application/json")
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            .ProducesProblem(StatusCodes.Status403Forbidden);
    }

    private static async Task<IResult> ListAsync(ModerationCases cases, CancellationToken cancellationToken) =>
        TypedResults.Ok(await cases.ListAsync(cancellationToken));
}
