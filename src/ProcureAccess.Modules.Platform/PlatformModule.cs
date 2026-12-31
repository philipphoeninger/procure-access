// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using ProcureAccess.Modules.Platform.Analytics;
using ProcureAccess.Modules.Platform.Caching;
using ProcureAccess.Modules.Platform.Concurrency;
using ProcureAccess.Modules.Platform.Contracts.Persistence;
using ProcureAccess.Modules.Platform.Contracts.Sharing;
using ProcureAccess.Modules.Platform.Email;
using ProcureAccess.Modules.Platform.Errors;
using ProcureAccess.Modules.Platform.Health;
using ProcureAccess.Modules.Platform.Logging;
using ProcureAccess.Modules.Platform.Persistence;
using ProcureAccess.Modules.Platform.RateLimiting;
using ProcureAccess.Modules.Platform.Settings;
using ProcureAccess.Modules.Platform.Sharing;
using ProcureAccess.Modules.Platform.Time;

namespace ProcureAccess.Modules.Platform;

/// <summary>
/// Registration of the Platform module (ARCHITECTURE §4.3): the technical services every module
/// may use through <c>Platform.Contracts</c>. Since S2-07 it holds the platform code built ahead
/// in sprint 01: time (since S7-16 with the one time zone <c>AppTimeZone</c>), logging with
/// retention, usage events and the health endpoints, with their own database context (ADR-014);
/// since S2-10 Problem Details for every error response; since
/// S4-21a the client address behind the proxies and rate limiting; since S5-11 e-mail sending
/// (<see cref="AddPlatformEmail"/>); since S5-23 share links (<c>IShareLinks</c>, the anonymous read).
/// File storage, i18n and caching follow with their steps.
/// </summary>
/// <remarks>
/// Its context binds the organisation filter of the share links to <c>IOrganizationContext</c>,
/// which the IdentityAccess module registers; a host without that module registers
/// <c>FixedOrganizationContext.None</c> itself (the <c>catalog</c> command host).
/// </remarks>
public static class PlatformModule
{
    /// <summary>Name of the connection string of the application database.</summary>
    private const string ConnectionStringName = "ProcureAccess";

    /// <summary>
    /// Registers the services of the Platform module. Called once from <c>Program.cs</c>, before
    /// the other modules. Replaces the default logging providers with Serilog.
    /// </summary>
    public static IServiceCollection AddPlatformModule(this IServiceCollection services, IConfiguration configuration)
    {
        // The application reads time only through TimeProvider (CLAUDE.md §7); tests replace it
        // with FakeTimeProvider.
        services.AddSingleton(TimeProvider.System);

        // The one time zone of every calendar day (🔧 App:TimeZone, O-S7-9): read here, so a missing
        // or unknown zone, or a replaced setting still set, stops the start.
        services.AddSingleton(AppTimeZoneSetting.From(configuration));

        // The advice address and the external product directories the client links to (🔧, SPEC §8.39):
        // read here, so a wrong address stops the start.
        services.AddSingleton(ExternalLinkSettings.From(configuration));

        // Console + PostgreSQL sink in the logging schema (ARCHITECTURE §9.5)
        services.AddPlatformLogging(configuration);

        // Set via the environment variable ConnectionStrings__ProcureAccess (see .env.example).
        var connectionString = configuration.GetConnectionString(ConnectionStringName);
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException(
                $"Connection string '{ConnectionStringName}' is not configured. " +
                $"Set the environment variable ConnectionStrings__{ConnectionStringName} (see .env.example).");
        }

        services.AddNpgsql<PlatformDbContext>(connectionString, options =>
        {
            options.EnableRetryOnFailure().CommandTimeout(60);
        });
        services.AddScoped<IModuleDatabaseMigrator, PlatformDatabaseMigrator>();

        // Log retention in the logging schema (OPS-02)
        services.AddLogRetention();

        // Usage events in the analytics schema, date only (ARCHITECTURE §5.7): queued on the
        // request path, stored by a background service without retrying inserts (#115).
        services.AddUsageEvents(connectionString);

        // /health/live and /health/ready (ARCHITECTURE §9.5); the ready check is limited (#112)
        services.AddPlatformHealthChecks(configuration);

