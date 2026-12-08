// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

using Microsoft.Extensions.Configuration;
using ProcureAccess.Modules.Directory.Contribution;
using ProcureAccess.Modules.Directory.Domain;
using Shouldly;
using Xunit;

namespace ProcureAccess.Tests.Unit.PublishedDirectory;

/// <summary>
/// The product request of Flow D (SPEC R-CTR-04, §7.2, §8.24; S8-13b): the entity, the field
/// checks of its body and the 🔧 review time. The endpoint is in
/// <c>ProductRequestAndCriteriaEndpointTests</c>.
/// </summary>
public class ProductRequestTests
{
    private static readonly DateTimeOffset Now = new(2026, 12, 9, 10, 0, 0, TimeSpan.Zero);

    [Fact]
    public void Create_Proposal_IsOpenWithTrimmedNamesAndTheAccount()
    {
        var request = ProductIdentityRequest.Create(" Beispiel Office ", " Beispiel GmbH ", null, "user-1", Now);

        request.Id.ShouldNotBe(Guid.Empty);
        request.ProposedName.ShouldBe("Beispiel Office");
        request.ProposedVendor.ShouldBe("Beispiel GmbH");
        request.ProposedWebsiteUrl.ShouldBeNull();
        request.RequestedByUserId.ShouldBe("user-1");
        request.State.ShouldBe(ProductIdentityRequestState.Open);
        request.CreatedAt.ShouldBe(Now);
    }

    [Theory]
    [InlineData("", "Beispiel GmbH", "user-1")]
    [InlineData("Beispiel Office", " ", "user-1")]
    [InlineData("Beispiel Office", "Beispiel GmbH", "")]
    public void Create_WithoutNameVendorOrAccount_Throws(string name, string vendor, string userId)
    {
        Should.Throw<ArgumentException>(() => ProductIdentityRequest.Create(name, vendor, null, userId, Now));
    }

    [Fact]
    public void Create_NameLongerThanAProductName_Throws()
    {
        Should.Throw<ArgumentException>(() => ProductIdentityRequest.Create(new string('n', 201), "Beispiel GmbH", null, "user-1", Now));
    }

    [Fact]
    public void State_Values_KeepTheirNumbers()
    {
        // Stored as numbers: a renumbered value would change the meaning of stored rows.
        ((int)ProductIdentityRequestState.Open).ShouldBe(1);
        ((int)ProductIdentityRequestState.Accepted).ShouldBe(2);
        ((int)ProductIdentityRequestState.Rejected).ShouldBe(3);
    }

    [Fact]
    public void Read_Body_TrimsItsTextsAndTakesAnEmptyWebsiteAsNone()
    {
        var (errors, name, vendor, website) = ProductRequestEndpoint.Read(new ProductRequestBody(" Beispiel Office ", " Beispiel GmbH ", "  "));

        errors.ShouldBeEmpty();
        name.ShouldBe("Beispiel Office");
        vendor.ShouldBe("Beispiel GmbH");
        website.ShouldBeNull();
    }

    [Fact]
    public void Read_EverythingWrong_NamesEveryField()
    {
        var (errors, _, _, _) = ProductRequestEndpoint.Read(new ProductRequestBody(null, new string('v', 201), "ftp://example.invalid"));

        errors.Keys.ShouldBe(["name", "vendor", "website"], ignoreOrder: true);
    }

    [Fact]
    public void Settings_Default_IsFiveWorkingDays()
    {
        var configuration = new ConfigurationBuilder()
            .AddJsonFile(Path.Combine(AppContext.BaseDirectory, "appsettings.json"), optional: false)
            .Build();

        ProductRequestSettings.From(configuration).ReviewWorkingDays.ShouldBe(5);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("0")]
    [InlineData("61")]
    [InlineData("5.5")]
    [InlineData("-1")]
    public void Settings_MissingOrUnusableValue_StopsTheStart(string? value)
    {
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?> { ["Directory:ProductRequests:ReviewWorkingDays"] = value })
            .Build();

        Should.Throw<InvalidOperationException>(() => ProductRequestSettings.From(configuration))
            .Message.ShouldContain("Directory:ProductRequests:ReviewWorkingDays");
    }
}
