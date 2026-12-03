// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

using Microsoft.EntityFrameworkCore;
using ProcureAccess.Modules.IdentityAccess.Contracts.Contributors;
using ProcureAccess.Modules.IdentityAccess.Domain;
using ProcureAccess.Modules.IdentityAccess.Persistence;

namespace ProcureAccess.Modules.IdentityAccess.Contributors;

/// <inheritdoc cref="IContributorProfiles"/>
/// <remarks>Reads the profile table only — never <see cref="UserContributorLink"/> (PRV-04).</remarks>
internal sealed class ContributorProfiles(IdentityAccessDbContext db) : IContributorProfiles
{
    public async Task<IReadOnlyDictionary<Guid, PublicContributor>> GetAsync(
        IReadOnlyCollection<Guid> profileIds, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(profileIds);
        if (profileIds.Count == 0)
        {
            return new Dictionary<Guid, PublicContributor>();
        }

        var ids = profileIds.Distinct().ToList();
        var profiles = await db.ContributorProfiles.AsNoTracking()
            .Where(p => ids.Contains(p.Id))
            .Select(p => new { p.Id, p.DisplayName, p.Kind })
            .ToListAsync(cancellationToken);
        return profiles.ToDictionary(p => p.Id, p => new PublicContributor(p.DisplayName, KindOf(p.Kind)));
    }

    internal static PublicContributorKind KindOf(ContributorKind kind) => kind switch
    {
        ContributorKind.Individual => PublicContributorKind.Individual,
        ContributorKind.Institution => PublicContributorKind.Institution,
        ContributorKind.Vendor => PublicContributorKind.Vendor,
        ContributorKind.Auditor => PublicContributorKind.Auditor,
        _ => throw new ArgumentOutOfRangeException(nameof(kind), kind, "Unknown contributor kind."),
    };
}
