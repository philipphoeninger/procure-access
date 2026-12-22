// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

using Microsoft.EntityFrameworkCore;
using ProcureAccess.Modules.Directory.Domain;
using ProcureAccess.Modules.Directory.Persistence;

namespace ProcureAccess.Tests.Integration.Infrastructure;

/// <summary>
/// The merge of a stored duplicate product into a stored target, for tests about what happens to
/// links and entries made <b>before</b> the merge (S9-04; #562, #590). It marks the duplicate as
/// the PlatformAdmin's action does (<see cref="SoftwareProduct.MergeInto"/>, SPEC §8.31) and
/// touches nothing else; the action itself is tested in <c>ProductMergeTests</c>.
/// </summary>
internal static class ProductMerges
{
    public static async Task MergeAsync(string connectionString, Guid duplicateId, Guid targetId, CancellationToken cancellationToken)
    {
        await using var directory = new DirectoryDbContext(
            new DbContextOptionsBuilder<DirectoryDbContext>().UseNpgsql(connectionString).Options);
        var duplicate = await directory.SoftwareProducts.SingleAsync(p => p.Id == duplicateId, cancellationToken);
        duplicate.MergeInto(await directory.SoftwareProducts.SingleAsync(p => p.Id == targetId, cancellationToken));
        await directory.SaveChangesAsync(cancellationToken);
    }
}
