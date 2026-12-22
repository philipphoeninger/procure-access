// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

using Microsoft.EntityFrameworkCore;
using Npgsql;
using ProcureAccess.Modules.Configurator.Contracts.Configurations;
using ProcureAccess.Modules.Directory.Contracts;
using ProcureAccess.Modules.Platform.Contracts.Concurrency;
using ProcureAccess.Modules.Workspace.Assessments;
using ProcureAccess.Modules.Workspace.Domain;
using ProcureAccess.Modules.Workspace.Persistence;
using ProcureAccess.Modules.Workspace.Persistence.Configurations;

namespace ProcureAccess.Modules.Workspace.Candidates;

/// <summary>
/// Creates, reads, changes and removes the candidate products of a project with their private section, test
/// status and test evidences (SPEC R-CAN-02, R-CAN-05, R-CAN-09; WSP-01, WSP-04; S6-15, S6-22) for
/// <see cref="CandidateEndpoints"/>. Every read runs through the organisation filter of the request
/// (TEN-01); the endpoints check the role on the organisation before they call it.
/// </summary>
/// <remarks>
/// <para>Every change loads the candidate with its evidences and its project, changes them and
/// saves once. A change of an archived project's candidate is refused (R-PRJ-05). A change moves
/// the last change of the candidate and of its project (owner decision S6-15 5 (a)).</para>
/// <para><b>Concurrency (API-03; S6-20).</b> A change of a candidate or an evidence names the
/// version its sender has seen (<see cref="EditPrecondition"/>); a stale one is refused before
/// anything else is checked. What counts a new version:
/// <list type="bullet">
/// <item>of the candidate — its facts, its private section, its test status, and an evidence added
/// or removed: the set of evidences belongs to the test status (WSP-01), so a status change never
/// meets an evidence its sender has not seen;</item>
/// <item>of the evidence — its fields and its private note; the candidate keeps its version.</item>
/// </list>
/// The project keeps its version through all of them; it is only stamped. A save that met a
/// concurrent one runs again (<see cref="ConcurrentChange"/>). Two requests that save the same
/// procedure at once both pass the aggregate's check; the second meets the unique index and is
/// refused as a duplicate (WSP-01; #453).</para>
/// <para>The private rows are read and written beside the candidate, never through it.</para>
/// <para><b>Directory product („Merken“, R-CAN-01; the link of S33, R-CAN-02; S8-21a).</b> A candidate
/// added from the directory or linked to a product names it by its id; a merged product means its
/// target (<see cref="IDirectoryProducts"/>). The same product is in a project once: adding or
/// linking holds the project's row lock (<see cref="WorkspaceRowLock"/>, after the candidate's
/// when linking) from the check until the commit, so two requests cannot both pass it (owner
/// decision S8-21 3 (a): no unique index, because Flow B stores its link after the directory has
/// committed). A link is set once: a linked candidate keeps its product.</para>
/// <para><b>A link stored before a merge</b> (owner decision O-S9-3 (b), S9-04; #562) keeps the id
/// of the duplicate and is resolved wherever it is used — in what a read names, in the
/// once-per-project check and in the comparison of a link — and never rewritten.</para>
/// </remarks>
internal sealed class CandidateService(
    WorkspaceDbContext db,
    IProjectCriteriaLists criteriaLists,
    AssessmentReader assessments,
    ICandidateEntries publishedEntries,
    IDirectoryProducts directoryProducts,
    EntityTags tags,
    TimeProvider clock)
{
    /// <summary>The organisation of the candidate, or <c>null</c> when it does not exist for the request (TEN-01).</summary>
    public async Task<Guid?> OrganizationOfCandidateAsync(Guid id, CancellationToken cancellationToken) =>
        await db.CandidateProducts.AsNoTracking()
                .Where(c => c.Id == id)
                .Select(c => (Guid?)c.OrganizationId)
                .SingleOrDefaultAsync(cancellationToken);

    /// <summary>The organisation of the evidence, or <c>null</c> when it does not exist for the request (TEN-01).</summary>
    public async Task<Guid?> OrganizationOfEvidenceAsync(Guid id, CancellationToken cancellationToken) =>
        await db.TestEvidences.AsNoTracking()
                .Where(e => e.Id == id)
                .Select(e => (Guid?)e.OrganizationId)
                .SingleOrDefaultAsync(cancellationToken);

    /// <summary>The candidate with its private section and evidences, or <c>null</c> (TEN-01).</summary>
    public async Task<CandidateResponse?> FindAsync(Guid id, CancellationToken cancellationToken)
    {
        var candidate = await db.CandidateProducts.AsNoTracking()
                                .Include(c => c.TestEvidences)
                                .SingleOrDefaultAsync(c => c.Id == id, cancellationToken);
        return candidate is null ? null : await ResponseOfAsync(candidate, cancellationToken);
    }

    /// <summary>
    /// Stores a new candidate of the project with the status „Nicht bekannt“ (SIG-03). With
    /// <see cref="CandidateEdit.SoftwareProductId"/> it is linked to that product of the directory
    /// („Merken“, R-CAN-01), and name, vendor and website the input leaves out (<c>null</c>) are the
    /// product's.
    /// </summary>
    /// <param name="input">Checked; the name is set unless a product is named, empty optional text is <c>""</c> or <c>null</c>.</param>
    public async Task<CandidateResult<CandidateResponse>> CreateAsync(
        Guid projectId, CandidateEdit input, string userId, CancellationToken cancellationToken)
    {
        if (input.SoftwareProductId is not { } productId)
        {
            return await ConcurrentChange.RunAsync(db, () => CreateOnceAsync(projectId, input, null, userId, cancellationToken));
        }

        if (await directoryProducts.FindAsync(productId, cancellationToken) is not { } product)
        {
            return CandidateResult<CandidateResponse>.Of(CandidateOutcome.UnknownProduct);
        }

        return await ConcurrentChange.RunAsync(db, () => WorkspaceRowLock.InTransactionAsync(
            db, ct => CreateOnceAsync(projectId, input, product, userId, ct), cancellationToken));
    }

    /// <param name="product">The product to link, resolved; then inside a transaction of <see cref="WorkspaceRowLock"/>.</param>
    private async Task<CandidateResult<CandidateResponse>> CreateOnceAsync(
        Guid projectId, CandidateEdit input, DirectoryProduct? product, string userId, CancellationToken cancellationToken)
    {
        if (product is not null)
        {
            // Visible through the filter first: only then the lock, and only then the rows as they are now.
            if (!await db.ProcurementProjects.AnyAsync(p => p.Id == projectId, cancellationToken))
            {
                return CandidateResult<CandidateResponse>.Of(CandidateOutcome.NotFound);
            }

            await WorkspaceRowLock.LockProjectAsync(db, projectId, cancellationToken);
        }

        var project = await db.ProcurementProjects.SingleOrDefaultAsync(p => p.Id == projectId, cancellationToken);
        if (project is null)
        {
            return CandidateResult<CandidateResponse>.Of(CandidateOutcome.NotFound);
        }

        if (project.IsArchived)
        {
            return CandidateResult<CandidateResponse>.Of(CandidateOutcome.ProjectArchived);
        }

        if (product is not null && await IsInProjectAsync(projectId, product.Id, exceptCandidateId: null, cancellationToken))
        {
            return CandidateResult<CandidateResponse>.Of(CandidateOutcome.DuplicateProduct);
        }

        var now = clock.GetUtcNow();
        var facts = product is null
            ? new CandidateFacts(input.Name!, Cleared(input.Vendor), Cleared(input.Website), Cleared(input.FunctionalSummary))
            : new CandidateFacts(
                input.Name ?? product.Name,
                Merged(input.Vendor, product.VendorName),
                Merged(input.Website, product.WebsiteUrl),
                Cleared(input.FunctionalSummary));
        var candidate = CandidateProduct.Create(project, facts, now, userId);
        if (product is not null)
        {
            candidate.LinkSoftwareProduct(product.Id);
        }

        db.CandidateProducts.Add(candidate);
        db.CandidatePrivateSections.Add(
            CandidatePrivateSection.Of(candidate, Cleared(input.ContactNotes), Cleared(input.InternalNotes)));
        project.MarkChanged(now);
        await db.SaveChangesAsync(cancellationToken);
        return CandidateResult<CandidateResponse>.Done(await ResponseOfAsync(candidate, cancellationToken));
    }

    /// <summary>
    /// Changes what <paramref name="input"/> names; the same values change nothing. With
    /// <see cref="CandidateEdit.SoftwareProductId"/> an unlinked candidate is linked to that product
    /// of the directory (the hint of S33, R-CAN-02); its facts stay as they are.
    /// </summary>
    public async Task<CandidateResult<CandidateResponse>> ChangeAsync(
        Guid id, CandidateEdit input, EditPrecondition edit, CancellationToken cancellationToken)
    {
        if (input.SoftwareProductId is not { } productId)
        {
            return await ConcurrentChange.RunAsync(db, () => ChangeOnceAsync(id, input, null, edit, cancellationToken));
        }

        if (await directoryProducts.FindAsync(productId, cancellationToken) is not { } product)
        {
            return CandidateResult<CandidateResponse>.Of(CandidateOutcome.UnknownProduct);
        }

        return await ConcurrentChange.RunAsync(db, () => WorkspaceRowLock.InTransactionAsync(
            db, ct => ChangeOnceAsync(id, input, product, edit, ct), cancellationToken));
    }

    /// <param name="product">The product to link, resolved; then inside a transaction of <see cref="WorkspaceRowLock"/>.</param>
    private async Task<CandidateResult<CandidateResponse>> ChangeOnceAsync(
        Guid id, CandidateEdit input, DirectoryProduct? product, EditPrecondition edit, CancellationToken cancellationToken)
    {
        if (product is not null)
        {
            // Visible through the filter first: only then the locks (candidate, then project), and only then the rows as they are now.
            var projectId = await db.CandidateProducts.Where(c => c.Id == id)
                                    .Select(c => (Guid?)c.ProcurementProjectId)
                                    .SingleOrDefaultAsync(cancellationToken);
            if (projectId is null)
            {
                return CandidateResult<CandidateResponse>.Of(CandidateOutcome.NotFound);
            }

            await WorkspaceRowLock.LockCandidateAsync(db, id, cancellationToken);
            await WorkspaceRowLock.LockProjectAsync(db, projectId.Value, cancellationToken);
        }

        if (await LoadAsync(id, cancellationToken) is not { } loaded)
        {
            return CandidateResult<CandidateResponse>.Of(CandidateOutcome.NotFound);
        }

        if (!tags.Matches(edit.IfMatch, loaded.Candidate.Version))
        {
            return CandidateResult<CandidateResponse>.Conflict(loaded.Candidate.ModifiedByUserId);
        }

        if (loaded.Project.IsArchived)
        {
            return CandidateResult<CandidateResponse>.Of(CandidateOutcome.ProjectArchived);
        }

        var (candidate, project) = loaded;
        var linked = false;
        if (product is not null)
        {
            if (candidate.SoftwareProductId is { } stored)
            {
                // Linked already: to this product — also through a duplicate merged into it since,
                // whose stored id stays (O-S9-3 (b)) — or to another one.
                if (!await MeanTheSameProductAsync(stored, product.Id, cancellationToken))
                {
                    return CandidateResult<CandidateResponse>.Of(CandidateOutcome.AlreadyLinked);
                }
            }
            else
            {
                if (await IsInProjectAsync(project.Id, product.Id, exceptCandidateId: candidate.Id, cancellationToken))
                {
                    return CandidateResult<CandidateResponse>.Of(CandidateOutcome.DuplicateProduct);
                }

                linked = candidate.LinkSoftwareProduct(product.Id);
            }
        }

        var now = clock.GetUtcNow();
        var current = candidate.Facts;
        var facts = new CandidateFacts(
            input.Name ?? current.Name,
            Merged(input.Vendor, current.VendorName),
            Merged(input.Website, current.WebsiteUrl),
            Merged(input.FunctionalSummary, current.FunctionalSummary));
        var section = await db.CandidatePrivateSections.SingleAsync(s => s.CandidateProductId == id, cancellationToken);
        var factsChanged = candidate.ChangeFacts(facts, now);
        var sectionChanged = section.Change(
            Merged(input.ContactNotes, section.ContactNotes), Merged(input.InternalNotes, section.InternalNotes));
        if (factsChanged || sectionChanged || linked)
        {
            candidate.MarkChanged(now);
            candidate.MarkEdited(edit.UserId);
            project.MarkChanged(now);
        }

        await db.SaveChangesAsync(cancellationToken);
        return CandidateResult<CandidateResponse>.Done(await ResponseOfAsync(candidate, cancellationToken));
    }

    /// <summary>
    /// Changes the test status (WSP-01): leaving „Ja“ with evidences is refused unless
    /// <paramref name="removeEvidences"/> asks to remove them in the same save.
    /// </summary>
    public Task<CandidateResult<CandidateResponse>> ChangeTestStatusAsync(
        Guid id, TestStatus status, bool removeEvidences, EditPrecondition edit, CancellationToken cancellationToken) =>
        ConcurrentChange.RunAsync(db, () => ChangeTestStatusOnceAsync(id, status, removeEvidences, edit, cancellationToken));

    private async Task<CandidateResult<CandidateResponse>> ChangeTestStatusOnceAsync(
        Guid id, TestStatus status, bool removeEvidences, EditPrecondition edit, CancellationToken cancellationToken)
    {
        if (await LoadAsync(id, cancellationToken) is not { } loaded)
        {
            return CandidateResult<CandidateResponse>.Of(CandidateOutcome.NotFound);
        }

        var (candidate, project) = loaded;
        if (!tags.Matches(edit.IfMatch, candidate.Version))
        {
            return CandidateResult<CandidateResponse>.Conflict(candidate.ModifiedByUserId);
        }

        if (project.IsArchived)
        {
            return CandidateResult<CandidateResponse>.Of(CandidateOutcome.ProjectArchived);
        }

        var now = clock.GetUtcNow();
        var before = candidate.TestStatus;
        if (candidate.ChangeTestStatus(status, removeEvidences, now) == TestStatusChangeOutcome.EvidencesExist)
        {
            return CandidateResult<CandidateResponse>.Of(CandidateOutcome.TestStatusConflict, candidate.TestEvidences.Count);
        }

        if (candidate.TestStatus != before)
        {
            candidate.MarkEdited(edit.UserId);
            project.MarkChanged(now);
        }

        // The removed evidences are orphans of a required relationship, so EF deletes them; the
        // database deletes their private notes (cascade).
        await db.SaveChangesAsync(cancellationToken);
        return CandidateResult<CandidateResponse>.Done(await ResponseOfAsync(candidate, cancellationToken));
    }

    /// <summary>Adds an evidence with its private note (WSP-01).</summary>
    public Task<CandidateResult<TestEvidenceResponse>> AddEvidenceAsync(
        Guid candidateId, EvidenceInput input, string userId, CancellationToken cancellationToken) =>
        RefusingRacedDuplicatesAsync(() => ConcurrentChange.RunAsync(db, () => AddEvidenceOnceAsync(candidateId, input, userId, cancellationToken)));

    private async Task<CandidateResult<TestEvidenceResponse>> AddEvidenceOnceAsync(
        Guid candidateId, EvidenceInput input, string userId, CancellationToken cancellationToken)
    {
        if (await LoadAsync(candidateId, cancellationToken) is not { } loaded)
        {
            return CandidateResult<TestEvidenceResponse>.Of(CandidateOutcome.NotFound);
        }

        var (candidate, project) = loaded;
        if (project.IsArchived)
        {
            return CandidateResult<TestEvidenceResponse>.Of(CandidateOutcome.ProjectArchived);
        }

        var now = clock.GetUtcNow();
        var change = candidate.AddEvidence(input.Facts, now, userId);
        if (Refused<TestEvidenceResponse>(change, candidate) is { } refused)
        {
            return refused;
        }

        var evidence = change.Evidence!;
        var note = TestEvidencePrivateNote.Of(evidence, input.QualificationNote);
        db.TestEvidencePrivateNotes.Add(note);
        candidate.MarkEdited(userId);
        project.MarkChanged(now);
        await db.SaveChangesAsync(cancellationToken);
        return CandidateResult<TestEvidenceResponse>.Done(ResponseOf(evidence, note));
    }

    /// <summary>
    /// Replaces the fields of an evidence and its private note; a new product version keeps the row
    /// (C65). The same values change nothing.
    /// </summary>
    public Task<CandidateResult<TestEvidenceResponse>> ChangeEvidenceAsync(
        Guid evidenceId, EvidenceInput input, EditPrecondition edit, CancellationToken cancellationToken) =>
        RefusingRacedDuplicatesAsync(() => ConcurrentChange.RunAsync(db, () => ChangeEvidenceOnceAsync(evidenceId, input, edit, cancellationToken)));

    private async Task<CandidateResult<TestEvidenceResponse>> ChangeEvidenceOnceAsync(
        Guid evidenceId, EvidenceInput input, EditPrecondition edit, CancellationToken cancellationToken)
    {
        if (await LoadByEvidenceAsync(evidenceId, cancellationToken) is not { } loaded)
        {
            return CandidateResult<TestEvidenceResponse>.Of(CandidateOutcome.NotFound);
        }

        var (candidate, project, evidence) = loaded;
        if (!tags.Matches(edit.IfMatch, evidence.Version))
        {
            return CandidateResult<TestEvidenceResponse>.Conflict(evidence.ModifiedByUserId);
        }

        if (project.IsArchived)
        {
            return CandidateResult<TestEvidenceResponse>.Of(CandidateOutcome.ProjectArchived);
        }

        var now = clock.GetUtcNow();
        // Asked before the change: the time of the last change says nothing when two changes share an instant.
        var factsChange = !evidence.Holds(input.Facts);
        var change = candidate.ChangeEvidence(evidenceId, input.Facts, now);
        if (Refused<TestEvidenceResponse>(change, candidate) is { } refused)
        {
            return refused;
        }

        var note = await db.TestEvidencePrivateNotes.SingleAsync(n => n.TestEvidenceId == evidenceId, cancellationToken);
        if (note.Change(input.QualificationNote) || factsChange)
        {
            evidence.MarkEdited(edit.UserId);
            candidate.MarkChanged(now);
            project.MarkChanged(now);
        }

        await db.SaveChangesAsync(cancellationToken);
        return CandidateResult<TestEvidenceResponse>.Done(ResponseOf(change.Evidence!, note));
    }

    /// <summary>Removes an evidence; the database removes its private note.</summary>
    public Task<CandidateResult<TestEvidenceResponse>> RemoveEvidenceAsync(
        Guid evidenceId, EditPrecondition edit, CancellationToken cancellationToken) =>
        ConcurrentChange.RunAsync(db, () => RemoveEvidenceOnceAsync(evidenceId, edit, cancellationToken));

    /// <returns>No value: <see cref="CandidateOutcome.Done"/> says the evidence is gone.</returns>
    private async Task<CandidateResult<TestEvidenceResponse>> RemoveEvidenceOnceAsync(
        Guid evidenceId, EditPrecondition edit, CancellationToken cancellationToken)
    {
        if (await LoadByEvidenceAsync(evidenceId, cancellationToken) is not { } loaded)
        {
            return CandidateResult<TestEvidenceResponse>.Of(CandidateOutcome.NotFound);
        }

        var (candidate, project, evidence) = loaded;
        if (!tags.Matches(edit.IfMatch, evidence.Version))
        {
            return CandidateResult<TestEvidenceResponse>.Conflict(evidence.ModifiedByUserId);
        }

        if (project.IsArchived)
        {
            return CandidateResult<TestEvidenceResponse>.Of(CandidateOutcome.ProjectArchived);
        }

        var now = clock.GetUtcNow();
        candidate.RemoveEvidence(evidenceId, now);
        candidate.MarkEdited(edit.UserId);
        project.MarkChanged(now);
        await db.SaveChangesAsync(cancellationToken);
        return CandidateResult<TestEvidenceResponse>.Of(CandidateOutcome.Done);
    }

    /// <summary>
    /// Removes a candidate from its project (SPEC R-CAN-09, WSP-04; S6-22): the database removes its
    /// private section, its evidences with their private notes and its assessments with it.
    /// </summary>
    /// <remarks>
    /// The published entry of a candidate stays in the directory and forgets the candidate (WSP-04,
    /// PRV-03; S8-10b). The directory is another context: the candidate is removed and committed
    /// first, then the entry is told. Should that second step fail, the entry keeps an id that
    /// names nothing any more — no candidate, so nobody of the organisation can publish it again
    /// or act on it through the workspace; the other order could leave a living candidate whose
    /// next publication would create a second entry.
    /// </remarks>
    public async Task<CandidateResult<CandidateResponse>> RemoveAsync(Guid id, EditPrecondition edit, CancellationToken cancellationToken)
    {
        var result = await ConcurrentChange.RunAsync(db, () => RemoveOnceAsync(id, edit, cancellationToken));
        if (result.Outcome == CandidateOutcome.Done)
        {
            await publishedEntries.ForgetAsync([id], cancellationToken);
        }

        return result;
    }

    /// <returns>No value: <see cref="CandidateOutcome.Done"/> says the candidate is gone.</returns>
    private async Task<CandidateResult<CandidateResponse>> RemoveOnceAsync(
        Guid id, EditPrecondition edit, CancellationToken cancellationToken)
    {
        if (await LoadAsync(id, cancellationToken) is not { } loaded)
        {
            return CandidateResult<CandidateResponse>.Of(CandidateOutcome.NotFound);
        }

        var (candidate, project) = loaded;
        if (!tags.Matches(edit.IfMatch, candidate.Version))
        {
            return CandidateResult<CandidateResponse>.Conflict(candidate.ModifiedByUserId);
        }

        if (project.IsArchived)
        {
            return CandidateResult<CandidateResponse>.Of(CandidateOutcome.ProjectArchived);
        }

        db.CandidateProducts.Remove(candidate);
        project.MarkChanged(clock.GetUtcNow());
        await db.SaveChangesAsync(cancellationToken);
        return CandidateResult<CandidateResponse>.Of(CandidateOutcome.Done);
    }

    /// <summary>
    /// Whether a candidate of the project other than <paramref name="exceptCandidateId"/> is linked
    /// to the product <paramref name="softwareProductId"/> means; asked under the project's row
    /// lock. A link stored before its product was merged counts for the target (#562): both
    /// sides are resolved here, as the directory is now, and nothing stored changes.
    /// </summary>
    private async Task<bool> IsInProjectAsync(
        Guid projectId, Guid softwareProductId, Guid? exceptCandidateId, CancellationToken cancellationToken)
    {
        var linked = await db.CandidateProducts
                             .Where(c => c.ProcurementProjectId == projectId && c.SoftwareProductId != null && c.Id != exceptCandidateId)
                             .Select(c => c.SoftwareProductId!.Value)
                             .Distinct()
                             .ToListAsync(cancellationToken);
        if (linked.Count == 0)
        {
            return false;
        }

        var targets = await directoryProducts.TargetsOfAsync([.. linked, softwareProductId], cancellationToken);
        var product = targets.GetValueOrDefault(softwareProductId, softwareProductId);
        return linked.Any(id => targets.GetValueOrDefault(id, id) == product);
    }

    /// <summary>Whether two product ids mean one product of the directory: the same id, or one merged into the other's product.</summary>
    private async Task<bool> MeanTheSameProductAsync(Guid first, Guid second, CancellationToken cancellationToken)
    {
        if (first == second)
        {
            return true;
        }

        var targets = await directoryProducts.TargetsOfAsync([first, second], cancellationToken);
        return targets.GetValueOrDefault(first, first) == targets.GetValueOrDefault(second, second);
    }

    /// <summary>A change's optional text: <c>null</c> keeps <paramref name="current"/>, <c>""</c> clears it.</summary>
    private static string? Merged(string? named, string? current) => named is null ? current : Cleared(named);

    private static string? Cleared(string? value) => string.IsNullOrEmpty(value) ? null : value;

    /// <summary>
    /// Refuses an evidence whose procedure another request saved between this one's check and its
    /// save, as the check refuses it (WSP-01; #453): the unique index keeps the data right, and its
    /// violation answers 400 at the procedure, not 500.
    /// </summary>
    private async Task<CandidateResult<TestEvidenceResponse>> RefusingRacedDuplicatesAsync(
        Func<Task<CandidateResult<TestEvidenceResponse>>> change)
    {
        try
        {
            return await change();
        }
        catch (DbUpdateException exception) when (exception.InnerException is PostgresException unique
            && unique.SqlState == PostgresErrorCodes.UniqueViolation
            && unique.ConstraintName == TestEvidenceConfiguration.ProcedureIndex)
        {
            db.ChangeTracker.Clear();
            return CandidateResult<TestEvidenceResponse>.Of(CandidateOutcome.DuplicateTestType);
        }
    }

    private static CandidateResult<T>? Refused<T>(EvidenceChange change, CandidateProduct candidate) where T : class =>
        change.Outcome switch
        {
            EvidenceChangeOutcome.Done => null,
            EvidenceChangeOutcome.NotTested => CandidateResult<T>.Of(CandidateOutcome.TestStatusConflict, candidate.TestEvidences.Count),
            EvidenceChangeOutcome.DuplicateTestType => CandidateResult<T>.Of(CandidateOutcome.DuplicateTestType),
            _ => throw new InvalidOperationException($"Unknown outcome {change.Outcome} of an evidence change."),
        };

    private async Task<(CandidateProduct Candidate, ProcurementProject Project)?> LoadAsync(Guid id, CancellationToken cancellationToken)
    {
        var candidate = await db.CandidateProducts.Include(c => c.TestEvidences).SingleOrDefaultAsync(c => c.Id == id, cancellationToken);
        if (candidate is null)
        {
            return null;
        }

        // The same organisation as the candidate, so the filter shows it.
        var project = await db.ProcurementProjects.SingleAsync(p => p.Id == candidate.ProcurementProjectId, cancellationToken);
        return (candidate, project);
    }

    private async Task<(CandidateProduct Candidate, ProcurementProject Project, TestEvidence Evidence)?> LoadByEvidenceAsync(
        Guid evidenceId, CancellationToken cancellationToken)
    {
        var candidateId = await db.TestEvidences.AsNoTracking()
                                  .Where(e => e.Id == evidenceId)
                                  .Select(e => (Guid?)e.CandidateProductId)
                                  .SingleOrDefaultAsync(cancellationToken);
        if (candidateId is not { } id || await LoadAsync(id, cancellationToken) is not { } loaded)
        {
            return null;
        }

        // Gone between the two reads when another request removed it.
        return loaded.Candidate.TestEvidences.SingleOrDefault(e => e.Id == evidenceId) is { } evidence
            ? (loaded.Candidate, loaded.Project, evidence)
            : null;
    }

    private async Task<CandidateResponse> ResponseOfAsync(CandidateProduct candidate, CancellationToken cancellationToken)
    {
        var section = await db.CandidatePrivateSections.AsNoTracking()
                              .SingleAsync(s => s.CandidateProductId == candidate.Id, cancellationToken);
        var evidenceIds = candidate.TestEvidences.Select(e => e.Id).ToList();
        var notes = await db.TestEvidencePrivateNotes.AsNoTracking()
                            .Where(n => evidenceIds.Contains(n.TestEvidenceId))
                            .ToDictionaryAsync(n => n.TestEvidenceId, cancellationToken);

        // Progress and the seven counts against the project's list (C34; S6-18); null without one.
        var list = await criteriaLists.FindOfProjectAsync(candidate.ProcurementProjectId, cancellationToken);
        var summary = (await assessments.SummariesAsync(list, [AssessedCandidate.Of(candidate)], cancellationToken))?[candidate.Id];
        var product = candidate.SoftwareProductId is { } productId
            ? await directoryProducts.FindAsync(productId, cancellationToken)
            : null;
        return new CandidateResponse(
            candidate.Id,
            candidate.ProcurementProjectId,
            candidate.OrganizationId,
            candidate.Name,
            candidate.VendorName,
            candidate.WebsiteUrl,
            candidate.FunctionalSummary,
            CandidateNames.Of(candidate.TestStatus),
            new CandidatePrivateSectionResponse(section.ContactNotes, section.InternalNotes),
            [.. candidate.TestEvidences.OrderBy(e => e.CreatedAt).ThenBy(e => e.Id).Select(e => ResponseOf(e, notes[e.Id]))],
            candidate.CreatedAt,
            candidate.ModifiedAt,
            summary?.Progress,
            summary?.Fulfillment,
            tags.Of(candidate.Version))
        {
            StatementChangedAt = candidate.StatementChangedAt,
            DirectoryProduct = product is null ? null : new CandidateDirectoryProductResponse(product.Id, product.Name),
        };
    }

    private TestEvidenceResponse ResponseOf(TestEvidence evidence, TestEvidencePrivateNote note) => new(
        evidence.Id,
        CandidateNames.Of(evidence.TestKind),
        evidence.TestTypeKey,
        evidence.OtherTestTypeName,
        evidence.TestedByName,
        evidence.TestDate,
        evidence.TestedVersion,
        evidence.EvidenceUrl,
        note.QualificationNote,
        tags.Of(evidence.Version));
}

