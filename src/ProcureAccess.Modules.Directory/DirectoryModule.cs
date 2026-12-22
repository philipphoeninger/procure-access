// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using ProcureAccess.Modules.Directory.Accounts;
using ProcureAccess.Modules.Directory.Administration;
using ProcureAccess.Modules.Directory.Contracts;
using ProcureAccess.Modules.Directory.Contribution;
using ProcureAccess.Modules.Directory.Entries;
using ProcureAccess.Modules.Directory.Identity;
using ProcureAccess.Modules.Directory.Moderation;
using ProcureAccess.Modules.Directory.MyContributions;
using ProcureAccess.Modules.Directory.Persistence;
using ProcureAccess.Modules.Directory.Publication;
using ProcureAccess.Modules.Directory.Search;
using ProcureAccess.Modules.Directory.Seeding;
using ProcureAccess.Modules.Directory.VendorPublications;
using ProcureAccess.Modules.Directory.Withdrawal;
using ProcureAccess.Modules.IdentityAccess.Contracts.Accounts;
using ProcureAccess.Modules.Platform.Contracts.Persistence;

namespace ProcureAccess.Modules.Directory;

/// <summary>
/// Registration of the Directory module (ARCHITECTURE §4.3): software product identities, published
/// entries and versions, experience reports and consent records. Since S7-21 it owns its tables
/// (<see cref="DirectoryDbContext"/>, schema <c>directory</c>) and since S7-22 it has
/// <see cref="PublishedEntryFactory"/>, since S7-23 <see cref="ProductIdentityResolver"/> and the
/// projection across catalog releases, since S7-24 the test directory of the development and E2E
/// stacks (<see cref="SeedTestEntriesAsync"/>), since S7-25 the public search
/// <c>GET /api/v1/directory/products</c>, since S7-27a the product page
/// (<c>…/products/{id}</c> and <c>…/products/{id}/entries</c>), since S7-27b the entry detail and
/// the comparison with a criteria list, since S8-10 the write path of Flow B behind
/// <see cref="IPublicationGateway"/>, since S8-11 the withdrawal of an entry
/// (<c>DELETE …/entries/{id}</c>), since S8-14a the identity matches of the resolver for the
/// signed-in user (<c>…/products/identity-matches</c>), since S8-13 the write path of Flow D
/// (<c>POST …/products/{id}/contributions</c>), since S8-13b the criteria a report may assess
/// (<c>GET …/contribution-criteria</c>) and the product request (<c>POST …/product-identity-requests</c>);
/// since S8-22a the identity of a stored product for the report form (<c>GET …/products/{id}/identity</c>)
/// and, below <c>/admin</c>, the PlatformAdmin's product requests (list, accept, reject), since S8-22b
/// the merge of a duplicate product (<c>POST /admin/products/{id}/merge</c>), which every read folds
/// into its target.
/// </summary>
public static class DirectoryModule
{
    private const string ConnectionStringName = "ProcureAccess";

    /// <summary>Registers the services of the Directory module. Called once from <c>Program.cs</c>.</summary>
    public static IServiceCollection AddDirectoryModule(this IServiceCollection services, IConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(configuration);

        // Same database and connection string as the other contexts (ADR-014).
        var connectionString = configuration.GetConnectionString(ConnectionStringName);
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException(
                $"Connection string '{ConnectionStringName}' is not configured. " +
                $"Set the environment variable ConnectionStrings__{ConnectionStringName} (see .env.example).");
        }

        services.AddNpgsql<DirectoryDbContext>(connectionString, options => options.EnableRetryOnFailure().CommandTimeout(60));
        services.AddScoped<IModuleDatabaseMigrator, DirectoryDatabaseMigrator>();

        // The one way to create an entry or a version (PUB-01); the write paths of step 6 call it.
        services.AddScoped<PublishedEntryFactory>();

        // The one resolver of product identities for every path (PUB-07); its 🔧 settings stop the start when unusable.
        services.AddSingleton(ProductIdentitySettings.From(configuration));
        services.AddScoped<ProductIdentityResolver>();
        // What the Workspace may read of a product: „Merken“ and the link of a candidate (R-CAN-01, R-CAN-02; S8-21a).
        services.AddScoped<IDirectoryProducts, DirectoryProducts>();

        // Flow B: the Workspace publishes a candidate through this gateway (PUB-15; S8-10).
        services.AddScoped<IPublicationGateway, PublicationService>();

        // Flow D: the experience report of a signed-in user, without a workspace (PUB-03, PUB-16; S8-13);
        // its 🔧 consent-text version stops the start when unusable.
        services.AddSingleton(ContributionSettings.From(configuration));
        services.AddScoped<ContributionService>();
        // The product request of Flow D (S52, PUB-03; S8-13b); its 🔧 review time stops the start when unusable.
        services.AddSingleton(ProductRequestSettings.From(configuration));

