// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using ProcureAccess.Modules.Catalog.Contracts;
using ProcureAccess.Modules.Directory.Contracts;
using ProcureAccess.Modules.Directory.Identity;
using ProcureAccess.Modules.Directory.Persistence;
using ProcureAccess.Modules.Directory.Publication;
using ProcureAccess.Modules.Directory.Withdrawal;

namespace ProcureAccess.Modules.Directory.Seeding;

/// <summary>
/// Publishes <see cref="TestDirectoryData"/> (TESTING §6.3; S7-24) — through
/// <see cref="ProductIdentityResolver"/> and <see cref="PublishedEntryFactory"/> only, as a write
/// path would, so the seeded entries obey every rule the factory enforces (PUB-01, PUB-02, ARC-07).
/// The host calls it through <see cref="DirectoryModule.SeedTestEntriesAsync"/> only in
/// <c>Development</c> and <c>E2E</c> (SEC-06); this class checks nothing about the environment.
/// </summary>
/// <remarks>
/// <para><b>Dates</b> (decision S7-24 2 (a)): the factory and the resolver get a clock of their own
/// that stands at the day of each version, so the entries have the fixed past dates of the data and
/// the sort by „zuletzt veröffentlicht“ has something to sort. Nothing else reads that clock.</para>
/// <para><b>Second start:</b> each version has a request id made from its entry's key and number,
/// and a hash of its request, so the factory answers <c>Replayed</c> and stores nothing again
/// (PUB-06). A product is found again by its name and vendor. A version whose data changed since it
/// was stored is a <c>RequestConflict</c>: it is logged and skipped, the database keeps the old
/// one. A request the factory rejects is a mistake in the data and stops the start.</para>
/// <para><b>Withdrawn entries (S8-11):</b> an entry with <see cref="TestEntry.WithdrawnOn"/> is
/// published like the others and then withdrawn through <see cref="EntryWithdrawal"/>, the service
/// behind the withdrawal endpoint, on that day of the same clock — a report with its content purge.</para>
/// <para><b>Candidates:</b> a workspace publication names no candidate product (decision S7-24
/// 5 (a)): no project is seeded, as after the candidate was removed.</para>
/// </remarks>
internal sealed class TestDirectorySeeder(
    DirectoryDbContext db,
    ICatalogSelectionResolver catalog,
    ProductIdentitySettings identitySettings,
    ILogger<TestDirectorySeeder> logger,
    ILogger<EntryWithdrawal> withdrawalLogger)
{
    /// <summary>Days between a seeded test and the publication of its evidence, when the data names no test day.</summary>
    private const int DaysFromTestToPublication = 14;

    private static readonly Fulfillment[] Scale =
    [
        Fulfillment.Fulfilled,
        Fulfillment.SlightRestriction,
        Fulfillment.Restriction,
        Fulfillment.Barrier,
        Fulfillment.Blockade,
        Fulfillment.NotApplicable,
    ];

    private readonly Dictionary<string, IReadOnlyList<PublicationScopeCriterion>> _scopes = [];

    /// <summary>Publishes the data; returns how many versions ended in each outcome (empty when the release is not stored).</summary>
    public async Task<IReadOnlyDictionary<PublicationOutcome, int>> SeedAsync(
        string releaseVersion,
        IReadOnlyDictionary<TestPublisher, Guid> profiles,
        CancellationToken cancellationToken)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(releaseVersion);
        ArgumentNullException.ThrowIfNull(profiles);

        var clock = new SeedClock();
        var resolver = new ProductIdentityResolver(db, identitySettings, clock);
        var factory = new PublishedEntryFactory(db, clock);
        var withdrawal = new EntryWithdrawal(db, clock, withdrawalLogger);
        var outcomes = new Dictionary<PublicationOutcome, int>();

        foreach (var product in TestDirectoryData.Products)
        {
            foreach (var entry in product.Entries)
            {
                Guid? entryId = null;
                for (var index = 0; index < entry.Versions.Count; index++)
                {
                    var version = entry.Versions[index];
                    clock.Now = new DateTimeOffset(version.PublishedOn.ToDateTime(new TimeOnly(9, 0)), TimeSpan.Zero);
                    var scope = await ScopeOfAsync(releaseVersion, version, cancellationToken);
                    if (scope is null)
                    {
                        logger.LogWarning(
                            "Test directory not seeded: the catalog release {Version} is not stored", releaseVersion);
                        return new Dictionary<PublicationOutcome, int>();
                    }

                    var softwareProduct = await ProductOfAsync(product, resolver, cancellationToken);
                    var request = RequestOf(entry, index, version, softwareProduct, profiles[entry.Publisher], releaseVersion, scope, entryId);
                    var result = await factory.PublishAsync(request, cancellationToken);
                    outcomes[result.Outcome] = outcomes.GetValueOrDefault(result.Outcome) + 1;

                    if (result.Outcome is PublicationOutcome.Published or PublicationOutcome.Replayed)
                    {
                        entryId = result.PublishedEntryId;
                        continue;
                    }

                    // Nothing of this attempt may be saved with the next one (a new product identity).
                    db.ChangeTracker.Clear();
                    if (result.Outcome == PublicationOutcome.Rejected)
                    {
                        throw new InvalidOperationException(
                            $"The test directory entry '{entry.Key}' version {index + 1} breaks a publication rule: " +
                            string.Join(", ", result.Errors.Select(e => $"{e.Rule} ({e.Path})")));
                    }

                    logger.LogWarning(
                        "Test directory entry {EntryKey} version {VersionNumber} differs from the one stored before and is skipped; " +
                        "reset the database to seed the current data",
                        entry.Key,
                        index + 1);
                    entryId = null;
                    break;
                }

                if (entry.WithdrawnOn is { } withdrawnOn && entryId is { } withdrawnId)
                {
                    // Through the withdrawal of the directory, as its endpoint does (MOD-04, PRV-10);
                    // on a second start the entry is withdrawn already and nothing changes.
                    clock.Now = new DateTimeOffset(withdrawnOn.ToDateTime(new TimeOnly(9, 0)), TimeSpan.Zero);
                    var outcome = await withdrawal.WithdrawAsync(withdrawnId, cancellationToken);
                    if (outcome is not (WithdrawalOutcome.Withdrawn or WithdrawalOutcome.AlreadyWithdrawn))
                    {
                        throw new InvalidOperationException($"The test directory entry '{entry.Key}' could not be withdrawn: {outcome}.");
                    }
                }
            }
        }

        await MergeDuplicatesAsync(cancellationToken);

        logger.LogInformation(
            "Test directory seeded on release {Version}: {Published} versions published, {Replayed} stored before, {Conflicts} skipped",
            releaseVersion,
            outcomes.GetValueOrDefault(PublicationOutcome.Published),
            outcomes.GetValueOrDefault(PublicationOutcome.Replayed),
            outcomes.GetValueOrDefault(PublicationOutcome.RequestConflict));
        return outcomes;
    }

    /// <summary>
    /// The request of <paramref name="version"/>: the stated values, the first
    /// <see cref="TestVersion.Assessed"/> criteria of the scope with a value they allow, its id and
    /// its hash.
    /// </summary>
    internal static PublicationRequest RequestOf(
        TestEntry entry,
        int index,
        TestVersion version,
        Guid softwareProductId,
        Guid contributorProfileId,
        string releaseVersion,
        IReadOnlyList<PublicationScopeCriterion> scope,
        Guid? republishedEntryId)
    {
        var isReport = entry.Origin == OriginKind.DirectContribution;
        var assessments = new List<PublicationAssessment>();
        foreach (var (criterion, position) in scope.Take(version.Assessed).Select((c, i) => (c, i)))
        {
            if (ValueFor(criterion, position + version.Offset) is { } value)
            {
                assessments.Add(new PublicationAssessment(criterion.CriterionRevisionId, value));
            }
        }

        // A report without a stated value has no scope (C54); a test result always has one.
        var hasScope = !isReport || assessments.Count > 0;
        var testDay = version.PublishedOn.AddDays(-DaysFromTestToPublication);
        var request = new PublicationRequest
        {
            OriginKind = entry.Origin,
            SoftwareProductId = softwareProductId,
            ContributorProfileId = contributorProfileId,
            CatalogReleaseVersion = releaseVersion,
            ClientRequestId = RequestIdOf(entry.Key, index),
            RequestHash = ReadOnlyMemory<byte>.Empty,
            RepublishedEntryId = republishedEntryId,
            WasTested = version.WasTested,
            AppTypeKeys = version.AppTypes,
            UseCaseTemplateKeys = version.UseCases,
            Scope = hasScope ? scope : null,
            Assessments = assessments,
            TestEvidences = [.. version.Evidences.Select(e => e with { TestDate = e.TestDate ?? testDay })],
            ExperienceReport = version.Report,
            Consent = version.Consent,
        };
        return request with { RequestHash = HashOf(request) };
    }

    /// <summary>The request id of version <paramref name="index"/> of the entry <paramref name="key"/>: the same on every start.</summary>
    internal static Guid RequestIdOf(string key, int index) =>
        new(SHA256.HashData(Encoding.UTF8.GetBytes($"S7-24 test directory/{key}/{index + 1}")).AsSpan(0, 16));

    /// <summary>A value <paramref name="criterion"/> allows, from the scale at <paramref name="start"/> on; <c>null</c> when it allows none.</summary>
    private static Fulfillment? ValueFor(PublicationScopeCriterion criterion, int start)
    {
        for (var step = 0; step < Scale.Length; step++)
        {
            var value = Scale[(start + step) % Scale.Length];
            if (criterion.AllowedRatings.Contains(value))
            {
                return value;
            }
        }

        return null;
    }

    /// <summary>SHA-256 of the request as JSON, without its hash: what a write path computes from the body.</summary>
    private static byte[] HashOf(PublicationRequest request) =>
        SHA256.HashData(JsonSerializer.SerializeToUtf8Bytes(request with { RequestHash = ReadOnlyMemory<byte>.Empty }));

    /// <summary>The requirement criteria of the version's context; <c>null</c> when the release is not stored.</summary>
    private async Task<IReadOnlyList<PublicationScopeCriterion>?> ScopeOfAsync(
        string releaseVersion, TestVersion version, CancellationToken cancellationToken)
    {
        var key = $"{string.Join(',', version.AppTypes)}|{string.Join(',', version.ProductParts)}";
        if (_scopes.TryGetValue(key, out var cached))
        {
            return cached;
        }

        if (version.AppTypes.Count == 0)
        {
            return _scopes[key] = [];
        }

        var result = await catalog.ResolveAsync(
            releaseVersion,
            new CatalogSelectionQuery(null, [.. version.AppTypes], [.. version.ProductParts], []),
            cancellationToken);
        switch (result.Outcome)
        {
            case CatalogSelectionOutcome.Resolved:
                return _scopes[key] =
                [
                    .. result.Selection!.Criteria
                        .Where(c => c.Kind == CriterionKind.Requirement)
                        .Select(ScopeRatings.ScopeCriterionOf),
                ];
            case CatalogSelectionOutcome.ReleaseNotFound:
                return null;
            default:
                throw new InvalidOperationException(
                    $"The test directory context {key} is no selection of release {releaseVersion}: {result.Outcome}.");
        }
    }

    /// <summary>The stored product of this name and vendor, or a new identity that the factory saves with the entry.</summary>
    private async Task<Guid> ProductOfAsync(TestProduct product, ProductIdentityResolver resolver, CancellationToken cancellationToken)
    {
        var storedId = await db.SoftwareProducts.AsNoTracking()
            .Where(p => p.Name == product.Name && p.VendorName == product.VendorName)
            .OrderBy(p => p.CreatedAt)
            .Select(p => (Guid?)p.Id)
            .FirstOrDefaultAsync(cancellationToken);
        if (storedId is { } id && product.MergedInto is not null)
        {
            // A duplicate of the data keeps its own entries on every start: they are replayed under
            // the product they were published for, which is merged afterwards (S8-22b).
            return id;
        }

        if (storedId is { } known && await resolver.ResolveAsync(known, cancellationToken) is { } resolved)
        {
            // A merged duplicate is published under its target, as a write path does (S7-23).
            return resolved.Id;
        }

        return resolver.Create(product.Name, product.VendorName, product.WebsiteUrl).Id;
    }

    /// <summary>
    /// Marks the products of the data that are duplicates (<see cref="TestProduct.MergedInto"/>) as
    /// merged into their target, by the entity's merge rule as the PlatformAdmin's merge does
    /// (S8-22b) — without the administration log, which records what a person did. On a second
    /// start they are merged already and nothing changes.
    /// </summary>
    private async Task MergeDuplicatesAsync(CancellationToken cancellationToken)
    {
        foreach (var product in TestDirectoryData.Products)
        {
            if (product.MergedInto is not { } into)
            {
                continue;
            }

            var duplicate = await StoredAsync(product.Name, product.VendorName, cancellationToken);
            var target = await StoredAsync(into.Name, into.VendorName, cancellationToken);
            if (duplicate is null || target is null)
            {
                throw new InvalidOperationException($"The test directory product '{product.Name}' or its merge target is not stored.");
            }

            if (duplicate.MergedIntoId is null)
            {
                duplicate.MergeInto(target);
            }
        }

        await db.SaveChangesAsync(cancellationToken);

        Task<Domain.SoftwareProduct?> StoredAsync(string name, string? vendorName, CancellationToken ct) =>
            db.SoftwareProducts
                .Where(p => p.Name == name && p.VendorName == vendorName)
                .OrderBy(p => p.CreatedAt)
                .FirstOrDefaultAsync(ct);
    }

    /// <summary>The clock of the factory and the resolver while seeding: it stands where the seeder sets it.</summary>
    private sealed class SeedClock : TimeProvider
    {
        public DateTimeOffset Now { get; set; }

        public override DateTimeOffset GetUtcNow() => Now;
    }
}
