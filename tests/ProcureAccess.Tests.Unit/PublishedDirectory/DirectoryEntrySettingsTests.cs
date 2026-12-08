// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

using Microsoft.Extensions.Configuration;
using ProcureAccess.Modules.Directory.Entries;
using Shouldly;
using Xunit;

namespace ProcureAccess.Tests.Unit.PublishedDirectory;

/// <summary>
/// The 🔧 settings of the entry reads are read from configuration and stop the start when unusable:
/// the staleness threshold (S7-27a) and the cache age of the public answers (O-S8-4, S8-11).
/// </summary>
public class DirectoryEntrySettingsTests
{
    private const string StaleSetting = $"{DirectoryEntrySettings.SectionName}:{nameof(DirectoryEntrySettings.StaleAfterMonths)}";
    private const string CacheSetting = $"{DirectoryEntrySettings.SectionName}:{nameof(DirectoryEntrySettings.CacheAge)}";

    [Theory]
    [InlineData("18", 18)]
    [InlineData("1", 1)]
    [InlineData("120", 120)]
    public void From_ValueInRange_IsRead(string value, int expected) =>
        DirectoryEntrySettings.From(Configuration(value, "00:05:00")).StaleAfterMonths.ShouldBe(expected);

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("0")]
    [InlineData("121")]
    [InlineData("-18")]
    [InlineData("1.5")]
    [InlineData("eighteen")]
    public void From_MissingOrUnusableValue_Throws(string? value) =>
        Should.Throw<InvalidOperationException>(() => DirectoryEntrySettings.From(Configuration(value, "00:05:00")))
            .Message.ShouldContain(StaleSetting);

    [Theory(DisplayName = "INV:TEN-04 " + nameof(From_CacheAgeUpToAnHour_IsRead))]
    [Trait("Invariant", "TEN-04")]
    [InlineData("00:05:00", 300)]
    [InlineData("00:00:00", 0)]
    [InlineData("00:00:30", 30)]
    [InlineData("01:00:00", 3600)]
    public void From_CacheAgeUpToAnHour_IsRead(string value, int seconds) =>
        DirectoryEntrySettings.From(Configuration("18", value)).CacheAge.ShouldBe(TimeSpan.FromSeconds(seconds));

    /// <summary>A bare number would be days (S7-02); longer than the search's hour or a part of a second is refused too.</summary>
    [Theory(DisplayName = "INV:TEN-04 " + nameof(From_MissingOrUnusableCacheAge_Throws))]
    [Trait("Invariant", "TEN-04")]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("300")]
    [InlineData("01:00:01")]
    [InlineData("1.00:00:00")]
    [InlineData("00:00:00.5")]
    [InlineData("-00:05:00")]
    public void From_MissingOrUnusableCacheAge_Throws(string? value) =>
        Should.Throw<InvalidOperationException>(() => DirectoryEntrySettings.From(Configuration("18", value)))
            .Message.ShouldContain(CacheSetting);

    private static IConfiguration Configuration(string? staleAfterMonths, string? cacheAge) =>
        new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                [StaleSetting] = staleAfterMonths,
                [CacheSetting] = cacheAge,
            })
            .Build();
}
