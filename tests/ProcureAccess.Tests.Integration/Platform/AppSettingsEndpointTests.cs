// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.Extensions.Hosting;
using ProcureAccess.Modules.Platform.Contracts.Time;
using ProcureAccess.Modules.Platform.Settings;
using ProcureAccess.Tests.Integration.Infrastructure;
using Shouldly;
using Xunit;

namespace ProcureAccess.Tests.Integration.Platform;

/// <summary>
/// <c>GET /api/v1/settings</c> (SPEC §8.17; S8-07, TD-108): the 🔧 <c>App:TimeZone</c> the client
/// shows the days of the server in — open to everyone and, anonymous, cacheable for an hour. Signed
/// in, the answer is not stored (<c>CookieSessionTests</c>). Since S9-20 also the advice address and the
/// external product directories (SPEC §8.39); their rules are in <c>ExternalLinkSettingsTests</c>.
/// </summary>
public sealed class AppSettingsEndpointTests(ApiFixture api) : IntegrationTest(api)
{
    private const string Path = "/api/v1/settings";

    [Fact(DisplayName = "INV:TEN-04 " + nameof(Settings_Anonymous_AnswersTheTimeZoneOfAppSettingsCacheableForAnHour))]
    [Trait("Invariant", "TEN-04")]
    public async Task Settings_Anonymous_AnswersTheTimeZoneOfAppSettingsCacheableForAnHour()
    {
        using var client = CreateClient();

        using var response = await client.GetAsync(Path, Cancellation);

        response.StatusCode.ShouldBe(HttpStatusCode.OK);
        response.Headers.CacheControl.ShouldNotBeNull().ShouldSatisfyAllConditions(
            c => c.Public.ShouldBeTrue(),
            c => c.MaxAge.ShouldBe(TimeSpan.FromHours(1)),
            c => c.MustRevalidate.ShouldBeTrue(),
            c => c.NoStore.ShouldBeFalse());
        var settings = await response.Content.ReadFromJsonAsync<AppSettingsResponse>(Cancellation);
        settings.ShouldNotBeNull().ShouldSatisfyAllConditions(
            s => s.TimeZone.ShouldBe("Europe/Berlin"),
            s => s.AdviceUrl.ShouldBeNull("not decided yet (O-44): the note stays hidden"),
            s => s.ExternalDirectories.ShouldBeEmpty("not decided yet (O-43): the menu item stays hidden"));
    }

    [Fact]
    public async Task Settings_AnotherConfiguredZone_AnswersThatZone()
    {
        await using var factory = new ProcureAccessApiFactory(
            Api.ConnectionStringForNewDatabase(),
            Clock,
            Environments.Development,
            new Dictionary<string, string?> { [AppTimeZone.Setting] = "America/Los_Angeles" });
        using var client = factory.CreateDefaultClient(BaseAddress);

        using var response = await client.GetAsync(Path, Cancellation);

        response.StatusCode.ShouldBe(HttpStatusCode.OK);
        (await response.Content.ReadFromJsonAsync<AppSettingsResponse>(Cancellation))
            .ShouldNotBeNull().TimeZone.ShouldBe("America/Los_Angeles");
    }

    [Fact]
    public async Task Settings_ConfiguredAdviceAndDirectories_AnswersThemInTheirOrder()
    {
        await using var factory = new ProcureAccessApiFactory(
            Api.ConnectionStringForNewDatabase(),
            Clock,
            Environments.Development,
            new Dictionary<string, string?>
            {
                ["Contact:Advice"] = "https://beratung.example/kontakt",
                ["ExternalDirectories:0:Name"] = "Verzeichnis B",
                ["ExternalDirectories:0:Url"] = "https://b.example/",
                ["ExternalDirectories:0:Description"] = "Ein Beispiel.",
                ["ExternalDirectories:1:Name"] = "Verzeichnis A",
                ["ExternalDirectories:1:Url"] = "https://a.example/",
            });
        using var client = factory.CreateDefaultClient(BaseAddress);

        using var response = await client.GetAsync(Path, Cancellation);

        // The member names of SPEC §8.39, which the client reads
        var body = await response.Content.ReadFromJsonAsync<JsonElement>(Cancellation);
        body.GetProperty("adviceUrl").GetString().ShouldBe("https://beratung.example/kontakt");
        body.GetProperty("externalDirectories").EnumerateArray()
            .Select(d => (d.GetProperty("name").GetString(), d.GetProperty("url").GetString(), d.GetProperty("description").GetString()))
            .ShouldBe([("Verzeichnis B", "https://b.example/", "Ein Beispiel."), ("Verzeichnis A", "https://a.example/", null)]);
    }

    [Theory]
    [InlineData("Contact:Advice", "http://beratung.example")]
    [InlineData("ExternalDirectories:0:Name", "Ohne Adresse")]
    public async Task Startup_InvalidAdviceOrDirectory_FailsNamingTheSetting(string setting, string value)
    {
        await using var factory = new ProcureAccessApiFactory(
            Api.ConnectionStringForNewDatabase(),
            Clock,
            Environments.Development,
            new Dictionary<string, string?> { [setting] = value });

        Should.Throw<InvalidOperationException>(() => factory.Services)
            .Message.ShouldContain(setting.Replace(":Name", ":Url", StringComparison.Ordinal));
    }

    private static CancellationToken Cancellation => TestContext.Current.CancellationToken;
}
