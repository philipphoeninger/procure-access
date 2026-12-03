// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

using Microsoft.Extensions.Configuration;
using ProcureAccess.Modules.Platform.Sharing;
using Shouldly;
using Xunit;

namespace ProcureAccess.Tests.Unit.Sharing;

/// <summary>The 🔧 settings of share links (SPEC SD15; S5-23, S5-24 owner decision 1a); their time zone is <c>App:TimeZone</c> since S7-16 (<c>AppTimeZoneSettingTests</c>).</summary>
public sealed class ShareLinkSettingsTests
{
    [Fact]
    public void From_ConfiguredValues_AreRead()
    {
        var settings = ShareLinkSettings.From(Configuration("12", "90"));

        settings.MaxExpiryMonths.ShouldBe(12);
        settings.DefaultExpiryDays.ShouldBe(90);
    }

    [Theory]
    [InlineData(null, "90")]
    [InlineData("0", "90")]
    [InlineData("12", null)]
    [InlineData("12", "0")]
    [InlineData("3", "85")]
    public void From_MissingOrImpossibleValue_FailsTheStart(string? months, string? defaultDays) =>
        Should.Throw<InvalidOperationException>(() => ShareLinkSettings.From(Configuration(months, defaultDays)))
            .Message.ShouldContain(ShareLinkSettings.SectionName);

    private static IConfiguration Configuration(string? months, string? defaultDays) =>
        new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["ShareLinks:MaxExpiryMonths"] = months,
                ["ShareLinks:DefaultExpiryDays"] = defaultDays,
            })
            .Build();
}
