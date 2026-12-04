// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

using System.Net;
using System.Net.Http.Json;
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
/// in, the answer is not stored (<c>CookieSessionTests</c>).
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
        settings.ShouldBe(new AppSettingsResponse("Europe/Berlin"));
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
            .ShouldBe(new AppSettingsResponse("America/Los_Angeles"));
    }

    private static CancellationToken Cancellation => TestContext.Current.CancellationToken;
}
