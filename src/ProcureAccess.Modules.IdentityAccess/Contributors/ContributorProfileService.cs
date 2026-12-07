// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

using Microsoft.EntityFrameworkCore;
using Npgsql;
using ProcureAccess.Modules.IdentityAccess.Domain;
using ProcureAccess.Modules.IdentityAccess.Persistence;

namespace ProcureAccess.Modules.IdentityAccess.Contributors;

/// <summary>
/// The signed-in user's own contributor profiles (SPEC R-CTR-01; ARCHITECTURE §5.2; S8-12): list
/// and create. It is the one place besides the account's data export that reads
/// <see cref="UserContributorLink"/>, and it answers profiles only — never a user (PRV-04).
/// </summary>
/// <remarks>
/// It reads no organisation membership (PUB-04): contributing needs an account, not an
/// organisation. It writes no log line, so no user id meets a profile id in the logs (PRV-04).
/// </remarks>
internal sealed class ContributorProfileService(IdentityAccessDbContext db, TimeProvider clock)
{
    /// <summary>The profiles of <paramref name="userId"/>, oldest first.</summary>
    public async Task<IReadOnlyList<ContributorProfile>> ListOfAsync(string userId, CancellationToken cancellationToken)
    {
        var profiles = await (from link in db.UserContributorLinks.AsNoTracking()
                              where link.UserId == userId
                              join profile in db.ContributorProfiles.AsNoTracking() on link.ContributorProfileId equals profile.Id
                              select profile).ToListAsync(cancellationToken);
        return [.. profiles.OrderBy(p => p.CreatedAt).ThenBy(p => p.DisplayName, StringComparer.Ordinal)];
    }

    /// <summary>
    /// Creates a profile of <paramref name="userId"/> with its link in one transaction.
    /// <paramref name="displayName"/> is valid input of <see cref="ContributorProfile.Create"/>,
    /// which stores its normal form. <c>null</c> when a profile of that name exists — of any user,
    /// also of this one: the answer does not say whose.
    /// </summary>
    public async Task<ContributorProfile?> CreateAsync(
        string userId, string displayName, ContributorKind kind, CancellationToken cancellationToken)
    {
        var profile = ContributorProfile.Create(displayName, kind, clock.GetUtcNow());

        // The column's collation compares without case and composition, as the unique index does.
        var name = profile.DisplayName;
        if (await db.ContributorProfiles.AnyAsync(p => p.DisplayName == name, cancellationToken))
        {
            return null;
        }

        db.ContributorProfiles.Add(profile);
        db.UserContributorLinks.Add(UserContributorLink.Create(userId, profile));
        try
        {
            await db.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException exception) when (exception.InnerException is PostgresException
        {
            SqlState: PostgresErrorCodes.UniqueViolation,
            ConstraintName: DisplayNameIndex,
        })
        {
            // Two requests for one name at the same moment: the unique index decided.
            db.ChangeTracker.Clear();
            return null;
        }

        return profile;
    }

    /// <summary>The unique index of the display name (migration <c>AddContributorProfiles</c>).</summary>
    internal const string DisplayNameIndex = "IX_ContributorProfiles_DisplayName";
}
