// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

using Microsoft.EntityFrameworkCore;
using ProcureAccess.Modules.Directory.Contracts;
using ProcureAccess.Modules.Workspace.Assessments;
using ProcureAccess.Modules.Workspace.Domain;
using ProcureAccess.Modules.Workspace.Persistence;

namespace ProcureAccess.Modules.Workspace.Publication;

/// <summary>
/// Flow B on the workspace side (ARCHITECTURE §4.4; SPEC R-PUB-01 – R-PUB-07; S8-10): publishes
/// what a candidate product states into the directory, through <see cref="IPublicationGateway"/>
/// alone. Publication is a copy (ADR-004): nothing here changes what the candidate says, and a
/// later change of the candidate changes nothing public until it is published again.
/// </summary>
/// <remarks>
/// <para><b>Blocked</b> while the test status is „Nicht bekannt“ (SIG-10) or the project has no
/// criteria list (PUB-14, C54): an entry always says „geprüft: Ja/Nein“ and always has a scope.</para>
/// <para><b>Scope.</b> The included requirement criteria of the project's copy with the levels
/// each allows, from <see cref="AssessmentReader"/> — the same read the assessment tab and the
/// counts use, so what the user sees assessed is what is published (PUB-12, CAT-15, CAT-17).</para>
/// <para><b>Product (R-PUB-03).</b> A linked candidate keeps its product; otherwise the body
/// chooses a product of the directory or a new one, made from the candidate's name, vendor and
/// website. After its first publication the candidate keeps the product id; a link it has is
/// never rewritten, also when its product was merged since — the answer then names the merge
/// target (owner decision O-S9-3 (b), S9-04).</para>
/// <para><b>One at a time per candidate.</b> The row locks of the candidate and of its project
/// (<see cref="WorkspaceRowLock"/>, in this order) are held from before the candidate is read
/// until the commit: no assessment is saved between the read and the publication, and two first
/// publications of one candidate cannot create two entries — the second finds the first.</para>
/// <para><b>Two contexts, no common transaction.</b> The directory commits before the workspace
/// stores the link. A failure in between leaves a published entry and a candidate without its
/// product id; the same request sent again is answered as a replay (PUB-06) and stores the link,
/// and any later publication finds the entry by its candidate.</para>
/// </remarks>
internal sealed class CandidatePublicationService(WorkspaceDbContext db, AssessmentReader reader, IPublicationGateway gateway)
{
    /// <param name="input">Checked by the endpoint: the profile is the caller's, the ids are not empty.</param>
    public Task<CandidatePublicationResult> PublishAsync(
        Guid candidateId, PublicationInput input, string userId, CancellationToken cancellationToken) =>
        WorkspaceRowLock.InTransactionAsync(db, ct => PublishOnceAsync(candidateId, input, userId, ct), cancellationToken);

