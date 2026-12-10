// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

using System.Data;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using ProcureAccess.Modules.Directory.Domain;
using ProcureAccess.Modules.Directory.Identity;
using ProcureAccess.Modules.Directory.Persistence;

namespace ProcureAccess.Modules.Directory.Administration;

/// <summary>
/// The PlatformAdmin's merge of a duplicate product into its target (SPEC R-ADM-02, §8.31;
/// ARCHITECTURE §5.5, §7.2, ADR-005; PUB-07; S8-22b). The duplicate is marked
/// (<see cref="SoftwareProduct.MergeInto"/>), its own earlier duplicates follow it
/// (<see cref="SoftwareProduct.FollowMergeOf"/>), and the action is stored in the administration
/// log — one save. <b>No entry and no version is touched</b>: every read folds the duplicate's
/// entries into the target (<see cref="MergedProducts"/>).
/// </summary>
/// <remarks>
/// <para><b>Which target.</b> A target that is itself a merged duplicate means the product it was
/// merged into (the resolver, PUB-07) — the answer names the product the merge ended at. A
/// product is never merged into itself, and only once: a merge cannot be undone
/// (<c>admin.merge.note</c>).</para>
/// <para><b>Two merges at once</b> — A into B while B goes into C — must not leave a stored
/// chain. The merge runs in a serializable transaction: PostgreSQL then refuses one of the two,
/// and the retrying execution strategy runs it again on the new state. A merge that still cannot
/// run answers <see cref="ProductMergeOutcome.Busy"/>. No raw SQL and no row lock is needed.</para>
/// </remarks>
internal sealed class ProductMergeAdministration(DirectoryDbContext db, ProductIdentityResolver resolver, TimeProvider time)
{
    public async Task<ProductMergeResult> MergeAsync(
        Guid duplicateId, Guid targetId, string administratorUserId, CancellationToken cancellationToken)
    {
        var strategy = db.Database.CreateExecutionStrategy();
        try
        {
            return await strategy.ExecuteAsync(
                async ct =>
                {
                    // A retry starts from the database, not from what the failed attempt tracked.
                    db.ChangeTracker.Clear();
                    await using var transaction = await db.Database.BeginTransactionAsync(IsolationLevel.Serializable, ct);
                    var result = await MergeOnceAsync(duplicateId, targetId, administratorUserId, ct);
                    if (result.Outcome == ProductMergeOutcome.Merged)
                    {
                        await transaction.CommitAsync(ct);
                    }

                    return result;
                },
                cancellationToken);
        }
        catch (Exception exception) when (IsSerializationFailure(exception))
        {
            db.ChangeTracker.Clear();
            return new ProductMergeResult(ProductMergeOutcome.Busy);
        }
    }

    private async Task<ProductMergeResult> MergeOnceAsync(
        Guid duplicateId, Guid targetId, string administratorUserId, CancellationToken cancellationToken)
    {
        var duplicate = await db.SoftwareProducts.SingleOrDefaultAsync(p => p.Id == duplicateId, cancellationToken);
        if (duplicate is null)
        {
            return new ProductMergeResult(ProductMergeOutcome.NotFound);
        }

        var target = await resolver.ResolveAsync(targetId, cancellationToken);
        if (target is null)
        {
            return new ProductMergeResult(ProductMergeOutcome.TargetUnknown);
        }

        // Also a target that is a duplicate of this product: it resolves to this product.
        if (target.Id == duplicate.Id)
        {
            return new ProductMergeResult(ProductMergeOutcome.TargetIsTheProduct);
        }

        if (duplicate.MergedIntoId is not null)
        {
            return new ProductMergeResult(ProductMergeOutcome.AlreadyMerged);
        }

        duplicate.MergeInto(target);
        var earlierDuplicates = await db.SoftwareProducts.Where(p => p.MergedIntoId == duplicate.Id).ToListAsync(cancellationToken);
        foreach (var earlier in earlierDuplicates)
        {
            earlier.FollowMergeOf(duplicate);
        }

        db.AdministrationLog.Add(
            AdministrationLogEntry.ProductMerged(duplicate.Id, target.Id, administratorUserId, time.GetUtcNow()));
        await db.SaveChangesAsync(cancellationToken);
        return new ProductMergeResult(ProductMergeOutcome.Merged, target.Id);
    }

    /// <summary>PostgreSQL's refusal of a serializable transaction (40001), also after the strategy gave up retrying it.</summary>
    private static bool IsSerializationFailure(Exception exception)
    {
        for (var current = exception; current is not null; current = current.InnerException)
        {
            if (current is PostgresException { SqlState: PostgresErrorCodes.SerializationFailure })
            {
                return true;
            }
        }

        return false;
    }
}

/// <summary>How a merge ended.</summary>
internal enum ProductMergeOutcome
{
    Merged,

    /// <summary>The product to merge is not stored.</summary>
    NotFound,

    /// <summary>The target is not stored.</summary>
    TargetUnknown,

    /// <summary>The target is the product itself, or one of its own duplicates.</summary>
    TargetIsTheProduct,

    /// <summary>The product is merged into another already.</summary>
    AlreadyMerged,

    /// <summary>Another merge of these products ran at the same time.</summary>
    Busy,
}

/// <param name="TargetProductId">The product the merge ended at, for <see cref="ProductMergeOutcome.Merged"/>.</param>
internal sealed record ProductMergeResult(ProductMergeOutcome Outcome, Guid? TargetProductId = null);