        // Client IP from the trusted proxies and the rate limits of SPEC §7.3 (ARCHITECTURE §9.2)
        services.AddClientAddress(configuration);
        services.AddPlatformRateLimiting(configuration);

        // Errors as RFC 9457 Problem Details with the problem types of SPEC §8.6 (API-01)
        services.AddPlatformProblemDetails(configuration);

        // Share links (ARCHITECTURE §5.3, C59): read once here, so an impossible 🔧 maximum stops
        // the start (SPEC SD15, SD23); their days are days of App:TimeZone. The providers come
        // from the modules that own the shared resources.
        services.AddSingleton(ShareLinkSettings.From(configuration));
        services.AddScoped<ShareLinkService>();
        services.AddScoped<IShareLinks>(provider => provider.GetRequiredService<ShareLinkService>());

        // The ETags of shared resources with the 🔧 epoch (API-03, API-04; S6-20).
        services.AddSingleton(ConcurrencySettings.EntityTagsFrom(configuration));

        return services;
    }

    /// <summary>
    /// Registers <c>IEmailSender</c> (ARCHITECTURE C71, SPEC §7.6): MailKit over SMTP with TLS, settings
    /// from <c>Email:*</c>. Only the web host calls it — the <c>catalog</c> and <c>roles</c> command
    /// hosts send no e-mail and need no SMTP settings. Outside Development and E2E the start fails
    /// without credentials or with an unencrypted connection (owner decision S5-11 4a).
    /// </summary>
    public static IServiceCollection AddPlatformEmail(this IServiceCollection services, IConfiguration configuration, IHostEnvironment environment) =>
        services.AddEmailSender(configuration, environment);

    /// <summary>
    /// Lets the PostgreSQL log sink write (#437): until now it held its events in memory, because
    /// the table it writes to does not exist before the migrations. Call it once the database is
    /// migrated — the API after its migrations, a command host after its build — and before the
    /// entry of a failed start, so that entry reaches the table if it exists. Calling it again
    /// changes nothing.
    /// </summary>
    public static IHost StartDatabaseLogSink(this IHost host)
    {
        ArgumentNullException.ThrowIfNull(host);
        host.Services.GetService<DatabaseLogGate>()?.Open();
        return host;
    }

    /// <summary>
    /// Adds the middleware of the Platform module: <c>Cache-Control: no-store</c> on every answer
    /// below <c>/api/v1</c> without a header of its own (TEN-04, S5-22), the client address from
    /// the trusted proxies, then Problem Details for unhandled exceptions and for error responses
    /// without a body. Call it first, before any other middleware of the pipeline.
    /// </summary>
    public static IApplicationBuilder UsePlatformMiddleware(this IApplicationBuilder app) =>
        app.UseNoStoreDefault()
           .UseClientAddress()
           .UsePlatformProblemDetails();

    /// <summary>
    /// Adds the rate limiter (SPEC §7.3). Call it after CORS, so a 429 carries the CORS headers a
    /// browser on another origin needs to read it, and after authentication.
    /// </summary>
    public static IApplicationBuilder UsePlatformRateLimiting(this IApplicationBuilder app) =>
        app.UseRateLimiter();

    /// <summary>Maps the endpoints of the Platform module at the root: <c>/health/live</c> and <c>/health/ready</c>.</summary>
    public static IEndpointRouteBuilder MapPlatformEndpoints(this IEndpointRouteBuilder endpoints) =>
        endpoints.MapPlatformHealthChecks();

    /// <summary>
    /// Maps the API endpoints of the Platform module on <paramref name="routes"/>, the host's
    /// versioned group <c>/api/v{version}</c>: the anonymous read of a share link,
    /// <c>/shared/{token}</c> (S5-23), and the application's settings, <c>/settings</c> (its time
    /// zone, S8-07). Map it before the Swagger set-up (#176).
    /// </summary>
    public static IEndpointRouteBuilder MapPlatformApiEndpoints(this IEndpointRouteBuilder routes) =>
        AppSettingsEndpoint.Map(SharedEndpoints.Map(routes));
}