    private async Task<CandidatePublicationResult> PublishOnceAsync(
        Guid candidateId, PublicationInput input, string userId, CancellationToken cancellationToken)
    {
        // Visible through the filter first: only then the locks, and only then the rows as they are now.
        var projectId = await db.CandidateProducts
                                .Where(c => c.Id == candidateId)
                                .Select(c => (Guid?)c.ProcurementProjectId)
                                .SingleOrDefaultAsync(cancellationToken);
        if (projectId is null)
        {
            return new CandidatePublicationResult(CandidatePublicationOutcome.NotFound);
        }

        await WorkspaceRowLock.LockCandidateAsync(db, candidateId, cancellationToken);
        await WorkspaceRowLock.LockProjectAsync(db, projectId.Value, cancellationToken);
        var candidate = await db.CandidateProducts.Include(c => c.TestEvidences)
                                .SingleOrDefaultAsync(c => c.Id == candidateId, cancellationToken);
        if (candidate is null)
        {
            return new CandidatePublicationResult(CandidatePublicationOutcome.NotFound);
        }

        // The same organisation as the candidate, so the filter shows it.
        var project = await db.ProcurementProjects.SingleAsync(p => p.Id == candidate.ProcurementProjectId, cancellationToken);
        if (project.IsArchived)
        {
            return new CandidatePublicationResult(CandidatePublicationOutcome.ProjectArchived);
        }

        if (candidate.TestStatus == TestStatus.Unknown)
        {
            return new CandidatePublicationResult(CandidatePublicationOutcome.TestStatusUnknown);
        }

        if (await reader.ScopeOfProjectAsync(project.Id, cancellationToken) is not { } scope)
        {
            return new CandidatePublicationResult(CandidatePublicationOutcome.NoCriteriaList);
        }

        var assessments = await db.CandidateAssessments.AsNoTracking()
                                  .Where(a => a.CandidateProductId == candidateId)
                                  .ToListAsync(cancellationToken);
        var statement = PublicationMapping.StatementOf(
            candidate,
            scope,
            assessments,
            input.ContributorProfileId,
            input.ClientRequestId,
            PublicationMapping.RequestHashOf(candidateId, input.ContributorProfileId, input.SoftwareProductId, input.CreateNew));

        var result = await gateway.PublishAsync(statement, ProductOf(candidate, input), cancellationToken);
        var publication = result.Publication;
        switch (publication.Outcome)
        {
            case PublicationOutcome.Published or PublicationOutcome.Replayed:
                // Only a candidate without a link gets one: a stored link is resolved where it is
                // used and never rewritten, also when its product was merged since (O-S9-3 (b)).
                if (candidate.SoftwareProductId is null && candidate.LinkSoftwareProduct(result.SoftwareProductId!.Value))
                {
                    candidate.MarkEdited(userId);
                    await db.SaveChangesAsync(cancellationToken);
                }

                return new CandidatePublicationResult(
                    CandidatePublicationOutcome.Done,
                    new PublicationResponse(
                        result.SoftwareProductId!.Value,
                        publication.PublishedEntryId!.Value,
                        publication.VersionNumber!.Value,
                        result.PublishedAt!.Value));
            case PublicationOutcome.RequestConflict:
                return new CandidatePublicationResult(CandidatePublicationOutcome.RequestConflict);
            case PublicationOutcome.Rejected:
                return new CandidatePublicationResult(PublicationMapping.OutcomeOf(publication.Errors));
            default:
                throw new InvalidOperationException($"Unknown outcome {publication.Outcome} of a publication.");
        }
    }

    /// <summary>The linked product before anything the body says (R-PUB-03: the step is skipped for a linked candidate).</summary>
    private static ProductIdentityChoice ProductOf(CandidateProduct candidate, PublicationInput input)
    {
        if (candidate.SoftwareProductId is { } linked)
        {
            return new ProductIdentityChoice(linked);
        }

        if (input.SoftwareProductId is { } chosen)
        {
            return new ProductIdentityChoice(chosen);
        }

        return input.CreateNew
            ? new ProductIdentityChoice(NewProduct: new NewProductIdentity(candidate.Name, candidate.VendorName, candidate.WebsiteUrl))
            : new ProductIdentityChoice();
    }
}

/// <summary>The checked body of a publication. At most one of the product members is set.</summary>
internal sealed record PublicationInput(Guid ContributorProfileId, Guid ClientRequestId, Guid? SoftwareProductId, bool CreateNew);

/// <summary>How a publication ended.</summary>
internal enum CandidatePublicationOutcome
{
    Done,

    /// <summary>The candidate is unknown, or of another organisation (TEN-01).</summary>
    NotFound,

    /// <summary>The project is archived (409 <c>project-archived</c>, R-PRJ-05).</summary>
    ProjectArchived,

    /// <summary>The test status is „Nicht bekannt“ (422 <c>test-status-unknown</c> at <c>testStatus</c>, SIG-10).</summary>
    TestStatusUnknown,

    /// <summary>The project has no criteria list (422 <c>no-criteria-list</c>, PUB-14).</summary>
    NoCriteriaList,

    /// <summary>The candidate's entry was published under another profile (409 <c>profile-mismatch</c>, PUB-15).</summary>
    ProfileMismatch,

    /// <summary>No product was chosen, or the chosen one does not exist (400 at <c>productIdentity</c>).</summary>
    ProductUnknown,

    /// <summary>The request id was used for another request (409 <c>request-conflict</c>, PUB-06).</summary>
    RequestConflict,

    /// <summary>Another request changes the entry at this moment (409 <c>conflict</c>).</summary>
    EntryBusy,
}

/// <param name="Publication">Only with <see cref="CandidatePublicationOutcome.Done"/>.</param>
internal sealed record CandidatePublicationResult(CandidatePublicationOutcome Outcome, PublicationResponse? Publication = null);
