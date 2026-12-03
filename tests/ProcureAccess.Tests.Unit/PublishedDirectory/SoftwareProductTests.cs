// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

using ProcureAccess.Modules.Directory.Domain;
using Shouldly;
using Xunit;

namespace ProcureAccess.Tests.Unit.PublishedDirectory;

/// <summary>The rules of a product identity (ARCHITECTURE §5.5; S7-21): its names, their limits and the comparison key.</summary>
public class SoftwareProductTests
{
    private static readonly DateTimeOffset CreatedAt = new(2026, 12, 2, 9, 0, 0, TimeSpan.Zero);

    [Fact]
    public void Create_NameVendorAndWebsite_AreStoredTrimmedWithTheirKey()
    {
        var product = SoftwareProduct.Create("  Beispiel   Office ", " Beispiel GmbH ", "https://example.invalid", CreatedAt);

        product.ShouldSatisfyAllConditions(
            p => p.Id.ShouldNotBe(Guid.Empty),
            p => p.Name.ShouldBe("Beispiel   Office"),
            p => p.VendorName.ShouldBe("Beispiel GmbH"),
            p => p.WebsiteUrl.ShouldBe("https://example.invalid"),
            p => p.NormalizedKey.ShouldBe("beispiel office beispiel gmbh"),
            p => p.MergedIntoId.ShouldBeNull(),
            p => p.CreatedAt.ShouldBe(CreatedAt));
    }

    [Fact]
    public void Create_WithoutVendorAndWebsite_IsAllowed()
    {
        var product = SoftwareProduct.Create("Beispiel Office", null, null, CreatedAt);

        product.VendorName.ShouldBeNull();
        product.NormalizedKey.ShouldBe("beispiel office");
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(null)]
    public void Create_EmptyName_Throws(string? name) =>
        Should.Throw<ArgumentException>(() => SoftwareProduct.Create(name!, "Beispiel GmbH", null, CreatedAt));

    [Fact]
    public void Create_TextAboveItsLimit_Throws()
    {
        var name = new string('a', SoftwareProduct.NameMaxLength);

        SoftwareProduct.Create(name, name, new string('u', Text.UrlMaxLength), CreatedAt)
                       .NormalizedKey.Length.ShouldBe(SoftwareProduct.NormalizedKeyMaxLength);
        Should.Throw<ArgumentException>(() => SoftwareProduct.Create(name + "a", null, null, CreatedAt));
        Should.Throw<ArgumentException>(() => SoftwareProduct.Create("Produkt", name + "a", null, CreatedAt));
        Should.Throw<ArgumentException>(() => SoftwareProduct.Create("Produkt", null, new string('u', Text.UrlMaxLength + 1), CreatedAt));
        Should.Throw<ArgumentException>(() => SoftwareProduct.Create("Produkt", " ", null, CreatedAt));
    }

    [Theory]
    [InlineData("Beispiel Office", "Beispiel GmbH", "beispiel office beispiel gmbh")]
    [InlineData("  BEISPIEL\t Office\n", "  Beispiel   GmbH ", "beispiel office beispiel gmbh")]
    [InlineData("Büro Ä", null, "büro ä")]
    [InlineData("Office", "", "office")]
    public void NormalizeKey_NameAndVendor_AreTrimmedCollapsedAndLowerCase(string name, string? vendor, string expected) =>
        SoftwareProduct.NormalizeKey(name, vendor).ShouldBe(expected);

    [Fact(DisplayName = "INV:PUB-07 " + nameof(MergeInto_AnotherProduct_NamesItAsTheTarget))]
    [Trait("Invariant", "PUB-07")]
    public void MergeInto_AnotherProduct_NamesItAsTheTarget()
    {
        var duplicate = SoftwareProduct.Create("Beispiel Ofice", null, null, CreatedAt);
        var target = SoftwareProduct.Create("Beispiel Office", "Beispiel GmbH", null, CreatedAt);

        duplicate.MergeInto(target);

        duplicate.MergedIntoId.ShouldBe(target.Id);
        target.MergedIntoId.ShouldBeNull();
    }

    [Fact(DisplayName = "INV:PUB-07 " + nameof(MergeInto_ItselfTwiceOrIntoADuplicate_Throws))]
    [Trait("Invariant", "PUB-07")]
    public void MergeInto_ItselfTwiceOrIntoADuplicate_Throws()
    {
        var product = SoftwareProduct.Create("Beispiel Office", null, null, CreatedAt);
        var target = SoftwareProduct.Create("Beispiel Office", "Beispiel GmbH", null, CreatedAt);
        var other = SoftwareProduct.Create("Beispiel Office 2", null, null, CreatedAt);
        product.MergeInto(target);

        Should.Throw<InvalidOperationException>(() => other.MergeInto(other));
        Should.Throw<InvalidOperationException>(() => product.MergeInto(other), "a product is merged once");
        // Not into a duplicate: so two merges can never point at each other.
        Should.Throw<InvalidOperationException>(() => other.MergeInto(product));
        Should.Throw<InvalidOperationException>(() => target.MergeInto(product));
    }
}
