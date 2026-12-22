// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

using Microsoft.Extensions.Configuration;
using ProcureAccess.Modules.Moderation;
using Shouldly;
using Xunit;

namespace ProcureAccess.Tests.Unit.Moderation;

/// <summary>
/// 🔧 <c>Moderation:NotificationAddress</c> (SPEC R-MOD-05; S9-12): empty means „no e-mail“, one
/// address is taken, anything else stops the start without quoting the value.
/// </summary>
public class ModerationSettingsTests
{
    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void From_NoAddress_SendsNothing(string? value) =>
        ModerationSettings.From(Configuration(value)).NotificationAddress.ShouldBeNull();

    [Fact]
    public void From_OneAddress_IsTakenTrimmed() =>
        ModerationSettings.From(Configuration(" moderation@example.test ")).NotificationAddress.ShouldBe("moderation@example.test");

    [Theory]
    [InlineData("postfach")]
    [InlineData("a@example.test, b@example.test")]
    [InlineData("Postfach <postfach@example.test>")]
    [InlineData("post fach@example.test")]
    public void From_NotOneAddress_StopsTheStartWithoutQuotingTheValue(string value)
    {
        var exception = Should.Throw<InvalidOperationException>(() => ModerationSettings.From(Configuration(value)));

        exception.Message.ShouldContain("Moderation:NotificationAddress");
        exception.Message.ShouldNotContain(value);
    }

    [Fact]
    public void AppSettings_Default_IsEmpty()
    {
        var configuration = new ConfigurationBuilder()
            .AddJsonFile(Path.Combine(AppContext.BaseDirectory, "appsettings.json"), optional: false)
            .Build();

        configuration.GetSection("Moderation").Exists().ShouldBeTrue("the setting is named in appsettings.json");
        ModerationSettings.From(configuration).NotificationAddress.ShouldBeNull();
    }

    private static IConfiguration Configuration(string? address) =>
        new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?> { ["Moderation:NotificationAddress"] = address })
            .Build();
}
