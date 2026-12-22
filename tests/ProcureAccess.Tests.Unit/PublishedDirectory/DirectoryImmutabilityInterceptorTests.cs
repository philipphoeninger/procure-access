// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using ProcureAccess.Modules.Directory.Contracts;
using ProcureAccess.Modules.Directory.Domain;
using ProcureAccess.Modules.Directory.Persistence;
using ProcureAccess.Tests.Shared.Builders.PublishedDirectory;
using Shouldly;
using Xunit;
using static ProcureAccess.Tests.Shared.Builders.PublishedDirectory.DirectoryData;

namespace ProcureAccess.Tests.Unit.PublishedDirectory;

/// <summary>
/// PUB-13, versions part (ARCHITECTURE §5.5, C56, C66; S7-21): the rules of
/// <see cref="DirectoryImmutabilityInterceptor"/> on the change tracker alone. The context has the
/// real model and the real interceptor but never connects: a second interceptor ends every save
/// that was not refused. The same attempts against PostgreSQL are in the integration tests.
/// </summary>
public class DirectoryImmutabilityInterceptorTests
{
    public static TheoryData<string> VersionTypes =>
        [.. DirectoryImmutabilityInterceptor.ImmutableTypes.Select(t => t.Name).Order(StringComparer.Ordinal)];

    /// <summary>
    /// The guarded types are the version and everything that hangs on it in the model. A new child
    /// type (e.g. the conformance report of step 7) fails here until it is guarded too.
    /// </summary>
    [Fact(DisplayName = "INV:PUB-13 " + nameof(ImmutableTypes_ComparedWithTheModel_AreTheVersionAndAllItsChildren))]
    [Trait("Invariant", "PUB-13")]
    public void ImmutableTypes_ComparedWithTheModel_AreTheVersionAndAllItsChildren()
    {
        using var db = NewContext();

        var children = db.Model.GetEntityTypes()
            .Where(e => e.GetForeignKeys().Any(k => k.PrincipalEntityType.ClrType == typeof(PublishedEntryVersion)))
            .Select(e => e.ClrType);

        DirectoryImmutabilityInterceptor.ImmutableTypes
            .ShouldBe([typeof(PublishedEntryVersion), .. children], ignoreOrder: true);
        DirectoryImmutabilityInterceptor.ImmutableTypes.Count.ShouldBe(7);
        DirectoryImmutabilityInterceptor.ImmutableTypes.ShouldNotContain(typeof(PublishedEntry));
    }

    [Theory(DisplayName = "INV:PUB-13 " + nameof(StoredRow_OfEveryVersionType_CannotBeChanged))]
    [Trait("Invariant", "PUB-13")]
    [MemberData(nameof(VersionTypes))]
    public async Task StoredRow_OfEveryVersionType_CannotBeChanged(string typeName)
    {
        using var db = NewContext();
        var row = StoredRow(db, typeName);
        db.Entry(row).State = EntityState.Modified;

        var refused = Should.Throw<PublishedVersionChangeException>(() => db.SaveChanges());

        refused.Message.ShouldContain(typeName);
        await Should.ThrowAsync<PublishedVersionChangeException>(() => db.SaveChangesAsync(TestContext.Current.CancellationToken));
    }

    [Theory(DisplayName = "INV:PUB-13 " + nameof(StoredRow_OfEveryVersionType_CannotBeDeletedAlsoNotInAPurge))]
    [Trait("Invariant", "PUB-13")]
    [MemberData(nameof(VersionTypes))]
    public void StoredRow_OfEveryVersionType_CannotBeDeletedAlsoNotInAPurge(string typeName)
    {
        using var db = NewContext();
        var row = StoredRow(db, typeName);
        if (row is PublishedEntryVersion version)
        {
            // Tracked alone, as a query without Include loads it. With its children tracked, EF
            // refuses the delete itself, before the interceptor: no relationship of a version cascades.
            db.ChangeTracker.Clear();
            db.Entry(version).State = EntityState.Unchanged;
        }

        db.Remove(row);

        Should.Throw<PublishedVersionChangeException>(() => db.SaveChanges()).Message.ShouldContain(typeName);
        using (db.BeginContentPurge())
        {
            Should.Throw<PublishedVersionChangeException>(() => db.SaveChanges());
        }
    }

