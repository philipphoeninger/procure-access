// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

using ProcureAccess.Modules.Directory.Domain;
using ProcureAccess.Modules.Directory.Search;
using Shouldly;
using Xunit;

namespace ProcureAccess.Tests.Unit.PublishedDirectory;

/// <summary>
/// <see cref="DirectorySearchRequest.Read"/>: the parameters of the directory search the Directory
/// checks itself (S7-25; SPEC R-DIR-01, R-DIR-04, R-DIR-06; DIR-02). The catalog keys are checked
/// by the catalog and tested with the endpoint.
/// </summary>
public sealed class DirectorySearchRequestTests
{
    [Fact]
    public void Read_NothingSent_IsNameOrderFirstPageOfTwentyWithoutFilters()
    {
        var (request, errors) = DirectorySearchRequest.Read(null, null, null, null, null, null);

        errors.ShouldBeEmpty();
        request.ShouldBe(new DirectorySearchRequest(null, false, false, null, DirectorySort.Name, 1, 20));
    }

    [Theory(DisplayName = "INV:DIR-02 " + nameof(Read_Sort_AcceptsExactlyTheThreeValues))]
    [Trait("Invariant", "DIR-02")]
    [InlineData("name", "Name")]
    [InlineData("recent", "Recent")]
    [InlineData("entries", "Entries")]
    [InlineData("", "Name")]
    public void Read_Sort_AcceptsExactlyTheThreeValues(string sort, string expected)
    {
        var (request, errors) = DirectorySearchRequest.Read(null, null, null, sort, null, null);

        errors.ShouldBeEmpty();
        request.ShouldNotBeNull().Sort.ToString().ShouldBe(expected);
    }

    [Fact(DisplayName = "INV:DIR-02 " + nameof(DirectorySort_HasOnlyNameRecentAndEntries))]
    [Trait("Invariant", "DIR-02")]
    public void DirectorySort_HasOnlyNameRecentAndEntries() =>
        Enum.GetNames<DirectorySort>().ShouldBe(["Name", "Recent", "Entries"]);

    [Fact]
    public void Read_SearchText_IsNormalisedLikeTheKeyAndEscaped()
    {
        var (request, _) = DirectorySearchRequest.Read("  Beispiel   OFFICE 50%_\\ ", null, null, null, null, null);

        request.ShouldNotBeNull().KeyPattern.ShouldBe("%beispiel office 50\\%\\_\\\\%");
    }

    [Fact]
    public void Read_SearchTextOnlyWhiteSpace_SearchesNothing()
    {
        var (request, _) = DirectorySearchRequest.Read("   ", null, null, null, null, null);

        request.ShouldNotBeNull().KeyPattern.ShouldBeNull();
    }

    [Fact]
    public void Read_TestKindsAndChannel_AreRead()
    {
        var (request, errors) = DirectorySearchRequest.Read(null, ["own", "", null, "other", "own"], "vendorOrAuditor", null, "3", "5");

        errors.ShouldBeEmpty();
        request.ShouldBe(new DirectorySearchRequest(null, true, true, Channel.VendorOrAuditor, DirectorySort.Name, 3, 5));
    }

    [Fact]
    public void Read_EveryUnreadableValue_IsReportedAtOnce()
    {
        var (request, errors) = DirectorySearchRequest.Read(
            new string('x', 201), ["other", "procedure"], "Independent", "fulfillment", "-1", "100");

        request.ShouldBeNull();
        errors.Keys.Order(StringComparer.Ordinal).ShouldBe(["channel", "page", "pageSize", "q", "sort", "testKinds[1]"]);
    }
}
