// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

using Microsoft.Extensions.Configuration;
using ProcureAccess.Modules.Directory.Administration;
using ProcureAccess.Modules.Directory.Contribution;
using ProcureAccess.Modules.Directory.Domain;
using Shouldly;
using Xunit;

namespace ProcureAccess.Tests.Unit.PublishedDirectory;

/// <summary>
/// The product request of Flow D (SPEC R-CTR-04, §7.2, §8.24; S8-13b): the entity, the field
/// checks of its body and the 🔧 review time; since S8-22a its decision, the administration log
/// and the reason of a rejection (R-ADM-02). The endpoints are in
/// <c>ProductRequestAndCriteriaEndpointTests</c> and <c>ProductRequestAdministrationTests</c>.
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
    public void AcceptAndReject_OpenRequest_DecideItOnce()
    {
        var accepted = ProductIdentityRequest.Create("Beispiel Office", "Beispiel GmbH", null, "user-1", Now);
        var rejected = ProductIdentityRequest.Create("Beispiel Mail", "Beispiel GmbH", null, "user-1", Now);

        accepted.Accept();
        rejected.Reject();

        accepted.State.ShouldBe(ProductIdentityRequestState.Accepted);
        rejected.State.ShouldBe(ProductIdentityRequestState.Rejected);
        // A decision is final (S8-22a): neither the same nor the other one follows.
        Should.Throw<InvalidOperationException>(accepted.Accept);
        Should.Throw<InvalidOperationException>(accepted.Reject);
        Should.Throw<InvalidOperationException>(rejected.Accept);
        accepted.State.ShouldBe(ProductIdentityRequestState.Accepted);
    }

    [Fact]
    public void AdministrationLog_AcceptedAndRejected_NameActionUserTimeAndWhatTheyConcern()
    {
        var requestId = Guid.NewGuid();
        var productId = Guid.NewGuid();

        var accepted = AdministrationLogEntry.RequestAccepted(requestId, productId, "admin-1", Now);
        var rejected = AdministrationLogEntry.RequestRejected(requestId, "Kein Softwareprodukt.", "admin-1", Now);

        accepted.ShouldSatisfyAllConditions(
            l => l.Id.ShouldNotBe(Guid.Empty),
            l => l.Action.ShouldBe(AdministrationAction.ProductRequestAccepted),
            l => l.PerformedByUserId.ShouldBe("admin-1"),
            l => l.PerformedAt.ShouldBe(Now),
            l => l.ProductIdentityRequestId.ShouldBe(requestId),
            l => l.SoftwareProductId.ShouldBe(productId),
            l => l.Reason.ShouldBeNull());
        rejected.ShouldSatisfyAllConditions(
            l => l.Action.ShouldBe(AdministrationAction.ProductRequestRejected),
            l => l.ProductIdentityRequestId.ShouldBe(requestId),
            l => l.SoftwareProductId.ShouldBeNull(),
            l => l.Reason.ShouldBe("Kein Softwareprodukt."));
    }

    [Fact]
    public void AdministrationLog_Merged_NamesTheDuplicateAndItsTarget_NeverTheSameProduct()
    {
        var duplicateId = Guid.NewGuid();
        var targetId = Guid.NewGuid();

        var merged = AdministrationLogEntry.ProductMerged(duplicateId, targetId, "admin-1", Now);

        merged.ShouldSatisfyAllConditions(
            l => l.Action.ShouldBe(AdministrationAction.ProductMerged),
            l => l.PerformedByUserId.ShouldBe("admin-1"),
            l => l.PerformedAt.ShouldBe(Now),
            l => l.SoftwareProductId.ShouldBe(duplicateId),
            l => l.TargetSoftwareProductId.ShouldBe(targetId),
            l => l.ProductIdentityRequestId.ShouldBeNull(),
            l => l.Reason.ShouldBeNull());
        Should.Throw<ArgumentException>(() => AdministrationLogEntry.ProductMerged(duplicateId, duplicateId, "admin-1", Now));
    }

    [Fact]
    public void AdministrationLog_WithoutUserOrReasonOrWithALongReason_Throws()
    {
        Should.Throw<ArgumentException>(() => AdministrationLogEntry.RequestAccepted(Guid.NewGuid(), Guid.NewGuid(), " ", Now));
        Should.Throw<ArgumentException>(() => AdministrationLogEntry.RequestRejected(Guid.NewGuid(), " ", "admin-1", Now));
        Should.Throw<ArgumentException>(() => AdministrationLogEntry.RequestRejected(Guid.NewGuid(), new string('r', 1001), "admin-1", Now));
    }

    [Theory]
    [InlineData("  Kein Softwareprodukt.  ", "Kein Softwareprodukt.")]
    [InlineData("Erste Zeile.\r\n\r\nZweite   Zeile.\tEnde", "Erste Zeile. Zweite Zeile. Ende")]
    public void ReadReason_Text_IsOneParagraphWithSingleSpaces(string sent, string expected)
    {
        var (reason, error) = ProductRequestAdminEndpoints.ReadReason(new RejectProductRequestBody(sent));

        error.ShouldBeNull();
        reason.ShouldBe(expected);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" \n ")]
    [InlineData("Kein\u0000Produkt")]
    public void ReadReason_MissingOrWithAControlCharacter_IsRefused(string? sent)
    {
        var (reason, error) = ProductRequestAdminEndpoints.ReadReason(new RejectProductRequestBody(sent));

        reason.ShouldBeNull();
        error.ShouldNotBeNull();
    }

    [Fact]
    public void ReadReason_LongerThanTheLimit_IsRefused_AtTheLimitAccepted()
    {
        ProductRequestAdminEndpoints.ReadReason(new RejectProductRequestBody(new string('r', 1001))).Error.ShouldNotBeNull();
        ProductRequestAdminEndpoints.ReadReason(new RejectProductRequestBody(new string('r', 1000))).Error.ShouldBeNull();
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