/// <summary>
/// A checked change of a candidate: what is <c>null</c> stays, <c>""</c> clears an optional field,
/// any other value is trimmed and within its limit. For a new candidate, <see cref="Name"/> is set.
/// </summary>
internal sealed record CandidateEdit(
    string? Name,
    string? Vendor,
    string? Website,
    string? FunctionalSummary,
    string? ContactNotes,
    string? InternalNotes,
    Guid? SoftwareProductId = null);

/// <summary>A checked evidence with its private note (<c>null</c> for none).</summary>
internal sealed record EvidenceInput(TestEvidenceFacts Facts, string? QualificationNote);

/// <summary>How a candidate or evidence request ended.</summary>
internal enum CandidateOutcome
{
    Done,

    /// <summary>Unknown, or of another organisation (TEN-01).</summary>
    NotFound,

    /// <summary>The project is archived (409 <c>project-archived</c>, R-PRJ-05).</summary>
    ProjectArchived,

    /// <summary>Test status and evidences do not fit (409 <c>test-status-conflict</c>, WSP-01).</summary>
    TestStatusConflict,

    /// <summary>The catalog procedure already has an evidence of the candidate (400 at <c>testTypeId</c>, WSP-01).</summary>
    DuplicateTestType,

    /// <summary>The <c>If-Match</c> is not the tag of the stored version (409 <c>conflict</c>, API-03).</summary>
    Conflict,