        // S81: the PlatformAdmin's list of product requests with accept and reject (R-ADM-02; S8-22a).
        services.AddScoped<ProductRequestAdministration>();
        // S81: merging a duplicate product into its target (R-ADM-02, PUB-07; S8-22b).
        services.AddScoped<ProductMergeAdministration>();

        // Flow E: the test result of a vendor or an auditor, without an organisation or a project (PUB-04, PUB-08; S8-17).
        services.AddSingleton(VendorPublicationSettings.From(configuration));
        services.AddScoped<VendorPublicationService>();

        // What the Workspace may know about the entries of its candidates (R-PUB-09, WSP-04; S8-10b).
        services.AddScoped<ICandidateEntries, CandidateEntries>();
        // The withdrawal of an entry of any kind, with the content purge of a report (MOD-04, PRV-10; S8-11).
        services.AddScoped<EntryWithdrawal>();
        // The designated API of the moderation: reads and state transitions of an entry, nothing else (ARC-04, MOD-01; S9-12).
        services.AddScoped<IEntryModeration, EntryModeration>();
        // „Meine Beiträge“ S53 (S8-18a): the caller's contributions across its profiles.
        services.AddScoped<MyContributionList>();

        // The directory's parts of the account deletion and of the personal data export (R-AUTH-09, R-AUTH-10; S8-24).
        services.AddScoped<IContributorDataDeletion, ContributorDataDeletion>();
        services.AddScoped<IContributionDataExport, ContributionDataExport>();

        // The public product search (S40, DIR-01, DIR-02).
        services.AddScoped<DirectorySearch>();

        // The product page with its statements (S41; SIG-01 – SIG-07, PUB-14); its 🔧 staleness threshold stops the start when unusable.
        services.AddSingleton(DirectoryEntrySettings.From(configuration));
        services.AddScoped<ProductPage>();
        // The criteria list of a comparison, read through the caller's organisation filter (TEN-03).
        services.AddScoped<ComparisonLoader>();
        return services;
    }

    /// <summary>
    /// Maps the directory endpoints (ARCHITECTURE §7.2) as minimal APIs below <c>/directory</c> — and
    /// the administration of the product identities below <c>/admin</c> — of the host's versioned
    /// group <c>/api/v{version}</c>. Map it before the Swagger set-up.
    /// </summary>
    public static IEndpointRouteBuilder MapDirectoryEndpoints(this IEndpointRouteBuilder routes)
    {
        ArgumentNullException.ThrowIfNull(routes);
        var directory = routes.MapGroup("/directory").WithTags("Directory");
        DirectorySearchEndpoint.Map(directory);
        // Signed in, not public: the literal segment wins over the product page's {id:guid}.
        IdentityMatchesEndpoint.Map(directory);
        ProductPageEndpoints.Map(directory);
        // Signed in: the identity of a stored product, also of one without an entry (S51; S8-22a).
        ProductIdentityEndpoint.Map(directory);
        ContributionEndpoint.Map(directory);
        ContributionCriteriaEndpoint.Map(directory);
        ProductRequestEndpoint.Map(directory);
        VendorPublicationEndpoints.Map(directory);
        WithdrawalEndpoint.Map(directory);
        MyContributionsEndpoint.Map(directory);

        // The platform's administration (ARCHITECTURE §7.2, SPEC R-ADM-02): PlatformAdmin only (TEN-06).
        var admin = routes.MapGroup("/admin").WithTags("Administration").RequireAuthorization(IdentityAccessPolicies.PlatformAdmin);
        ProductRequestAdminEndpoints.Map(admin);
        ProductMergeEndpoint.Map(admin);
        return routes;
    }

    /// <summary>
    /// The test directory of the development and E2E stacks (TESTING §6.3; S7-24): publishes the
    /// invented products and entries of both channels and all three origins on the catalog release
    /// <paramref name="releaseVersion"/>, under the four contributor profiles the IdentityAccess
    /// module seeded — through the identity resolver and <see cref="PublishedEntryFactory"/> only.
    /// A second start stores nothing again; a release that is not stored seeds nothing. The host
    /// calls it only in <c>Development</c> and <c>E2E</c>, after the test release is seeded
    /// (SEC-06); nothing here checks the environment. Returns how many versions ended in each
    /// outcome: on a second start every one is <see cref="PublicationOutcome.Replayed"/>.
    /// </summary>
    public static async Task<IReadOnlyDictionary<PublicationOutcome, int>> SeedTestEntriesAsync(
        IServiceProvider services,
        string releaseVersion,
        (Guid Institution, Guid Individual, Guid Vendor, Guid Auditor) profiles,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(services);
        await using var scope = services.CreateAsyncScope();
        return await ActivatorUtilities.CreateInstance<TestDirectorySeeder>(scope.ServiceProvider).SeedAsync(
            releaseVersion,
            new Dictionary<TestPublisher, Guid>
            {
                [TestPublisher.Institution] = profiles.Institution,
                [TestPublisher.Individual] = profiles.Individual,
                [TestPublisher.Vendor] = profiles.Vendor,
                [TestPublisher.Auditor] = profiles.Auditor,
            },
            cancellationToken);
    }
}
