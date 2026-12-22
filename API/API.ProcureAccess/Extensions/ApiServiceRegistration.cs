// SPDX-FileCopyrightText: 2025-2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

using System.Text.Json;
using System.Text.Json.Serialization;

namespace API.ProcureAccess.Extensions;

/// <summary>
/// Everything the API registers in its service container, in one call. <c>Program.cs</c> calls it
/// and nothing else registers a service, so the unit test <c>ServiceProviderValidationTests</c>
/// builds the same container with <c>ValidateScopes</c> and <c>ValidateOnBuild</c> and fails for a
/// scoped service a singleton holds or a service nobody registered (#589, S9-02). A registration
/// added in <c>Program.cs</c> instead would escape that test.
/// </summary>
public static class ApiServiceRegistration
{
    public static IServiceCollection AddProcureAccessApi(
        this IServiceCollection services, IConfiguration configuration, IHostEnvironment environment)
    {
        services.AddControllers()
                .AddJsonOptions(x =>
                {
                    x.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
                    x.JsonSerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
                });
        services.AddSwaggerExplorer(configuration)
                .AddProcureAccessApiVersionConfiguration(new ApiVersion(1, 0))
                .AddPostgreSQLConnection(configuration)
                .AddHttpContextAccessor()
                .AddIdentityAuth()
                .AddRepositories()
                .AddDataServices()
                .AddLocalization(options => options.ResourcesPath = "Resources");

        // Module projects (ARCHITECTURE §4.3). Platform holds time, logging with retention, usage events,
        // the health checks (S2-07) and Problem Details (S2-10); IdentityAccess the Data Protection key
        // store (S3-24), the session and, since S6-10, the users with ASP.NET Core Identity; Catalog its
        // database context (S3-12), Workspace the procurement projects (S6-11). E-mail (S5-11) is registered only here, not in
        // the command hosts, which send none. The others register nothing yet: the legacy
        // code in API, DAL, MODELS and SERVICES moves into them with the migration step that replaces it
        // (S2-06, owner decision O-S2-1).
        services.AddPlatformModule(configuration)
                .AddPlatformEmail(configuration, environment)
                .AddIdentityAccessModule(configuration, environment)
                .AddCatalogModule(configuration)
                .AddConfiguratorModule(configuration)
                .AddExportModule(configuration)
                .AddDirectoryModule(configuration)
                .AddWorkspaceModule(configuration)
                .AddModerationModule(configuration);

        // The movable clock of the E2E stack, only in Development and E2E when the stack switches it on
        // (S5-30; TESTING §3.3); after the modules, so it replaces Platform's TimeProvider
        services.AddTestClockIfAllowed(configuration, environment);

        // Legacy logging wrapper of the legacy controllers; Serilog itself is set up by the Platform module
        services.RegisterLoggingInterfaces();

        // Configure localization
        services.Configure<RequestLocalizationOptions>(options =>
        {
            var supportedCultures = new[] { "en", "de" };

            options.SetDefaultCulture("de")
                .AddSupportedCultures(supportedCultures)
                .AddSupportedUICultures(supportedCultures);
        });

        return services;
    }
}
