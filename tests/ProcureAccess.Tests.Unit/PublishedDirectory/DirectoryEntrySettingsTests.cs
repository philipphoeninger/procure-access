// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

using Microsoft.Extensions.Configuration;
using ProcureAccess.Modules.Directory.Entries;
using Shouldly;
using Xunit;

namespace ProcureAccess.Tests.Unit.PublishedDirectory;

/// <summary>The 🔧 staleness threshold is read from configuration and stops the start when unusable (S7-27a).</summary>
public class DirectoryEntrySettingsTests
{
    [Theory]
    [InlineData("18", 18)]
    [InlineData("1", 1)]
    [InlineData("120", 120)]
    public void From_ValueInRange_IsRead(string value, int expected) =>
        DirectoryEntrySettings.From(Configuration(value)).ShouldBe(new DirectoryEntrySettings(expected));

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("0")]
    [InlineData("121")]
    [InlineData("-18")]
    [InlineData("1.5")]
    [InlineData("eighteen")]
    public void From_MissingOrUnusableValue_Throws(string? value) =>
        Should.Throw<InvalidOperationException>(() => DirectoryEntrySettings.From(Configuration(value)))
            .Message.ShouldContain($"{DirectoryEntrySettings.SectionName}:{nameof(DirectoryEntrySettings.StaleAfterMonths)}");

    private static IConfiguration Configuration(string? value) =>
        new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                [$"{DirectoryEntrySettings.SectionName}:{nameof(DirectoryEntrySettings.StaleAfterMonths)}"] = value,
            })
            .Build();
}
