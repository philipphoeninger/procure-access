// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

namespace ProcureAccess.Modules.Directory.Contracts;

/// <summary>
/// The crossing from a workspace into the directory (ARCHITECTURE §4.3, §4.4 Flow B; S8-10): the
/// Workspace module hands over what a candidate product states, already in its public form, and
/// the Directory module — which implements this — decides the product identity, finds the entry
/// of the candidate and stores the version through <c>PublishedEntryFactory</c>. Workspace never
/// sees an entity of the directory, and the directory never reads a workspace table.
/// </summary>
public interface IPublicationGateway
{
    /// <summary>
    /// Publishes <paramref name="statement"/> as the first version of a new entry, or as the next
    /// version of the entry its candidate (<see cref="PublicationRequest.SourceCandidateProductId"/>)
    /// already has and that is not withdrawn (C55).
    /// </summary>
    /// <param name="statement">
    /// A request of <see cref="OriginKind.WorkspacePublication"/> with its candidate. Its
    /// <see cref="PublicationRequest.SoftwareProductId"/> and
    /// <see cref="PublicationRequest.RepublishedEntryId"/> are not read: the gateway sets both.
    /// </param>
    /// <param name="product">
    /// Which product a new entry is about; not read for a republication, which keeps the product
    /// of its entry.
    /// </param>
    /// <returns>
    /// The factory's result. The gateway's own refusals are <see cref="PublicationOutcome.Rejected"/>
    /// too: <see cref="PublicationRule.ProductUnknown"/> for a missing or unknown product,
    /// <see cref="PublicationRule.EntryOfAnotherProfile"/> for an entry published under another
    /// profile (PUB-15) and <see cref="PublicationRule.EntryBusy"/> while another request changes
    /// the entry.
    /// </returns>
    Task<WorkspacePublicationResult> PublishAsync(
        PublicationRequest statement, ProductIdentityChoice product, CancellationToken cancellationToken);
}

/// <summary>
/// The product a new entry is about (SPEC R-PUB-03): a stored identity the user chose or the
/// candidate is linked to, or a new one. Exactly one of the two is set; with neither the gateway
/// answers <see cref="PublicationRule.ProductUnknown"/>.
/// </summary>
/// <param name="SoftwareProductId">A stored product; one merged into another means its target.</param>
/// <param name="NewProduct">The identity to create with the entry.</param>
public sealed record ProductIdentityChoice(Guid? SoftwareProductId = null, NewProductIdentity? NewProduct = null);

/// <summary>
/// What a new product identity says: name, vendor and website — public as soon as the entry is
/// stored, and nothing else of a candidate (ADR-005).
/// </summary>
public sealed record NewProductIdentity(string Name, string? VendorName, string? WebsiteUrl);

/// <summary>What became of a publication from a workspace.</summary>
/// <param name="Publication">The outcome with the entry, the version and the broken rules.</param>
/// <param name="SoftwareProductId">
/// The product the directory shows the entry under, for <see cref="PublicationOutcome.Published"/>
/// and <see cref="PublicationOutcome.Replayed"/> — for an entry of a merged duplicate the merge
/// target (S9-04): a candidate without a link keeps it as its link.
/// </param>
/// <param name="PublishedAt">When the version was stored, for the same two outcomes.</param>
public sealed record WorkspacePublicationResult(
    PublicationResult Publication, Guid? SoftwareProductId = null, DateTimeOffset? PublishedAt = null);
