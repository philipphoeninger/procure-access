// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using ProcureAccess.Modules.Platform.Contracts.Time;
using ProcureAccess.Tests.Integration.Infrastructure;
using Shouldly;
using Xunit;

namespace ProcureAccess.Tests.Integration.Operations;

/// <summary>
/// The one time zone 🔧 <c>App:TimeZone</c> (owner decision O-S7-9, S7-16): the real host registers
/// it, and it does not start while one of the two settings it replaced is still set — in any
/// environment, because the value would be ignored (owner, 2026-12-03). The rules themselves are in
/// <c>AppTimeZoneSettingTests</c>; here the wiring.
/// </summary>
public sealed class TimeZoneStartupTests(ApiFixture api)
{
    [Theory]
    [InlineData("ShareLinks:TimeZone")]
    [InlineData("Workspace:TimeZone")]
    public async Task Startup_ReplacedTimeZoneSettingStillSet_FailsNamingAppTimeZone(string replaced)
    {
        await using var factory = new ProcureAccessApiFactory(
            api.ConnectionStringForNewDatabase(),
            api.Clock,
            Environments.Development,
            new Dictionary<string, string?> { [replaced] = "Europe/Berlin" });

        var exception = Should.Throw<InvalidOperationException>(() => factory.Services);

        exception.Message.ShouldContain(replaced);
        exception.Message.ShouldContain(AppTimeZone.Setting);
    }

    [Fact]
    public async Task Startup_AppSettingsJson_RegistersEuropeBerlin()
    {
        await using var factory = new ProcureAccessApiFactory(
            api.ConnectionStringForNewDatabase(),
            api.Clock,
            Environments.Development,
            new Dictionary<string, string?>());

        factory.Services.GetRequiredService<AppTimeZone>().Zone.Id.ShouldBe("Europe/Berlin");
    }
}