    [Fact(DisplayName = "INV:PUB-13 " + nameof(StoredVersion_DeletedWithItsChildrenTracked_IsRefusedByTheModelItself))]
    [Trait("Invariant", "PUB-13")]
    public void StoredVersion_DeletedWithItsChildrenTracked_IsRefusedByTheModelItself()
    {
        using var db = NewContext();
        var published = Stored(db, APublishedEntry());

        // Restrict on every relationship: the children are neither deleted nor orphaned with it.
        // EF says so at Remove or at the save, depending on when it looks at the children.
        Should.Throw<InvalidOperationException>(() =>
        {
            db.Remove(published.Version);
            db.SaveChanges();
        });
    }

    [Fact(DisplayName = "INV:PUB-13 " + nameof(NewVersionWithItsChildren_AndTheEntryMovedToIt_AreSaved))]
    [Trait("Invariant", "PUB-13")]
    public void NewVersionWithItsChildren_AndTheEntryMovedToIt_AreSaved()
    {
        using var db = NewContext();
        var builder = AVendorPublication();
        var published = Stored(db, builder);
        var second = builder.BuildNextVersion(published, versionNumber: 2, DefaultPublishedAt.AddDays(1));

        db.Add(second);
        published.Entry.ShowVersion(second);

        Should.NotThrow(() => db.SaveChanges());
        db.Entry(published.Entry).Property(e => e.CurrentVersionId).IsModified.ShouldBeTrue("the entry is not a version: it moves");
    }

    [Fact(DisplayName = "INV:PUB-13 " + nameof(StoredVersion_ChildAddedLater_IsRefusedForEveryKindOfChild))]
    [Trait("Invariant", "PUB-13")]
    public void StoredVersion_ChildAddedLater_IsRefusedForEveryKindOfChild()
    {
        Action<PublishedEntryVersion>[] additions =
        [
            v => v.AddAssessment(99, Fulfillment.Fulfilled),
            v => v.AddTestEvidence(new PublishedTestEvidenceFacts(TestKind.Own)),
            v => v.AttachConsent("Erika Beispiel", "Beispiel GmbH", DefaultPublishedAt, null),
            v => v.AttachExperienceReport("Bericht", null, null, DefaultPublishedAt, "2026-1"),
        ];
        foreach (var add in additions)
        {
            using var db = NewContext();
            var published = Stored(db, APublishedEntry());
            add(published.Version);

            Should.Throw<PublishedVersionChangeException>(() => db.SaveChanges()).Message.ShouldContain("stored version");
        }

        // A context row built for a stored version directly, as only code around the entity could.
        using var context = NewContext();
        var stored = Stored(context, APublishedEntry());
        context.Add(new PublishedEntryAppType(stored.Version.Id, "desktop"));
        Should.Throw<PublishedVersionChangeException>(() => context.SaveChanges());
    }

    [Fact(DisplayName = "INV:PUB-13 INV:PRV-10 " + nameof(ContentPurge_ReportAndItsNotes_IsSavedOnlyInsideTheScope))]
    [Trait("Invariant", "PUB-13")]
    [Trait("Invariant", "PRV-10")]
    public void ContentPurge_ReportAndItsNotes_IsSavedOnlyInsideTheScope()
    {
        using var db = NewContext();
        var published = Stored(db, AnExperienceReport());
        published.Version.ExperienceReport!.Purge();
        published.Version.Assessments.Single().PurgeNote();

        Should.Throw<PublishedVersionChangeException>(() => db.SaveChanges());
        using (db.BeginContentPurge())
        {
            db.IsContentPurge.ShouldBeTrue();
            Should.Throw<InvalidOperationException>(() => db.BeginContentPurge());
            Should.NotThrow(() => db.SaveChanges());
        }

        db.IsContentPurge.ShouldBeFalse("the scope ends the exception");
    }

