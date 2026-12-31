// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using ProcureAccess.Modules.IdentityAccess.Contracts.Accounts;
using ProcureAccess.Modules.Moderation.Cases;
using ProcureAccess.Modules.Moderation.Decisions;
using ProcureAccess.Modules.Moderation.Persistence;
using ProcureAccess.Modules.Moderation.Reports;
using ProcureAccess.Modules.Platform.Contracts.Persistence;

namespace ProcureAccess.Modules.Moderation;

/// <summary>
/// Registration of the Moderation module (ARCHITECTURE §4.3): content reports, counter-statements
/// and the moderation audit log. Since S9-12 it owns its tables (<see cref="ModerationDbContext"/>,
/// schema <c>moderation</c>) and has the report of an entry
/// (<c>POST /api/v1/directory/entries/{id}/reports</c>), the e-mail for a new case and the
/// moderator's queue (<c>GET /api/v1/moderation/cases</c>); since S9-13a the case of an entry
/// (<c>GET /api/v1/moderation/entries/{id}</c>), the moderator's actions
/// (<c>POST /api/v1/moderation/entries/{id}/actions</c>) with the append-only log and the e-mails
/// of a decision. It reaches an entry only through
/// <c>IEntryModeration</c> of the Directory's contracts (ARC-04).
/// </summary>
public static class ModerationModule
{
    private const string ConnectionStringName = "ProcureAccess";

    /// <summary>Registers the services of the Moderation module. Called once from <c>Program.cs</c>, after the Directory module.</summary>
    public static IServiceCollection AddModerationModule(this IServiceCollection services, IConfiguration configuration)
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

        services.AddNpgsql<ModerationDbContext>(connectionString, options => options.EnableRetryOnFailure().CommandTimeout(60));
        services.AddScoped<IModuleDatabaseMigrator, ModerationDatabaseMigrator>();

        // The 🔧 address that learns of a new case (R-MOD-05); a value that is no address stops the start.
        services.AddSingleton(ModerationSettings.From(configuration));
        services.AddScoped<NewCaseNotifier>();
        // The report of an entry with its state transition in one transaction (MOD-01, MOD-06; R-MOD-03).
        services.AddScoped<ContentReports>();
        // The moderator's queue S82 (R-MOD-07).
        services.AddScoped<ModerationCases>();
        // The case S83 (R-MOD-08) and the moderator's actions with the log and the e-mails (R-MOD-09, R-MOD-13, R-MOD-14).
        services.AddScoped<ModerationCase>();
        services.AddScoped<DecisionNotifier>();
        services.AddScoped<ModerationDecisions>();
        return services;
    }

    /// <summary>
    /// Maps the moderation endpoints (ARCHITECTURE §7.2, SPEC §8.33, §8.34) as minimal APIs of the
    /// host's versioned group <c>/api/v{version}</c>: the report below <c>/directory</c>, where the
    /// reported entry lives, and the moderator's endpoints below <c>/moderation</c>. Map it before
    /// the Swagger set-up.
    /// </summary>
    public static IEndpointRouteBuilder MapModerationEndpoints(this IEndpointRouteBuilder routes)
    {
        ArgumentNullException.ThrowIfNull(routes);
        ReportEndpoint.Map(routes.MapGroup("/directory").WithTags("Directory"));

        // Moderator only (TEN-06; SPEC R-MOD-06): a policy of its own, which PlatformAdmin does not meet.
        var moderation = routes.MapGroup("/moderation").WithTags("Moderation").RequireAuthorization(IdentityAccessPolicies.ModerationReview);
        CasesEndpoint.Map(moderation);
        CaseEndpoint.Map(moderation);
        DecisionEndpoint.Map(moderation);
        return routes;
    }
}
