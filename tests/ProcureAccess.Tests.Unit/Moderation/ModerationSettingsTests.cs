// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

using Microsoft.Extensions.Configuration;
using ProcureAccess.Modules.Moderation;
using Shouldly;
using Xunit;

namespace ProcureAccess.Tests.Unit.Moderation;

/// <summary>
/// 🔧 <c>Moderation:NotificationAddress</c> (SPEC R-MOD-05; S9-12) and 🔧
/// <c>Moderation:ContactAddress</c> (SPEC R-MOD-13; S9-13a): empty means „none“, one address is
/// taken, anything else stops the start without quoting the value.
/// </summary>
public class ModerationSettingsTests
{
    private const string Notification = "NotificationAddress";
    private const string Contact = "ContactAddress";

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void From_NoAddress_SendsNothingAndNamesNoContact(string? value)
    {
        ModerationSettings.From(Configuration(Notification, value)).NotificationAddress.ShouldBeNull();
        ModerationSettings.From(Configuration(Contact, value)).ContactAddress.ShouldBeNull();
    }

    [Fact]
    public void From_OneAddress_IsTakenTrimmed()
    {
        ModerationSettings.From(Configuration(Notification, " moderation@example.test ")).ShouldBe(
            new ModerationSettings("moderation@example.test", null));
        ModerationSettings.From(Configuration(Contact, " kontakt@example.test ")).ShouldBe(
            new ModerationSettings(null, "kontakt@example.test"));
    }

    [Theory]
    [InlineData(Notification, "postfach")]
    [InlineData(Notification, "a@example.test, b@example.test")]
    [InlineData(Notification, "Postfach <postfach@example.test>")]
    [InlineData(Notification, "post fach@example.test")]
    [InlineData(Contact, "postfach")]
    [InlineData(Contact, "Postfach <postfach@example.test>")]
    public void From_NotOneAddress_StopsTheStartWithoutQuotingTheValue(string setting, string value)
    {
        var exception = Should.Throw<InvalidOperationException>(() => ModerationSettings.From(Configuration(setting, value)));

        exception.Message.ShouldContain($"Moderation:{setting}");
        exception.Message.ShouldNotContain(value);
    }

    [Fact]
    public void AppSettings_Default_IsEmpty()
    {
        var configuration = new ConfigurationBuilder()
            .AddJsonFile(Path.Combine(AppContext.BaseDirectory, "appsettings.json"), optional: false)
            .Build();

        configuration["Moderation:NotificationAddress"].ShouldNotBeNull("the setting is named in appsettings.json");
        configuration["Moderation:ContactAddress"].ShouldNotBeNull("the setting is named in appsettings.json");
        ModerationSettings.From(configuration).ShouldBe(new ModerationSettings(null, null));
    }

    private static IConfiguration Configuration(string setting, string? address) =>
        new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?> { [$"Moderation:{setting}"] = address })
            .Build();
}
