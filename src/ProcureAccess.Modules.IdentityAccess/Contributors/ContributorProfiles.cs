// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using ProcureAccess.Modules.IdentityAccess.Contracts.Contributors;
using ProcureAccess.Modules.IdentityAccess.Domain;
using ProcureAccess.Modules.IdentityAccess.Persistence;

namespace ProcureAccess.Modules.IdentityAccess.Contributors;

/// <inheritdoc cref="IContributorProfiles"/>
/// <remarks>
/// The directory's read touches the profile table only. <see cref="UserContributorLink"/> is read for one
/// question alone — which profiles are the caller's own — and nothing of it is returned (PRV-04).
/// </remarks>
internal sealed class ContributorProfiles(IdentityAccessDbContext db) : IContributorProfiles, ICallerContributorProfiles
{
    public async Task<bool> IsOfCallerAsync(ClaimsPrincipal caller, Guid profileId, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(caller);
        return caller.FindFirstValue(ClaimTypes.NameIdentifier) is { } callerId
            && await db.UserContributorLinks.AsNoTracking()
                .AnyAsync(link => link.ContributorProfileId == profileId && link.UserId == callerId, cancellationToken);
    }

    public async Task<IReadOnlyDictionary<Guid, PublicContributor>> OfCallerAsync(
        ClaimsPrincipal caller, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(caller);
        if (caller.FindFirstValue(ClaimTypes.NameIdentifier) is not { } callerId)
        {
            return new Dictionary<Guid, PublicContributor>();
        }

        var profiles = await db.UserContributorLinks.AsNoTracking()
            .Where(link => link.UserId == callerId)
            .Join(db.ContributorProfiles, link => link.ContributorProfileId, p => p.Id, (_, p) => new { p.Id, p.DisplayName, p.Kind })
            .ToListAsync(cancellationToken);
        return profiles.ToDictionary(p => p.Id, p => new PublicContributor(p.DisplayName, KindOf(p.Kind)));
    }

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
