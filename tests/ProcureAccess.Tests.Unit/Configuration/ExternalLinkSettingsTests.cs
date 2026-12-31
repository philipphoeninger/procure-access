// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

using Microsoft.Extensions.Configuration;
using ProcureAccess.Modules.Platform.Settings;
using Shouldly;
using Xunit;

namespace ProcureAccess.Tests.Unit.Configuration;

/// <summary>
/// 🔧 <c>Contact:Advice</c> and <c>ExternalDirectories</c> (SPEC R-ADV-01, R-EXT-01, §7.2, §8.39;
/// S9-20): both may be empty; a wrong address, a missing name, a text over its limit or more than 20
/// directories stop the start with the name of the setting.
/// </summary>
public sealed class ExternalLinkSettingsTests
{
    [Fact]
    public void From_AppSettingsJson_IsValid()
    {
        var configuration = new ConfigurationBuilder()
            .AddJsonFile(Path.Combine(AppContext.BaseDirectory, "appsettings.json"), optional: false)
            .Build();

        // Also once the addresses are decided (O-43, O-44): what ships must start.
        Should.NotThrow(() => ExternalLinkSettings.From(configuration));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("  ")]
    public void From_NothingConfigured_HasNoAdviceAndNoDirectory(string? advice)
    {
        var settings = From(("Contact:Advice", advice), ("ExternalDirectories", ""));

        settings.AdviceUrl.ShouldBeNull();
        settings.Directories.ShouldBeEmpty();
    }

    [Theory]
    [InlineData("https://beratung.example/kontakt?thema=software", "https://beratung.example/kontakt?thema=software")]
    [InlineData(" mailto:beratung@werte-it.example ", "mailto:beratung@werte-it.example")]
    public void From_AdviceOfAnAcceptedForm_IsRead(string advice, string expected)
    {
        From(("Contact:Advice", advice)).AdviceUrl.ShouldBe(expected);
    }

    [Theory]
    [InlineData("http://beratung.example")]
    [InlineData("beratung.example")]
    [InlineData("/beratung")]
    [InlineData("beratung@werte-it.example")]
    [InlineData("mailto:")]
    [InlineData("mailto:a@b.example?subject=x")]
    [InlineData("javascript:alert(1)")]
    public void From_AdviceOfAnotherForm_FailsTheStart(string advice)
    {
        FailureOf(("Contact:Advice", advice)).ShouldContain("Contact:Advice");
    }

    [Fact]
    public void From_Directories_AreReadInTheirOrderWithAnOptionalDescription()
    {
        var settings = From(
            ("ExternalDirectories:0:Name", "Verzeichnis B"),
            ("ExternalDirectories:0:Url", "https://b.example/"),
            ("ExternalDirectories:0:Description", "Ein Beispiel."),
            ("ExternalDirectories:1:Name", " Verzeichnis A "),
            ("ExternalDirectories:1:Url", "https://a.example/"),
            ("ExternalDirectories:1:Description", " "));

        settings.Directories.ShouldBe(
        [
            new ExternalDirectory("Verzeichnis B", "https://b.example/", "Ein Beispiel."),
            new ExternalDirectory("Verzeichnis A", "https://a.example/", null),
        ]);
    }

    [Theory]
    [InlineData(null, "https://a.example/", "Name")]
    [InlineData(" ", "https://a.example/", "Name")]
    [InlineData("Verzeichnis", null, "Url")]
    [InlineData("Verzeichnis", "http://a.example/", "Url")]
    [InlineData("Verzeichnis", "mailto:a@b.example", "Url")]
    [InlineData("Verzeichnis", "a.example", "Url")]
    public void From_DirectoryWithoutNameOrHttpsAddress_FailsTheStart(string? name, string? url, string key)
    {
        FailureOf(("ExternalDirectories:0:Name", name), ("ExternalDirectories:0:Url", url))
            .ShouldContain($"ExternalDirectories:0:{key}");
    }

    [Theory]
    [InlineData("Name", 120)]
    [InlineData("Url", 2048)]
    [InlineData("Description", 300)]
    public void From_DirectoryText_MayFillItsLimitAndNotMore(string key, int limit)
    {
        (string, string?)[] With(int length) =>
        [
            ("ExternalDirectories:0:Name", key == "Name" ? new string('n', length) : "Verzeichnis"),
            ("ExternalDirectories:0:Url", key == "Url" ? "https://a.example/".PadRight(length, 'u') : "https://a.example/"),
            ("ExternalDirectories:0:Description", key == "Description" ? new string('d', length) : null),
        ];

        Should.NotThrow(() => From(With(limit)));
        FailureOf(With(limit + 1)).ShouldContain($"ExternalDirectories:0:{key}");
    }

    [Fact]
    public void From_MoreThanTwentyDirectories_FailsTheStart()
    {
        static (string, string?)[] Of(int count) =>
            [.. Enumerable.Range(0, count).SelectMany(i => new (string, string?)[]
            {
                ($"ExternalDirectories:{i}:Name", $"Verzeichnis {i}"),
                ($"ExternalDirectories:{i}:Url", $"https://{i}.example/"),
            })];

        From(Of(20)).Directories.Count.ShouldBe(20);
        FailureOf(Of(21)).ShouldContain("ExternalDirectories");
    }

    [Fact]
    public void From_DirectoriesAsASingleValue_FailsTheStart()
    {
        FailureOf(("ExternalDirectories", "https://a.example/")).ShouldContain("ExternalDirectories");
    }

    private static string FailureOf(params (string Key, string? Value)[] values) =>
        Should.Throw<InvalidOperationException>(() => From(values)).Message;

    private static ExternalLinkSettings From(params (string Key, string? Value)[] values) =>
        ExternalLinkSettings.From(new ConfigurationBuilder()
            .AddInMemoryCollection(values.Select(v => new KeyValuePair<string, string?>(v.Key, v.Value)))
            .Build());
}
