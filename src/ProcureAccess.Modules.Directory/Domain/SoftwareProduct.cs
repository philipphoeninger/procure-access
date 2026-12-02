// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

using System.Text.RegularExpressions;

namespace ProcureAccess.Modules.Directory.Domain;

/// <summary>
/// The identity of a software product in the directory (ARCHITECTURE §5.5, ADR-005): a name, a
/// vendor and a website. <b>It carries no accessibility claim</b> — no app type, no use case, no
/// count and no rating (PUB-11, SIG-05); every statement about the product is a
/// <see cref="PublishedEntry"/>.
/// </summary>
/// <remarks>
/// Identities are created as a by-product of a publication (Flows B and E) through the product
/// identity resolver (S7-23), never maintained in advance. Directory data is public: the product
/// has no <c>OrganizationId</c> and no query filter.
/// </remarks>
internal sealed partial class SoftwareProduct
{
    /// <summary>Longest name and longest vendor name (SPEC §7.2, as a candidate product).</summary>
    public const int NameMaxLength = 200;

    /// <summary>Longest <see cref="NormalizedKey"/>: both names and the space between them.</summary>
    public const int NormalizedKeyMaxLength = (2 * NameMaxLength) + 1;

    private SoftwareProduct()
    {
    }

    /// <summary>Random, so the identifier in the public address says nothing about other products.</summary>
    public Guid Id { get; private set; }

    public string Name { get; private set; } = null!;

    /// <summary>The vendor as stated at the publication; a candidate product may have none.</summary>
    public string? VendorName { get; private set; }

    public string? WebsiteUrl { get; private set; }

    /// <summary>
    /// What the identity resolver compares (trigram similarity, S7-23): <see cref="NormalizeKey"/>
    /// of name and vendor. Not unique — duplicates are merged by a PlatformAdmin.
    /// </summary>
    public string NormalizedKey { get; private set; } = null!;

    /// <summary>The product this duplicate was merged into (R-ADM-02); reads resolve to it (PUB-07).</summary>
    public Guid? MergedIntoId { get; private set; }

    public DateTimeOffset CreatedAt { get; private set; }

    /// <summary>
    /// A new identity. <paramref name="createdAt"/> comes from <see cref="TimeProvider"/>. Name and
    /// vendor are stored trimmed.
    /// </summary>
    public static SoftwareProduct Create(string name, string? vendorName, string? websiteUrl, DateTimeOffset createdAt)
    {
        var trimmedName = Text.Required(name?.Trim(), NameMaxLength, nameof(name));
        var trimmedVendor = Text.Optional(vendorName?.Trim(), NameMaxLength, nameof(vendorName));
        return new SoftwareProduct
        {
            Id = Guid.NewGuid(),
            Name = trimmedName,
            VendorName = trimmedVendor,
            WebsiteUrl = Text.Optional(websiteUrl, Text.UrlMaxLength, nameof(websiteUrl)),
            NormalizedKey = NormalizeKey(trimmedName, trimmedVendor),
            CreatedAt = createdAt,
        };
    }

    /// <summary>
    /// The comparison form of a name and a vendor (owner decision S7-21 4 (a)): both trimmed, runs
    /// of white space collapsed to one space, lower case (invariant), joined by one space. The
    /// resolver (S7-23) uses this one function for stored and for searched names, and may refine it.
    /// </summary>
    public static string NormalizeKey(string name, string? vendorName)
    {
        ArgumentNullException.ThrowIfNull(name);
        return WhiteSpace().Replace($"{name} {vendorName}".Trim(), " ").ToLowerInvariant();
    }

    [GeneratedRegex(@"\s+")]
    private static partial Regex WhiteSpace();
}
