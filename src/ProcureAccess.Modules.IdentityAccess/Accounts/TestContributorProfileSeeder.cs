// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

using Microsoft.EntityFrameworkCore;
using ProcureAccess.Modules.IdentityAccess.Domain;
using ProcureAccess.Modules.IdentityAccess.Persistence;

namespace ProcureAccess.Modules.IdentityAccess.Accounts;

/// <summary>
/// The contributor profiles of the test directory (TESTING §6.3; S7-24, decision 3 (a)): the
/// pseudonyms the seeded entries are published under, one per kind. They are linked to no user —
/// the state of a profile whose account was deleted — so the development stack, which has no E2E
/// users, gets them too, and no account's data export changes. The host calls it through
/// <see cref="IdentityAccessModule.SeedTestContributorProfilesAsync"/> only in <c>Development</c>
/// and <c>E2E</c>; this class checks nothing about the environment.
/// </summary>
internal sealed class TestContributorProfileSeeder(IdentityAccessDbContext db, TimeProvider clock)
{
    /// <summary>
    /// The id of each profile in <paramref name="profiles"/>, in their order: an existing profile of
    /// the same name and kind without a user is used again (a second start), a missing one is
    /// created. A profile of that name with another kind or with a user belongs to someone else, and
    /// the seeder must not publish under it: it throws.
    /// </summary>
    public async Task<IReadOnlyList<Guid>> SeedAsync(
        IReadOnlyList<(string DisplayName, ContributorKind Kind)> profiles, CancellationToken cancellationToken)
    {
        var ids = new List<Guid>(profiles.Count);
        foreach (var (displayName, kind) in profiles)
        {
            // The unique index compares the normal form without case; so does this lookup, through
            // the column's collation.
            var name = ContributorProfile.NormalizeDisplayName(displayName);
            var existing = await db.ContributorProfiles
                .SingleOrDefaultAsync(p => p.DisplayName == name, cancellationToken);
            if (existing is null)
            {
                var profile = ContributorProfile.Create(displayName, kind, clock.GetUtcNow());
                db.ContributorProfiles.Add(profile);
                ids.Add(profile.Id);
                continue;
            }

            var linked = await db.UserContributorLinks.AnyAsync(l => l.ContributorProfileId == existing.Id, cancellationToken);
            if (existing.Kind != kind || linked)
            {
                throw new InvalidOperationException(
                    $"The test contributor profile '{displayName}' exists as another kind or with a user; " +
                    "the test directory is not published under it. Rename that profile or reset the database.");
            }

            ids.Add(existing.Id);
        }

        await db.SaveChangesAsync(cancellationToken);
        return ids;
    }
}
