// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

using Microsoft.Extensions.Configuration;
using ProcureAccess.Modules.Directory.Identity;
using Shouldly;
using Xunit;

namespace ProcureAccess.Tests.Unit.PublishedDirectory;

/// <summary>The 🔧 settings of the identity resolver (S7-23): read from configuration, and a value that cannot work stops the start.</summary>
public class ProductIdentitySettingsTests
{
    [Fact]
    public void From_ValuesInRange_AreRead() =>
        ProductIdentitySettings.From(Configuration("0.45", "5")).ShouldBe(new ProductIdentitySettings(0.45, 5));

    [Theory]
    [InlineData(null, "10")]
    [InlineData("0.3", null)]
    [InlineData("0,5", "10")]
    [InlineData("0.29", "10")] // below the threshold of the index comparison
    [InlineData("1.01", "10")]
    [InlineData("NaN", "10")]
    [InlineData("0.3", "0")]
    [InlineData("0.3", "51")]
    [InlineData("0.3", "ten")]
    public void From_MissingOrUnusableValue_Throws(string? similarity, string? maxMatches) =>
        Should.Throw<InvalidOperationException>(() => ProductIdentitySettings.From(Configuration(similarity, maxMatches)))
              .Message.ShouldContain(ProductIdentitySettings.SectionName);

    private static IConfiguration Configuration(string? similarity, string? maxMatches) =>
        new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                [$"{ProductIdentitySettings.SectionName}:{nameof(ProductIdentitySettings.NameSimilarity)}"] = similarity,
                [$"{ProductIdentitySettings.SectionName}:{nameof(ProductIdentitySettings.MaxMatches)}"] = maxMatches,
            })
            .Build();
}