    /// <summary>The directory has no product of that id (400 at <c>softwareProductId</c>; R-CAN-01).</summary>
    UnknownProduct,

    /// <summary>Another candidate of the project is linked to the product (409 <c>candidate-duplicate</c>; R-CAN-01).</summary>
    DuplicateProduct,

    /// <summary>The candidate is linked to another product (400 at <c>softwareProductId</c>; R-CAN-02).</summary>
    AlreadyLinked,
}

/// <param name="Value">Only with <see cref="CandidateOutcome.Done"/>.</param>
/// <param name="EvidenceCount">The candidate's evidences, for <see cref="CandidateOutcome.TestStatusConflict"/>.</param>
/// <param name="EditorUserId">Who made the stored version, for <see cref="CandidateOutcome.Conflict"/>.</param>
internal sealed record CandidateResult<T>(CandidateOutcome Outcome, T? Value, int EvidenceCount, string? EditorUserId = null)
    where T : class
{
    public static CandidateResult<T> Done(T value) => new(CandidateOutcome.Done, value, 0);

    public static CandidateResult<T> Conflict(string? editorUserId) => new(CandidateOutcome.Conflict, null, 0, editorUserId);

    public static CandidateResult<T> Of(CandidateOutcome outcome, int evidenceCount = 0) => new(outcome, null, evidenceCount);
}
