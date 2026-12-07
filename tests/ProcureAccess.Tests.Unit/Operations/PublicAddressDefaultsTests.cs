// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

using System.Text.RegularExpressions;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting.Internal;
using ProcureAccess.Modules.IdentityAccess.Auth;
using ProcureAccess.Modules.Platform.Email;
using Shouldly;
using Xunit;

namespace ProcureAccess.Tests.Unit.Operations;

/// <summary>
/// The public-address settings of a deployment (S7-09, #447; owner decision O-S7-5) have their
/// default in three places that must not drift apart: <c>appsettings.json</c>, the
/// <c>${VAR:-default}</c> of <c>docker-compose.yml</c>, and — for the two the API refuses outside
/// Development and E2E — the constant the start-up check compares with. If they differed, a
/// deployment that sets no variable would start with a default the check does not know. The SMTP
/// relay's host and port follow the same rule since S8-02, and the <c>watch</c> service reads the
/// same two variables with the same defaults, so the relay is named once. Since S8-04 (#506) the
/// API refuses the two defaults in <c>E2E</c> too, and the E2E stack starts through that refusal with
/// addresses of its own.
/// </summary>
public partial class PublicAddressDefaultsTests
{
    [Theory]
    [InlineData("App:BaseUrl", "App__BaseUrl", "APP_BASE_URL")]
    [InlineData("Email:From", "Email__From", "EMAIL_FROM")]
    [InlineData("Email:DisplayName", "Email__DisplayName", "EMAIL_DISPLAY_NAME")]
    [InlineData("Export:ToolUrl", "Export__ToolUrl", "EXPORT_TOOL_URL")]
    [InlineData("ProblemTypes:BaseUri", "ProblemTypes__BaseUri", "PROBLEM_TYPES_BASE_URI")]
    [InlineData("Email:Smtp:Host", "Email__Smtp__Host", "SMTP_HOST")]
    [InlineData("Email:Smtp:Port", "Email__Smtp__Port", "SMTP_PORT")]
    public void Compose_PassesTheSettingWithTheDefaultOfAppSettings(string setting, string environmentKey, string variable)
    {
        var line = ComposeLineOf(environmentKey);

        line.Groups["variable"].Value.ShouldBe(variable);
        line.Groups["default"].Value.ShouldBe(AppSettings()[setting]);
        File.ReadAllText(Path.Combine(RepositoryRoot(), ".env.example")).ShouldContain(variable + "=");
    }

    [Theory]
    [InlineData("Email__Smtp__Host", "SMTP_HOST")]
    [InlineData("Email__Smtp__Port", "SMTP_PORT")]
    public void Compose_WatchService_ReadsTheRelayOfTheApiWithItsDefault(string apiKey, string watchKey)
    {
        var api = ComposeLineOf(apiKey);
        var watch = ComposeLineOf(watchKey);

        watch.Groups["variable"].Value.ShouldBe(api.Groups["variable"].Value);
        watch.Groups["default"].Value.ShouldBe(api.Groups["default"].Value);
    }

    [Fact]
    public void StartupChecks_CompareWithTheDefaultsOfAppSettings()
    {
        AppSettings()[ClientLinks.BaseUrlSetting].ShouldBe(ClientLinks.DefaultBaseUrl);
        AppSettings()["Email:From"].ShouldBe(EmailSettings.DefaultSenderAddress);
    }

    /// <summary>
    /// The E2E stack runs in its own environment, not in the <c>Development</c> of <c>.env</c>, and
    /// its address of the client and its sender pass the start-up checks there (S8-04, #506), so the
    /// stack exercises the refusal of the defaults (S7-09) instead of being exempt from it.
    /// </summary>
    [Fact]
    public void E2EStack_RunsInE2EWithPublicAddressesOfItsOwn()
    {
        var e2e = File.ReadAllText(Path.Combine(RepositoryRoot(), "docker-compose.e2e.yml"));
        var environment = new HostingEnvironment { EnvironmentName = EmailSettings.E2EEnvironmentName };
        var settings = new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?>
        {
            [ClientLinks.BaseUrlSetting] = PlainValueOf(e2e, "App__BaseUrl"),
            ["Email:From"] = PlainValueOf(e2e, "Email__From"),
            ["Email:Smtp:Host"] = PlainValueOf(e2e, "Email__Smtp__Host"),
            ["Email:Smtp:Port"] = PlainValueOf(e2e, "Email__Smtp__Port"),
            ["Email:Smtp:Security"] = PlainValueOf(e2e, "Email__Smtp__Security"),
            ["Email:Smtp:Timeout"] = AppSettings()["Email:Smtp:Timeout"],
        }).Build();

        PlainValueOf(e2e, "ASPNETCORE_ENVIRONMENT").ShouldBe(EmailSettings.E2EEnvironmentName);
        settings[ClientLinks.BaseUrlSetting].ShouldNotBe(ClientLinks.DefaultBaseUrl);
        settings["Email:From"].ShouldNotBe(EmailSettings.DefaultSenderAddress);
        Should.NotThrow(() => ClientLinks.EnsureDeploymentAddress(settings, environment));
        Should.NotThrow(() => EmailSettings.From(settings, environment));
    }

    /// <summary>The one plain entry <c>Key: value</c> (or <c>Key: "value"</c>) <paramref name="key"/> of <paramref name="compose"/>.</summary>
    private static string PlainValueOf(string compose, string key)
    {
        var lines = PlainLine().Matches(compose).Where(match => match.Groups["key"].Value == key).ToList();
        lines.Count.ShouldBe(1, $"docker-compose.e2e.yml should set {key} exactly once");
        return lines[0].Groups["value"].Value;
    }

    [GeneratedRegex(@"^\s+(?<key>[A-Za-z_]+): ""?(?<value>[^""\s]*)""?\s*$", RegexOptions.Multiline)]
    private static partial Regex PlainLine();

    /// <summary>The one entry <paramref name="key"/> of a service's <c>environment</c> in <c>docker-compose.yml</c>.</summary>
    private static Match ComposeLineOf(string key)
    {
        var lines = ComposeLine().Matches(File.ReadAllText(Path.Combine(RepositoryRoot(), "docker-compose.yml")))
            .Where(match => match.Groups["key"].Value == key)
            .ToList();
        lines.Count.ShouldBe(1, $"docker-compose.yml should pass {key} exactly once");
        return lines[0];
    }

    /// <summary>An entry of a service's <c>environment</c>: <c>Key: ${VARIABLE:-default}</c>.</summary>
    [GeneratedRegex(@"^\s+(?<key>[A-Za-z_]+): \$\{(?<variable>[A-Z_]+):-(?<default>[^}]*)\}\s*$", RegexOptions.Multiline)]
    private static partial Regex ComposeLine();

    /// <summary>The API's <c>appsettings.json</c>, copied to the test output.</summary>
    private static IConfigurationRoot AppSettings() =>
        new ConfigurationBuilder()
            .AddJsonFile(Path.Combine(AppContext.BaseDirectory, "appsettings.json"), optional: false)
            .Build();

    private static string RepositoryRoot()
    {
        for (var folder = new DirectoryInfo(AppContext.BaseDirectory); folder is not null; folder = folder.Parent)
        {
            if (File.Exists(Path.Combine(folder.FullName, "ProcureAccess.sln")))
            {
                return folder.FullName;
            }
        }

        throw new InvalidOperationException($"No ProcureAccess.sln above {AppContext.BaseDirectory}.");
    }
}
