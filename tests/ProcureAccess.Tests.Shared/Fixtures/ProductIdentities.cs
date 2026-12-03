// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

using ProcureAccess.Modules.Directory.Domain;
using static ProcureAccess.Tests.Shared.Builders.PublishedDirectory.DirectoryData;

namespace ProcureAccess.Tests.Shared.Fixtures;

/// <summary>
/// The canonical product identities for the identity resolver (TESTING §6.2; PUB-07; S7-23): the
/// cases a name search must tell apart. Invented names — no real product, vendor or person.
/// </summary>
/// <remarks>
/// <list type="bullet">
/// <item><see cref="Office"/> and <see cref="OfficeOfOtherVendor"/>: the same name from two
/// vendors — two products, both offered, never taken for one.</item>
/// <item><see cref="OfficeWithoutVendor"/>: a near name, stored without a vendor.</item>
/// <item><see cref="Unrelated"/>: another product of the vendor of <see cref="Office"/> — the
/// same vendor alone is no match.</item>
/// <item><see cref="OtherSpellings"/>: how people write <see cref="Office"/>.</item>
/// </list>
/// </remarks>
internal sealed class ProductIdentities
{
    public const string OfficeName = "Beispiel Office";
    public const string Vendor = "Beispiel GmbH";
    public const string OtherVendor = "Andere Software AG";

    /// <summary><see cref="OfficeName"/> in other spellings: case, hyphen, joined, a typing error.</summary>
    public static readonly IReadOnlyList<string> OtherSpellings =
        ["BEISPIEL OFFICE", "Beispiel-Office", "BeispielOffice", "Beispiel Ofice", "  beispiel   office "];

    public SoftwareProduct Office { get; } = ASoftwareProduct().Named(OfficeName).ByVendor(Vendor);

    public SoftwareProduct OfficeOfOtherVendor { get; } = ASoftwareProduct().Named(OfficeName).ByVendor(OtherVendor);

    public SoftwareProduct OfficeWithoutVendor { get; } = ASoftwareProduct().Named("Beispiel Office Pro").ByVendor(null);

    public SoftwareProduct Unrelated { get; } = ASoftwareProduct().Named("Zeiterfassung Kontor").ByVendor(Vendor);

    /// <summary>All four, for <c>StoreAsync</c>.</summary>
    public object[] Rows => [Office, OfficeOfOtherVendor, OfficeWithoutVendor, Unrelated];
}
