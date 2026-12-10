// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Npgsql;
using ProcureAccess.Modules.Directory.Domain;
using ProcureAccess.Modules.Directory.Persistence;
using ProcureAccess.Tests.Integration.Infrastructure;
using Shouldly;
using Xunit;

namespace ProcureAccess.Tests.Integration.Tenancy;

/// <summary>
/// How TEN-01 and TEN-02 treat the directory (S7-21): its data is public, so no entity of
/// <see cref="DirectoryDbContext"/> carries <c>OrganizationId</c> and none has a query filter.
/// TEN-01 finds scoped entities by that property (<see cref="OrganizationIsolationTests"/>), so an
/// entity without it would simply not be looked at. This test makes the absence a listed
/// decision: every Directory entity is in <see cref="PublicEntities"/> with the reason why it has
/// no organisation, and an entity that gains one fails here (PRV-03) instead of quietly becoming a
/// tenant-scoped row of a public table.
/// </summary>
/// <remarks>
/// TEN-02 needs no entry for the Directory: without a filter there is nothing
/// <c>IgnoreQueryFilters()</c> could bypass. Raw SQL in the module would still have to be
/// allow-listed in <c>IgnoreQueryFiltersAllowListTests</c>, which scans <c>src/</c> as a whole.
/// </remarks>
public sealed class DirectoryPublicDataTests(ApiFixture api) : IntegrationTest(api)
{
    /// <summary>Every entity of the Directory context and why it belongs to no organisation.</summary>
    private static readonly IReadOnlyDictionary<Type, string> PublicEntities = new Dictionary<Type, string>
    {
        [typeof(SoftwareProduct)] =
            "An identity shared by everyone who writes about the product (ADR-005); it belongs to nobody.",
        [typeof(PublishedEntry)] =
            "Public by purpose and pseudonymous: its provenance is the contributor profile, never an organisation (PRV-03).",
        [typeof(PublishedEntryVersion)] = "The published content of an entry; public with it.",
        [typeof(PublishedEntryAppType)] = "Context of a version; public with it.",
        [typeof(PublishedEntryUseCase)] = "Context of a version; public with it.",
        [typeof(PublishedAssessment)] = "Published values of a version; public with it.",
        [typeof(PublishedTestEvidence)] = "The redacted evidence of a version; public with it.",
        [typeof(ExperienceReport)] =
            "A contribution of a person, by design without an organisation (Flow D); its consent fields are kept out of read DTOs, not out of a tenant.",
        [typeof(PublicationConsent)] =
            "Not public (PRV-08), but not tenant data either: Flow E reads no organisation. It is kept out of every read DTO.",
        [typeof(ProductIdentityRequest)] =
            "Not public and not tenant data: a user's proposal of a product, made without an organisation (Flow D, S8-13b). It names the " +
            "account that asked and is returned by no read of the directory; only the PlatformAdmin's list reads it (S8-22).",
        [typeof(AdministrationLogEntry)] =
            "Not public and not tenant data: what a PlatformAdmin did with a product request or a duplicate (S8-22a, O-S8-5). It names " +
            "the administrator's account, never a requester, a profile or an entry, and no endpoint reads it.",
    };

    [Fact(DisplayName = "INV:TEN-01 " + nameof(DirectoryEntities_Model_AreListedAsPublicWithoutOrganizationAndWithoutFilter))]
    [Trait("Invariant", "TEN-01")]
    public void DirectoryEntities_Model_AreListedAsPublicWithoutOrganizationAndWithoutFilter()
    {
        using var scope = Api.Factory.Services.CreateScope();
        var model = scope.ServiceProvider.GetRequiredService<DirectoryDbContext>().Model;

        model.GetEntityTypes().Select(e => e.ClrType).ShouldBe(PublicEntities.Keys, ignoreOrder: true,
            "Every Directory entity is listed in PublicEntities with the reason why it has no organisation (TEN-01).");
        foreach (var entityType in model.GetEntityTypes())
        {
            entityType.GetProperties().Select(p => p.Name)
                      .ShouldNotContain(name => name.Contains("Organization", StringComparison.OrdinalIgnoreCase),
                          $"{entityType.ClrType.Name} must not name an organisation (PRV-03).");
            entityType.ClrType.GetProperties().Select(p => p.Name)
                      .ShouldNotContain(name => name.Contains("Organization", StringComparison.OrdinalIgnoreCase));
            entityType.GetDeclaredQueryFilters().ShouldBeEmpty(
                $"{entityType.ClrType.Name} is public data: a query filter would hide rows from some readers.");
        }
    }

    [Fact(DisplayName = "INV:TEN-01 " + nameof(DirectorySchema_Columns_NameNoOrganization))]
    [Trait("Invariant", "TEN-01")]
    public async Task DirectorySchema_Columns_NameNoOrganization()
    {
        await using var connection = new NpgsqlConnection(Api.ConnectionString);
        await connection.OpenAsync(TestContext.Current.CancellationToken);
        await using var command = new NpgsqlCommand(
            """
            SELECT count(*) FILTER (WHERE column_name ILIKE '%organi%'), count(*)
            FROM information_schema.columns WHERE table_schema = 'directory'
            """,
            connection);
        await using var reader = await command.ExecuteReaderAsync(TestContext.Current.CancellationToken);
        await reader.ReadAsync(TestContext.Current.CancellationToken);

        reader.GetInt64(0).ShouldBe(0);
        reader.GetInt64(1).ShouldBeGreaterThan(0, "the schema was read");
    }
}
