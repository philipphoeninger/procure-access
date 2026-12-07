// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

using System.Text.Json.Serialization;

namespace ProcureAccess.Modules.Workspace.Publication;

// Body and answer of the publication endpoint (SPEC §8.19; S8-10). Internal like the endpoint.
// An unknown member of the body is refused — also `channel`: a workspace publication is always
// „Unabhängige Angaben“, and nothing a client sends can say otherwise (PUB-09, D16).

/// <param name="ContributorProfileId">One of the caller's contributor profiles (SPEC §8.18).</param>
/// <param name="ProductIdentity">
/// Which product the entry is about; not read when the candidate is linked to a product or has an
/// entry already (R-PUB-03).
/// </param>
/// <param name="ClientRequestId">The id of the form instance (PUB-06).</param>
[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
internal sealed record PublicationBody(Guid? ContributorProfileId, ProductIdentityBody? ProductIdentity, Guid? ClientRequestId);

/// <summary>Exactly one of the two: a product of the directory, or a new one made from the candidate's name, vendor and website.</summary>
[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
internal sealed record ProductIdentityBody(Guid? SoftwareProductId, bool? CreateNew);

/// <summary>
/// What was published: the public ids of the product and the entry, the number of the version
/// and its moment. Nothing of the profile and nothing of the workspace.
/// </summary>
internal sealed record PublicationResponse(Guid SoftwareProductId, Guid EntryId, int VersionNumber, DateTimeOffset PublishedAt);