    [Fact(DisplayName = "INV:PUB-13 INV:PRV-10 " + nameof(ContentPurge_AnythingButEmptyingThePurgeableFields_IsRefused))]
    [Trait("Invariant", "PUB-13")]
    [Trait("Invariant", "PRV-10")]
    public void ContentPurge_AnythingButEmptyingThePurgeableFields_IsRefused()
    {
        (string What, Action<DirectoryDbContext, PublishedDirectoryEntry> Change)[] changes =
        [
            ("a new narrative instead of none", (db, p) =>
                db.Entry(p.Version.ExperienceReport!).Property(r => r.NarrativeDe).CurrentValue = "Anderer Text"),
            ("the consent text version", (db, p) =>
                db.Entry(p.Version.ExperienceReport!).Property(r => r.ConsentTextVersion).CurrentValue = "2027-1"),
            ("the consent time together with a purge", (db, p) =>
            {
                p.Version.ExperienceReport!.Purge();
                db.Entry(p.Version.ExperienceReport!).Property(r => r.ConsentedAt).CurrentValue = DefaultPublishedAt.AddDays(1);
            }),
            ("a new note instead of none", (db, p) =>
                db.Entry(p.Version.Assessments.Single()).Property(a => a.EvidenceNote).CurrentValue = "Andere Notiz"),
            ("the value of an assessment", (db, p) =>
                db.Entry(p.Version.Assessments.Single()).Property(a => a.Fulfillment).CurrentValue = Fulfillment.Fulfilled),
            ("the version itself", (db, p) =>
                db.Entry(p.Version).Property(v => v.PublishedAt).CurrentValue = DefaultPublishedAt.AddDays(1)),
            ("a context row", (db, p) => db.Entry(p.Version.AppTypes.First()).State = EntityState.Modified),
        ];
        foreach (var (what, change) in changes)
        {
            using var db = NewContext();
            var published = Stored(db, AnExperienceReport());
            change(db, published);

            using (db.BeginContentPurge())
            {
                Should.Throw<PublishedVersionChangeException>(() => db.SaveChanges(), what);
            }
        }
    }

    [Fact(DisplayName = "INV:PUB-13 INV:PRV-10 " + nameof(ContentPurge_NoteOfATestResultVersion_IsRefusedAlsoNextToAPurgedReport))]
    [Trait("Invariant", "PUB-13")]
    [Trait("Invariant", "PRV-10")]
    public void ContentPurge_NoteOfATestResultVersion_IsRefusedAlsoNextToAPurgedReport()
    {
        foreach (var testResult in new[] { APublishedEntry(), AVendorPublication() })
        {
            using var db = NewContext();
            var report = Stored(db, AnExperienceReport());
            var published = Stored(db, testResult);
            report.Version.ExperienceReport!.Purge();
            published.Version.Assessments.First(a => a.EvidenceNote is not null).PurgeNote();

            using (db.BeginContentPurge())
            {
                Should.Throw<PublishedVersionChangeException>(() => db.SaveChanges()).Message.ShouldContain(nameof(PublishedAssessment));
            }
        }
    }

    /// <summary>
    /// S7-22 (open point 1 of S7-21): what the factory gave a stored entry stays. Channel and origin
    /// among them, so PUB-10 holds for a stored entry too and not only when it is built.
    /// </summary>
    [Theory(DisplayName = "INV:PUB-10 " + nameof(StoredEntry_IdentityFieldChanged_IsRefused))]
    [Trait("Invariant", "PUB-10")]
    [InlineData(nameof(PublishedEntry.SoftwareProductId))]
    [InlineData(nameof(PublishedEntry.Channel))]
    [InlineData(nameof(PublishedEntry.OriginKind))]
    [InlineData(nameof(PublishedEntry.ContributorProfileId))]
    [InlineData(nameof(PublishedEntry.FirstPublishedAt))]
    public void StoredEntry_IdentityFieldChanged_IsRefused(string field)
    {
        DirectoryImmutabilityInterceptor.EntryIdentityFields.ShouldContain(field);
        using var db = NewContext();
        var published = Stored(db, APublishedEntry());
        db.Entry(published.Entry).Property(field).IsModified = true;

        Should.Throw<PublishedVersionChangeException>(() => db.SaveChanges()).Message.ShouldContain(field);
    }

    [Fact]
    public void StoredEntry_DeletedOrMovedOn_IsRefusedOrSaved()
    {
        using var db = NewContext();
        var published = Stored(db, APublishedEntry().FromCandidate(Guid.NewGuid()));

        // What changes by design: the source candidate is forgotten, the current version moves, the entry is withdrawn.
        published.Entry.ForgetSourceCandidate();
        published.Entry.Withdraw(published.Entry.FirstPublishedAt.AddDays(1));
        Should.NotThrow(() => db.SaveChanges());

        // Tracked alone: with its versions tracked, EF itself refuses the delete (no relationship cascades).
        using var alone = NewContext();
        alone.Attach(APublishedEntry().Build().Entry);
        alone.Remove(alone.ChangeTracker.Entries<PublishedEntry>().Single().Entity);
        Should.Throw<PublishedVersionChangeException>(() => alone.SaveChanges()).Message.ShouldContain("never deleted");
    }

