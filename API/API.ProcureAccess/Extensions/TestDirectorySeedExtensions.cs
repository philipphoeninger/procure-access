// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

namespace API.ProcureAccess.Extensions;

/// <summary>
/// Directory part of the E2E seeder (TESTING §6.3; S7-24): invented products with published entries
/// of both channels and all three origins, so S40 has results to search, filter, sort and page. It
/// runs with the test catalog release and on it (decision S7-24 4 (a)): only in <c>Development</c>
/// and <c>E2E</c>, whatever the configuration says (SEC-06), and only when
/// <see cref="TestCatalogSeedExtensions.PathKey"/> and <see cref="TestCatalogSeedExtensions.VersionKey"/>
/// are set — the dev and E2E compose overrides and <c>dotnet run</c> in Development set them, Staging
/// and Production have neither. The IdentityAccess module creates the four contributor profiles
/// below, linked to no user (decision 3 (a)); the Directory module publishes through the factory
/// (<c>DirectoryModule.SeedTestEntriesAsync</c>). This class decides whether it runs and names the
/// profiles.
/// </summary>
public static class TestDirectorySeedExtensions
{
    /// <summary>The institution profile of the seeded workspace publications (Flow B, Kanal 2).</summary>
    public const string InstitutionProfileName = "Fiktive Stadtverwaltung Beispielstadt";

    /// <summary>The individual profile of the seeded experience reports (Flow D, Kanal 2).</summary>
    public const string IndividualProfileName = "Fiktive Testperson Muster";

    /// <summary>The vendor profile of seeded vendor publications (Flow E, Kanal 1).</summary>
    public const string VendorProfileName = "Fiktive Anbieterseite Beispiel";

    /// <summary>The auditor profile of seeded vendor publications (Flow E, Kanal 1).</summary>
    public const string AuditorProfileName = "Fiktive Prüfstelle Muster";

    /// <summary>True only in <c>Development</c> and <c>E2E</c>, like the test catalog release.</summary>
    public static bool IsTestDirectorySeedAllowed(IHostEnvironment environment) =>
        TestCatalogSeedExtensions.IsTestCatalogSeedAllowed(environment);

    public static async Task SeedTestDirectoryIfAllowedAsync(this WebApplication app)
    {
        var path = app.Configuration[TestCatalogSeedExtensions.PathKey];
        var version = app.Configuration[TestCatalogSeedExtensions.VersionKey];
        if (string.IsNullOrWhiteSpace(path) || string.IsNullOrWhiteSpace(version))
        {
            return;
        }

        if (!IsTestDirectorySeedAllowed(app.Environment))
        {
            app.Logger.LogWarning(
                "A test catalog release is configured, but the environment is {EnvironmentName}: no test directory is seeded",
                app.Environment.EnvironmentName);
            return;
        }

        var profiles = await IdentityAccessModule.SeedTestContributorProfilesAsync(
            app.Services, InstitutionProfileName, IndividualProfileName, VendorProfileName, AuditorProfileName);
        await DirectoryModule.SeedTestEntriesAsync(app.Services, version, profiles);
    }
}
