// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

namespace ProcureAccess.Modules.IdentityAccess.Contracts.Contributors;

/// <summary>
/// What the directory shows of the contributor profile a statement was published under
/// (ARCHITECTURE §5.2, §7.3; UX K3 „veröffentlicht von …“; S7-27): the pseudonym and its
/// self-declared kind. Both are public by design — they are what a profile is for.
/// </summary>
/// <remarks>
/// <b>Never a user (PRV-04).</b> This contract knows profiles by their id only. It has no method
/// that takes or returns a user, and none may be added: which account owns a profile is the
/// restricted link inside IdentityAccess, and no other module learns it.
/// </remarks>
public interface IContributorProfiles
{
    /// <summary>
    /// The public face of <paramref name="profileIds"/> in one query. An unknown id is missing from
    /// the answer.
    /// </summary>
    Task<IReadOnlyDictionary<Guid, PublicContributor>> GetAsync(
        IReadOnlyCollection<Guid> profileIds, CancellationToken cancellationToken);
}

/// <summary>A contributor as the directory names it: display name and kind, no id of anything.</summary>
public sealed record PublicContributor(string DisplayName, PublicContributorKind Kind);

/// <summary>The self-declared, unverified kind of a contributor profile (SPEC R-CTR-01).</summary>
public enum PublicContributorKind
{
    Individual = 1,
    Institution = 2,
    Vendor = 3,
    Auditor = 4,
}
