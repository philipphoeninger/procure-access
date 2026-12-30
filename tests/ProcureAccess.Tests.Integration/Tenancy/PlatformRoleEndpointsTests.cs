// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authorization.Infrastructure;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.DependencyInjection;
using ProcureAccess.Modules.IdentityAccess.Contracts.Accounts;
using ProcureAccess.Tests.Integration.Infrastructure;
using Shouldly;
using Xunit;

namespace ProcureAccess.Tests.Integration.Tenancy;

/// <summary>
/// TEN-06, the list of what the platform roles guard (S8-26, owner decision D2 (a)): every route
/// whose authorisation names a role is listed here with that role. These are the
/// PlatformAdmin's routes below <c>/api/v1/admin</c>, whose answers per role are tested in
/// <c>ProductRequestAdministrationTests</c> and <c>ProductMergeTests</c>, and since step 7 (S9-12)
/// the Moderator's routes below <c>/api/v1/moderation</c> (SPEC §8.34), tested in
/// <c>ModerationCasesEndpointTests</c> and <c>ModerationDecisionEndpointTests</c>: none of them accepts PlatformAdmin alone (R-MOD-06). No
/// route requires <c>CatalogEditor</c> — the catalog is imported by the command line (SPEC SD20);
/// a new role-guarded route fails this test until it is listed and has its "every other role is
/// rejected" rows.
/// </summary>
public sealed class PlatformRoleEndpointsTests(ApiFixture api) : IntegrationTest(api)
{
    private static readonly IReadOnlyDictionary<string, string> RoleGatedRoutes = new Dictionary<string, string>(StringComparer.Ordinal)
    {
        ["GET /api/v1/admin/product-identity-requests"] = PlatformRoles.PlatformAdmin,
        ["POST /api/v1/admin/product-identity-requests/{id}/accept"] = PlatformRoles.PlatformAdmin,
        ["POST /api/v1/admin/product-identity-requests/{id}/reject"] = PlatformRoles.PlatformAdmin,
        ["POST /api/v1/admin/products/{id}/merge"] = PlatformRoles.PlatformAdmin,
        ["GET /api/v1/moderation/cases"] = PlatformRoles.Moderator,
        ["GET /api/v1/moderation/entries/{id}"] = PlatformRoles.Moderator,
        ["POST /api/v1/moderation/entries/{id}/actions"] = PlatformRoles.Moderator,
    };

    [Fact(DisplayName = "INV:TEN-06 " + nameof(Routes_ThatRequireAPlatformRole_AreExactlyTheListedOnesEachWithOneRoleAndNoneRequiresCatalogEditor))]
    [Trait("Invariant", "TEN-06")]
    public async Task Routes_ThatRequireAPlatformRole_AreExactlyTheListedOnesEachWithOneRoleAndNoneRequiresCatalogEditor()
    {
        var policies = Api.Factory.Services.GetRequiredService<IAuthorizationPolicyProvider>();
        var endpoints = Api.Factory.Services.GetServices<EndpointDataSource>().SelectMany(source => source.Endpoints).OfType<RouteEndpoint>().ToList();
        endpoints.Count.ShouldBeGreaterThan(50);

        var found = new Dictionary<string, string>(StringComparer.Ordinal);
        foreach (var endpoint in endpoints)
        {
            var policy = await AuthorizationPolicy.CombineAsync(
                policies, endpoint.Metadata.GetOrderedMetadata<IAuthorizeData>(), endpoint.Metadata.GetOrderedMetadata<AuthorizationPolicy>());
            var roles = policy?.Requirements.OfType<RolesAuthorizationRequirement>().SelectMany(r => r.AllowedRoles).Distinct(StringComparer.Ordinal).Order(StringComparer.Ordinal).ToList() ?? [];
            // The versioned group writes its segment as a route parameter; there is one version.
            var route = ("/" + endpoint.RoutePattern.RawText!.TrimStart('/')).Replace("v{version:apiVersion}", "v1", StringComparison.Ordinal);
            foreach (var method in endpoint.Metadata.GetMetadata<IHttpMethodMetadata>()?.HttpMethods ?? ["ANY"])
            {
                if (roles.Count > 0)
                {
                    found[$"{method} {route}"] = string.Join(",", roles);
                }
                else
                {
                    // The administration and the moderation have no route that a role does not guard.
                    route.ShouldNotStartWith("/api/v1/admin", Case.Sensitive);
                    route.ShouldNotStartWith("/api/v1/moderation", Case.Sensitive);
                }
            }
        }

        found.ShouldBe(
            RoleGatedRoutes,
            ignoreOrder: true,
            "A route that requires a platform role is listed here and has a test that every other role is rejected (TEN-06).");
        // One role per route — never "PlatformAdmin or Moderator" — and each below its own prefix.
        found.ShouldAllBe(route => route.Value == (route.Key.Contains(" /api/v1/moderation/", StringComparison.Ordinal)
            ? PlatformRoles.Moderator
            : PlatformRoles.PlatformAdmin));
        PlatformRoles.All.ShouldBe([PlatformRoles.PlatformAdmin, PlatformRoles.CatalogEditor, PlatformRoles.Moderator], ignoreOrder: true);
    }
}