    /// <summary>
    /// MOD-01 at the save (S9-12; S8-11 P3): whatever path set the state, a save is refused when the
    /// stored state and the new one are no transition of SPEC FA-18 — so nothing brings a withdrawn
    /// entry back, and no entry is restricted without a review.
    /// </summary>
    [Theory(DisplayName = "INV:MOD-01 " + nameof(StoredEntry_StateChangedOutsideTheTransitions_IsRefused))]
    [Trait("Invariant", "MOD-01")]
    [InlineData(EntryState.Withdrawn, EntryState.Published)]
    [InlineData(EntryState.Withdrawn, EntryState.Restricted)]
    [InlineData(EntryState.Published, EntryState.Restricted)]
    [InlineData(EntryState.Flagged, EntryState.Published)]
    [InlineData(EntryState.Restricted, EntryState.Flagged)]
    internal void StoredEntry_StateChangedOutsideTheTransitions_IsRefused(EntryState stored, EntryState changedTo)
    {
        using var db = NewContext();
        var published = APublishedEntry().Build();
        var state = typeof(PublishedEntry).GetProperty(nameof(PublishedEntry.State))!;
        state.SetValue(published.Entry, stored);
        db.AttachRange(published.Rows);

        // Past the entity's own methods, as a later code path could.
        state.SetValue(published.Entry, changedTo);

        Should.Throw<PublishedVersionChangeException>(() => db.SaveChanges()).Message.ShouldContain($"from {stored} to {changedTo}");
    }

    [Fact(DisplayName = "INV:MOD-01 " + nameof(StoredEntry_MovedByItsTransitions_IsSaved))]
    [Trait("Invariant", "MOD-01")]
    public void StoredEntry_MovedByItsTransitions_IsSaved()
    {
        using var db = NewContext();
        var published = Stored(db, AnExperienceReport());

        // The save ends before the database here, so each step is accepted as stored by hand.
        foreach (var move in new Action[] { published.Entry.Flag, published.Entry.BeginReview, published.Entry.Restrict, published.Entry.Restore })
        {
            move();
            Should.NotThrow(() => db.SaveChanges());
            db.ChangeTracker.AcceptAllChanges();
        }

        published.Entry.State.ShouldBe(EntryState.Published);
    }

    /// <summary>The model and the interceptor of the application, on a connection that is never opened.</summary>
    private static DirectoryDbContext NewContext() =>
        new(new DbContextOptionsBuilder<DirectoryDbContext>()
            .UseNpgsql("Host=never-opened;Database=model-only;Username=model-only")
            .AddInterceptors(new EndSaveWithoutDatabase())
            .Options);

    /// <summary>An entry of <paramref name="builder"/> as if it were stored: tracked and unchanged.</summary>
    private static PublishedDirectoryEntry Stored(DirectoryDbContext db, PublishedEntryBuilder builder)
    {
        var published = builder.Build();
        db.AttachRange(published.Rows);
        db.ChangeTracker.Entries().ShouldAllBe(e => e.State == EntityState.Unchanged);
        return published;
    }

    /// <summary>A stored row of the named version type; between them the three origin kinds have every type.</summary>
    private static object StoredRow(DirectoryDbContext db, string typeName)
    {
        foreach (var builder in new[] { APublishedEntry(), AVendorPublication(), AnExperienceReport() })
        {
            Stored(db, builder);
        }

        return db.ChangeTracker.Entries().First(e => e.Metadata.ClrType.Name == typeName).Entity;
    }

    /// <summary>
    /// Ends a save before it reaches the database. EF still calls the interceptors after it, so
    /// <see cref="DirectoryImmutabilityInterceptor"/>, which the context adds itself, decides first
    /// by throwing.
    /// </summary>
    private sealed class EndSaveWithoutDatabase : SaveChangesInterceptor
    {
        public override InterceptionResult<int> SavingChanges(DbContextEventData eventData, InterceptionResult<int> result) =>
            InterceptionResult<int>.SuppressWithResult(0);

        public override ValueTask<InterceptionResult<int>> SavingChangesAsync(
            DbContextEventData eventData, InterceptionResult<int> result, CancellationToken cancellationToken = default) =>
            ValueTask.FromResult(InterceptionResult<int>.SuppressWithResult(0));
    }
}
