// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

using Microsoft.Extensions.Configuration;
using ProcureAccess.Modules.Platform.Contracts.Time;
using ProcureAccess.Modules.Platform.Time;
using Shouldly;
using Xunit;

namespace ProcureAccess.Tests.Unit.Configuration;

/// <summary>
/// 🔧 <c>App:TimeZone</c>, the one time zone of the application (owner decision O-S7-9, S7-16,
/// TD-47): read at the start; a missing or unknown zone, or one of the two settings it replaced still
/// set, stops it with a message that names <c>App:TimeZone</c> (no fallback, owner 2026-12-03).
/// </summary>
public sealed class AppTimeZoneSettingTests
{
    private static readonly TimeZoneInfo Berlin = TimeZoneInfo.FindSystemTimeZoneById("Europe/Berlin");

    [Fact]
    public void From_ConfiguredZone_IsRead()
    {
        AppTimeZoneSetting.From(Configuration(("App:TimeZone", "Europe/Berlin"))).Zone.ShouldBe(Berlin);
    }

    [Fact]
    public void From_AppSettingsJson_IsEuropeBerlin()
    {
        var configuration = new ConfigurationBuilder()
            .AddJsonFile(Path.Combine(AppContext.BaseDirectory, "appsettings.json"), optional: false)
            .Build();

        AppTimeZoneSetting.From(configuration).Zone.ShouldBe(Berlin);
    }

    [Theory]
    [InlineData(null)]
    [InlineData(" ")]
    [InlineData("Europe/Nowhere")]
    public void From_MissingOrUnknownZone_FailsTheStart(string? zone)
    {
        Should.Throw<InvalidOperationException>(() => AppTimeZoneSetting.From(Configuration(("App:TimeZone", zone))))
            .Message.ShouldContain(AppTimeZone.Setting);
    }

    [Theory]
    [InlineData("ShareLinks:TimeZone", "ShareLinks__TimeZone")]
    [InlineData("Workspace:TimeZone", "Workspace__TimeZone")]
    public void From_ReplacedSettingStillSet_FailsTheStartNamingAppTimeZone(string replaced, string variable)
    {
        // Also with the same zone: the old key is not read, so it must go.
        var configuration = Configuration(("App:TimeZone", "Europe/Berlin"), (replaced, "Europe/Berlin"));

        var message = Should.Throw<InvalidOperationException>(() => AppTimeZoneSetting.From(configuration)).Message;

        message.ShouldContain(replaced);
        message.ShouldContain(variable);
        message.ShouldContain(AppTimeZone.Setting);
    }

    [Fact]
    public void DayOf_HalfPastMidnightGermanTime_IsTheGermanDayNotTheUtcDay()
    {
        var zone = new AppTimeZone(Berlin);

        // Winter (CET, UTC+1) and summer (CEST, UTC+2).
        zone.DayOf(new DateTimeOffset(2026, 12, 3, 23, 30, 0, TimeSpan.Zero)).ShouldBe(new DateOnly(2026, 12, 4));
        zone.DayOf(new DateTimeOffset(2026, 7, 3, 22, 30, 0, TimeSpan.Zero)).ShouldBe(new DateOnly(2026, 7, 4));
        zone.DayOf(new DateTimeOffset(2026, 12, 3, 22, 59, 59, TimeSpan.Zero)).ShouldBe(new DateOnly(2026, 12, 3));
    }

    [Fact]
    public void StartOf_Day_IsGermanMidnightInUtc()
    {
        var zone = new AppTimeZone(Berlin);

        zone.StartOf(new DateOnly(2026, 12, 4)).ShouldBe(new DateTimeOffset(2026, 12, 3, 23, 0, 0, TimeSpan.Zero));
        zone.StartOf(new DateOnly(2026, 7, 4)).ShouldBe(new DateTimeOffset(2026, 7, 3, 22, 0, 0, TimeSpan.Zero));
    }

    private static IConfiguration Configuration(params (string Key, string? Value)[] values) =>
        new ConfigurationBuilder()
            .AddInMemoryCollection(values.Select(v => new KeyValuePair<string, string?>(v.Key, v.Value)))
            .Build();
}
