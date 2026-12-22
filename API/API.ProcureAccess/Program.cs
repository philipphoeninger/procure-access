// SPDX-FileCopyrightText: 2025-2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

[assembly: ApiController]

// `catalog import <version>` and `catalog activate <version>` run the catalog command and exit instead of starting the API (S3-16, S3-17).
if (CatalogModule.IsCommand(args))
{
    return await CatalogCommandHost.RunAsync(args);
}

// `roles list|grant|revoke …` grants and revokes platform roles and exits (SPEC R-ADM-03, S4-25).
if (IdentityAccessModule.IsRolesCommand(args))
{
    return await RoleCommandHost.RunAsync(args);
}

var builder = WebApplication.CreateBuilder(args);

// Every service of the API in one call, so a unit test can build the same container with scope
// validation (#589, S9-02)
builder.Services.AddProcureAccessApi(builder.Configuration, builder.Environment);

Console.WriteLine($"Environment: {builder.Environment.EnvironmentName}");

var app = builder.Build();

// Every error between Build() and Run() stops the API. It is logged, and disposing the app flushes
// the batched PostgreSQL log sink before the process ends (app.Run() disposes the app itself).
try
{
    // Automatically apply migrations: the API must not serve requests against a schema that does
    // not match the model. The legacy context first (it creates the database if missing), then the
    // module contexts in registration order (ADR-014).
    using (var scope = app.Services.CreateScope())
    {
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDBContext>();
        app.Logger.LogInformation("Applying pending migrations...");
        db.Database.Migrate(); // creates DB if missing
        foreach (var migrator in scope.ServiceProvider.GetServices<IModuleDatabaseMigrator>())
        {
            app.Logger.LogInformation("Applying pending migrations of module {Module}...", migrator.ModuleName);
            await migrator.MigrateAsync(CancellationToken.None);
        }
        app.Logger.LogInformation("Migrations applied successfully!");
    }

    // The log table exists now: the PostgreSQL sink writes what it held since the start (#437)
    app.StartDatabaseLogSink();

    // Sample data only in Development, whatever the configuration says (SEC-06)
    await app.RebuildDatabaseIfAllowedAsync();

    // Test catalog release (T.1) only in Development and E2E, when the stack mounts it (S4-08, O-S4-3)
    await app.SeedTestCatalogIfAllowedAsync();

    // Test directory on that release (S7-24): invented products and entries through the factory,
    // only in Development and E2E, with the test catalog release
    await app.SeedTestDirectoryIfAllowedAsync();

    // E2E users with known test credentials, only in Development and E2E, when the E2E stack sets
    // their password (S5-14)
    await app.SeedTestUsersIfAllowedAsync();

    // The E2E stack's clock offset of the request (S5-30), before anything reads the time
    app.UseTestClockIfRegistered();

    // First in the pipeline: errors of every later middleware become Problem Details (S2-10)
    app.UsePlatformMiddleware();

    // Endpoints. WebApplication runs routing first and the endpoints last, so mapping them here
    // does not change the middleware order; it must come before the Swagger set-up, which lists the
    // API versions of the endpoints mapped so far (#176).
    app.MapControllers();
    app.MapGroup("/api")
       .MapIdentityAccessLegacyEndpoints();
    app.MapPlatformEndpoints();

    // Module endpoints under /api/v1 (ARCHITECTURE §7.1; owner, S3-19: only the new endpoints are
    // versioned, the legacy controllers stay at /api/<controller>, #153).
    app.NewVersionedApi()
       .MapGroup("/api/v{version:apiVersion}")
       .HasApiVersion(1, 0)
       .MapPlatformApiEndpoints()
       .MapCatalogEndpoints()
       .MapConfiguratorEndpoints()
       .MapExportEndpoints()
       .MapWorkspaceEndpoints()
       .MapDirectoryEndpoints()
       .MapModerationEndpoints()
       .MapIdentityAccessEndpoints();

    app.ConfigureSwaggerExplorer();

    //app.UseHttpsRedirection();
    app.UseRequestLocalization();

    app.AddIdentityAuthMiddlewares();

    // Rate limits of SPEC §7.3 (S4-21a): after authentication, so a 429 knows the caller
    app.UsePlatformRateLimiting();

    // Antiforgery on every state-changing request (S5-07, SEC-02): last, so a forged request still
    // counts against its rate limit and an anonymous one to a protected endpoint stays a 401
    app.UseIdentityAccessAntiforgery();
}
catch (Exception ex)
{
    // Also when the migrations failed: the entry reaches the log table if it exists
    app.StartDatabaseLogSink();
    app.Logger.LogCritical(ex, Program.StartupFailedMessage);
    await app.DisposeAsync();
    throw;
}

app.Run();
return 0;

public partial class Program
{
    /// <summary>Message template of the log entry written when the startup fails.</summary>
    public const string StartupFailedMessage = "The API failed to start and stops.";
}
