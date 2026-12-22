// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using ProcureAccess.Modules.Directory.Domain;
using ProcureAccess.Modules.Platform.Contracts.Errors;
using ProcureAccess.Modules.Platform.Contracts.Tenancy;
using ProcureAccess.Modules.Workspace.Candidates;
using ProcureAccess.Modules.Workspace.Domain;
using ProcureAccess.Modules.Workspace.Persistence;
using ProcureAccess.Tests.Integration.Infrastructure;
using ProcureAccess.Tests.Shared.Auth;
using ProcureAccess.Tests.Shared.Fixtures;
using Shouldly;
using Xunit;
using static ProcureAccess.Tests.Shared.Builders.PublishedDirectory.DirectoryData;

namespace ProcureAccess.Tests.Integration.Workspace;

/// <summary>
/// A product of the directory in a project (S8-21a; SPEC R-CAN-01, R-CAN-02, R-ENT-11, §8.6): adding a
/// candidate from the directory („Merken“) with name, vendor and website prefilled, linking an
/// unlinked candidate (the hint of S33), a merged product meaning its target (PUB-07), the same
/// product once per project (409 <c>candidate-duplicate</c>, also against a request that waits for
/// the project), unknown products and archived projects. The roles are <c>AuthorizationMatrixTests</c>
/// (TEN-05).
/// </summary>
public sealed class CandidateFromDirectoryTests(ApiFixture api) : IntegrationTest(api), IAsyncLifetime
{
    private Tenants? _tenants;

    private Tenants Fixture => _tenants ?? throw new InvalidOperationException("The fixture is not stored.");

    private static CancellationToken Cancellation => TestContext.Current.CancellationToken;

    public async ValueTask InitializeAsync()
    {
        await Api.ResetDatabaseAsync();
        _tenants = Tenants.Build(Clock.GetUtcNow());
        // The accounts first: organisations and memberships reference them (foreign keys, S6-10b).
        await StoreAsync([.. TestUsers.ByName.Values.Select(u => TestAccounts.Of(u, confirmed: true))]);
        await StoreAsync(_tenants.Entities);
    }

    public ValueTask DisposeAsync() => ValueTask.CompletedTask;

    [Fact]
    public async Task Add_DirectoryProduct_PrefillsNameVendorAndWebsiteAndLinksIt()
    {
        SoftwareProduct product = ASoftwareProduct().Named("Beispiel Office").ByVendor("Beispiel GmbH").WithWebsite("https://beispiel.example");
        await StoreAsync(product);
        var project = await StoreProjectAsync();
        using var client = CreateClient(TestUsers.EditorA);

        using var response = await client.PostAsJsonAsync(CandidatesPath(project.Id), new { softwareProductId = product.Id }, Cancellation);

        response.StatusCode.ShouldBe(HttpStatusCode.Created, await response.Content.ReadAsStringAsync(Cancellation));
        var created = (await response.Content.ReadFromJsonAsync<CandidateResponse>(Cancellation)).ShouldNotBeNull();
        created.ShouldSatisfyAllConditions(
            c => c.Name.ShouldBe("Beispiel Office"),
            c => c.Vendor.ShouldBe("Beispiel GmbH"),
            c => c.Website.ShouldBe("https://beispiel.example"),
            c => c.FunctionalSummary.ShouldBeNull(),
            c => c.TestStatus.ShouldBe("unknown"),
            c => c.PrivateSection.ShouldBe(new CandidatePrivateSectionResponse(null, null)),
            c => c.DirectoryProduct.ShouldBe(new CandidateDirectoryProductResponse(product.Id, "Beispiel Office")));
        (await ReadAsync(client, created.Id)).DirectoryProduct.ShouldBe(created.DirectoryProduct);
        (await StoredCandidateAsync(created.Id)).SoftwareProductId.ShouldBe(product.Id);
    }

    [Fact]
    public async Task Add_DirectoryProductWithFields_KeepsWhatTheBodyNamesAndFillsTheRest()
    {
        SoftwareProduct product = ASoftwareProduct().Named("Beispiel Office").ByVendor("Beispiel GmbH").WithWebsite("https://beispiel.example");
        await StoreAsync(product);
        var project = await StoreProjectAsync();
        using var client = CreateClient(TestUsers.OwnerA);

        using var response = await client.PostAsJsonAsync(
            CandidatesPath(project.Id),
            new { softwareProductId = product.Id, name = "  Office (Lizenz 2027)  ", vendor = "", internalNotes = "Angebot bis März" },
            Cancellation);

        response.StatusCode.ShouldBe(HttpStatusCode.Created, await response.Content.ReadAsStringAsync(Cancellation));
        var created = (await response.Content.ReadFromJsonAsync<CandidateResponse>(Cancellation)).ShouldNotBeNull();
        created.ShouldSatisfyAllConditions(
            c => c.Name.ShouldBe("Office (Lizenz 2027)"),
            c => c.Vendor.ShouldBeNull(),
            c => c.Website.ShouldBe("https://beispiel.example"),
            c => c.PrivateSection.InternalNotes.ShouldBe("Angebot bis März"),
            c => c.DirectoryProduct.ShouldBe(new CandidateDirectoryProductResponse(product.Id, "Beispiel Office")));
    }

    [Fact(DisplayName = "INV:PUB-07 " + nameof(Add_MergedProduct_LinksItsTarget))]
    [Trait("Invariant", "PUB-07")]
    public async Task Add_MergedProduct_LinksItsTarget()
    {
        SoftwareProduct target = ASoftwareProduct().Named("Beispiel Office").ByVendor("Beispiel GmbH");
        SoftwareProduct duplicate = ASoftwareProduct().Named("Beispiel Ofice");
        duplicate.MergeInto(target);
        await StoreAsync(target, duplicate);
        var project = await StoreProjectAsync();
        using var client = CreateClient(TestUsers.EditorA);

        using var response = await client.PostAsJsonAsync(CandidatesPath(project.Id), new { softwareProductId = duplicate.Id }, Cancellation);

        response.StatusCode.ShouldBe(HttpStatusCode.Created, await response.Content.ReadAsStringAsync(Cancellation));
        var created = (await response.Content.ReadFromJsonAsync<CandidateResponse>(Cancellation)).ShouldNotBeNull();
        created.Name.ShouldBe("Beispiel Office");
        created.Vendor.ShouldBe("Beispiel GmbH");
        created.DirectoryProduct.ShouldBe(new CandidateDirectoryProductResponse(target.Id, "Beispiel Office"));
        (await StoredCandidateAsync(created.Id)).SoftwareProductId.ShouldBe(target.Id);
    }

    /// <summary>R-CAN-01: the same product once per project — also when it is named by a duplicate merged into it.</summary>
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task Add_ProductTheProjectHas_Returns409CandidateDuplicateAndStoresNothing(bool byMergedDuplicate)
    {
        SoftwareProduct product = ASoftwareProduct().Named("Beispiel Office");
        SoftwareProduct duplicate = ASoftwareProduct().Named("Beispiel Ofice");
        duplicate.MergeInto(product);
        await StoreAsync(product, duplicate);
        var project = await StoreProjectAsync();
        using var client = CreateClient(TestUsers.EditorA);
        using var first = await client.PostAsJsonAsync(CandidatesPath(project.Id), new { softwareProductId = product.Id }, Cancellation);
        first.StatusCode.ShouldBe(HttpStatusCode.Created);

        using var second = await client.PostAsJsonAsync(
            CandidatesPath(project.Id), new { softwareProductId = byMergedDuplicate ? duplicate.Id : product.Id, name = "Noch einmal" }, Cancellation);

        await ShouldBeDuplicateAsync(second);
        (await CandidatesOfAsync(project.Id)).ShouldBe(1);
    }

    [Fact]
    public async Task Add_ProductAnotherProjectHas_Returns201()
    {
        SoftwareProduct product = ASoftwareProduct().Named("Beispiel Office");
        await StoreAsync(product);
        var first = await StoreProjectAsync();
        var second = await StoreProjectAsync();
        using var client = CreateClient(TestUsers.EditorA);
        (await client.PostAsJsonAsync(CandidatesPath(first.Id), new { softwareProductId = product.Id }, Cancellation)).StatusCode.ShouldBe(HttpStatusCode.Created);

        using var response = await client.PostAsJsonAsync(CandidatesPath(second.Id), new { softwareProductId = product.Id }, Cancellation);

        response.StatusCode.ShouldBe(HttpStatusCode.Created, await response.Content.ReadAsStringAsync(Cancellation));
    }

    /// <summary>
    /// The check holds the project's row: a request that waits for it sees what the holder stored
    /// (owner decision S8-21 3 (a)). The holder links a candidate while it holds the row; the
    /// request is still waiting after a second, and once the holder commits it is refused.
    /// </summary>
    [Fact]
    public async Task Add_WhileAnotherTransactionHoldsTheProjectAndAddsTheProduct_WaitsAndReturns409()
    {
        SoftwareProduct product = ASoftwareProduct().Named("Beispiel Office");
        await StoreAsync(product);
        var project = await StoreProjectAsync();
        using var client = CreateClient(TestUsers.EditorA);

        await using var holder = Workspace();
        await using (var transaction = await holder.Database.BeginTransactionAsync(Cancellation))
        {
            await holder.Database.ExecuteSqlAsync(
                $"""SELECT 1 FROM workspace."ProcurementProjects" WHERE "Id" = {project.Id} FOR UPDATE""", Cancellation);
            var held = await holder.ProcurementProjects.SingleAsync(p => p.Id == project.Id, Cancellation);
            var candidate = CandidateProduct.Create(held, new CandidateFacts("Beispiel Office", null, null, null), Clock.GetUtcNow());
            candidate.LinkSoftwareProduct(product.Id);
            holder.CandidateProducts.Add(candidate);
            holder.CandidatePrivateSections.Add(CandidatePrivateSection.Of(candidate, null, null));
            await holder.SaveChangesAsync(Cancellation);

            var request = client.PostAsJsonAsync(CandidatesPath(project.Id), new { softwareProductId = product.Id }, Cancellation);
            await Task.Delay(TimeSpan.FromSeconds(1), Cancellation);
            request.IsCompleted.ShouldBeFalse("The request must wait for the project's row.");
            await transaction.CommitAsync(Cancellation);

            using var response = await request;
            await ShouldBeDuplicateAsync(response);
        }

        (await CandidatesOfAsync(project.Id)).ShouldBe(1);
    }

    [Fact]
    public async Task Add_UnknownProduct_Returns400AtSoftwareProductIdAndStoresNothing()
    {
        var project = await StoreProjectAsync();
        using var client = CreateClient(TestUsers.EditorA);

        using var unknown = await client.PostAsJsonAsync(CandidatesPath(project.Id), new { softwareProductId = Guid.NewGuid() }, Cancellation);
        using var empty = await client.PostAsJsonAsync(CandidatesPath(project.Id), new { softwareProductId = Guid.Empty }, Cancellation);

        await ShouldBeValidationProblemAsync(unknown, "softwareProductId");
        await ShouldBeValidationProblemAsync(empty, "softwareProductId");
        (await CandidatesOfAsync(project.Id)).ShouldBe(0);
    }

    [Fact(DisplayName = "INV:WSP-05 " + nameof(Add_DirectoryProductToArchivedProject_Returns409ProjectArchived))]
    [Trait("Invariant", "WSP-05")]
    public async Task Add_DirectoryProductToArchivedProject_Returns409ProjectArchived()
    {
        SoftwareProduct product = ASoftwareProduct().Named("Beispiel Office");
        await StoreAsync(product);
        var project = await StoreProjectAsync();
        using var client = CreateClient(TestUsers.OwnerA);
        (await client.PatchCurrentAsync(ProjectPath(project.Id), new { status = "archived" }, Cancellation)).StatusCode.ShouldBe(HttpStatusCode.OK);

        using var response = await client.PostAsJsonAsync(CandidatesPath(project.Id), new { softwareProductId = product.Id }, Cancellation);

        response.StatusCode.ShouldBe(HttpStatusCode.Conflict);
        (await TypeOfAsync(response)).ShouldEndWith("/problems/" + ProblemTypes.ProjectArchived);
        (await CandidatesOfAsync(project.Id)).ShouldBe(0);
    }

    [Fact]
    public async Task Link_UnlinkedCandidate_LinksItKeepsItsFactsAndCountsAVersion()
    {
        SoftwareProduct product = ASoftwareProduct().Named("Beispiel Office").ByVendor("Beispiel GmbH");
        await StoreAsync(product);
        var (_, candidate) = await StoreCandidateAsync();
        using var client = CreateClient(TestUsers.EditorA);
        var before = await client.TagOfAsync(CandidatePath(candidate.Id), Cancellation);
        Clock.Advance(TimeSpan.FromMinutes(5));

        using var response = await client.PatchCurrentAsync(CandidatePath(candidate.Id), new { softwareProductId = product.Id }, Cancellation);

        response.StatusCode.ShouldBe(HttpStatusCode.OK, await response.Content.ReadAsStringAsync(Cancellation));
        var changed = (await response.Content.ReadFromJsonAsync<CandidateResponse>(Cancellation)).ShouldNotBeNull();
        changed.ShouldSatisfyAllConditions(
            c => c.Name.ShouldBe("Produkt"),
            c => c.Vendor.ShouldBe("Anbieter"),
            c => c.DirectoryProduct.ShouldBe(new CandidateDirectoryProductResponse(product.Id, "Beispiel Office")),
            c => c.ModifiedAt.ShouldBe(Clock.GetUtcNow()));
        response.Headers.ETag.ShouldNotBeNull().ToString().ShouldNotBe(before);

        // The same product again changes nothing.
        using var again = await client.PatchCurrentAsync(CandidatePath(candidate.Id), new { softwareProductId = product.Id }, Cancellation);
        again.StatusCode.ShouldBe(HttpStatusCode.OK);
        again.Headers.ETag.ShouldNotBeNull().ToString().ShouldBe(response.Headers.ETag.ToString());
    }

    [Fact]
    public async Task Link_CandidateLinkedToAnotherProduct_Returns400AndKeepsItsProduct()
    {
        SoftwareProduct linked = ASoftwareProduct().Named("Beispiel Office");
        SoftwareProduct other = ASoftwareProduct().Named("Anderes Office");
        await StoreAsync(linked, other);
        var (_, candidate) = await StoreCandidateAsync(linked.Id);
        using var client = CreateClient(TestUsers.EditorA);

        using var response = await client.PatchCurrentAsync(
            CandidatePath(candidate.Id), new { softwareProductId = other.Id, name = "Umbenannt" }, Cancellation);

        await ShouldBeValidationProblemAsync(response, "softwareProductId");
        var stored = await StoredCandidateAsync(candidate.Id);
        stored.SoftwareProductId.ShouldBe(linked.Id);
        stored.Name.ShouldBe("Produkt");
    }

    [Fact]
    public async Task Link_ProductAnotherCandidateOfTheProjectHas_Returns409CandidateDuplicate()
    {
        SoftwareProduct product = ASoftwareProduct().Named("Beispiel Office");
        await StoreAsync(product);
        var (project, candidate) = await StoreCandidateAsync();
        using var client = CreateClient(TestUsers.EditorA);
        (await client.PostAsJsonAsync(CandidatesPath(project.Id), new { softwareProductId = product.Id }, Cancellation))
            .StatusCode.ShouldBe(HttpStatusCode.Created);

        using var response = await client.PatchCurrentAsync(CandidatePath(candidate.Id), new { softwareProductId = product.Id }, Cancellation);

        await ShouldBeDuplicateAsync(response);
        (await StoredCandidateAsync(candidate.Id)).SoftwareProductId.ShouldBeNull();
    }

    /// <summary>
    /// #562, owner decision O-S9-3 (b): a link stored before its product was merged keeps the
    /// duplicate's id and still counts for the target — the product is in the project once, by
    /// whichever of the two ids the request names it.
    /// </summary>
    [Theory(DisplayName = "INV:PUB-07 " + nameof(Add_ProductOfALinkStoredBeforeItsMerge_Returns409CandidateDuplicateAndRewritesNothing))]
    [Trait("Invariant", "PUB-07")]
    [InlineData(false)]
    [InlineData(true)]
    public async Task Add_ProductOfALinkStoredBeforeItsMerge_Returns409CandidateDuplicateAndRewritesNothing(bool byTheDuplicate)
    {
        SoftwareProduct target = ASoftwareProduct().Named("Beispiel Office");
        SoftwareProduct duplicate = ASoftwareProduct().Named("Beispiel Ofice");
        await StoreAsync(target, duplicate);
        var (project, candidate) = await StoreCandidateAsync(duplicate.Id);
        await MergeAsync(duplicate.Id, target.Id);
        using var client = CreateClient(TestUsers.EditorA);

        using var response = await client.PostAsJsonAsync(
            CandidatesPath(project.Id), new { softwareProductId = byTheDuplicate ? duplicate.Id : target.Id }, Cancellation);

        await ShouldBeDuplicateAsync(response);
        (await CandidatesOfAsync(project.Id)).ShouldBe(1);
        (await StoredCandidateAsync(candidate.Id)).SoftwareProductId.ShouldBe(duplicate.Id);

        // Another project of the organisation does not have the product.
        var other = await StoreProjectAsync();
        (await client.PostAsJsonAsync(CandidatesPath(other.Id), new { softwareProductId = target.Id }, Cancellation))
            .StatusCode.ShouldBe(HttpStatusCode.Created);
    }

    /// <summary>
    /// #562 with the merge between a request's first read of the product and its check: the
    /// request waits for the project's row, the product of the project's candidate is merged into
    /// the one the request names, and the check — made under the lock, with the directory as it is
    /// then — refuses the request.
    /// </summary>
    [Fact(DisplayName = "INV:PUB-07 " + nameof(Add_WhileTheProjectIsHeldAndItsLinkedProductIsMergedIntoTheNamedOne_WaitsAndReturns409))]
    [Trait("Invariant", "PUB-07")]
    public async Task Add_WhileTheProjectIsHeldAndItsLinkedProductIsMergedIntoTheNamedOne_WaitsAndReturns409()
    {
        SoftwareProduct target = ASoftwareProduct().Named("Beispiel Office");
        SoftwareProduct duplicate = ASoftwareProduct().Named("Beispiel Ofice");
        await StoreAsync(target, duplicate);
        var (project, candidate) = await StoreCandidateAsync(duplicate.Id);
        using var client = CreateClient(TestUsers.EditorA);

        await using var holder = Workspace();
        await using (var transaction = await holder.Database.BeginTransactionAsync(Cancellation))
        {
            await holder.Database.ExecuteSqlAsync(
                $"""SELECT 1 FROM workspace."ProcurementProjects" WHERE "Id" = {project.Id} FOR UPDATE""", Cancellation);

            var request = client.PostAsJsonAsync(CandidatesPath(project.Id), new { softwareProductId = target.Id }, Cancellation);
            await Task.Delay(TimeSpan.FromSeconds(1), Cancellation);
            request.IsCompleted.ShouldBeFalse("The request must wait for the project's row.");
            await MergeAsync(duplicate.Id, target.Id);
            await transaction.CommitAsync(Cancellation);

            using var response = await request;
            await ShouldBeDuplicateAsync(response);
        }

        (await CandidatesOfAsync(project.Id)).ShouldBe(1);
        (await StoredCandidateAsync(candidate.Id)).SoftwareProductId.ShouldBe(duplicate.Id);
    }

    /// <summary>
    /// #562: a candidate linked before the merge is linked to the target already — naming the
    /// target changes nothing (no 400, no version, the stored id stays), and every read names the
    /// target.
    /// </summary>
    [Fact(DisplayName = "INV:PUB-07 " + nameof(Link_CandidateLinkedBeforeTheMergeToTheTarget_ChangesNothingAndKeepsTheStoredId))]
    [Trait("Invariant", "PUB-07")]
    public async Task Link_CandidateLinkedBeforeTheMergeToTheTarget_ChangesNothingAndKeepsTheStoredId()
    {
        SoftwareProduct target = ASoftwareProduct().Named("Beispiel Office");
        SoftwareProduct duplicate = ASoftwareProduct().Named("Beispiel Ofice");
        SoftwareProduct other = ASoftwareProduct().Named("Anderes Office");
        await StoreAsync(target, duplicate, other);
        var (_, candidate) = await StoreCandidateAsync(duplicate.Id);
        await MergeAsync(duplicate.Id, target.Id);
        using var client = CreateClient(TestUsers.EditorA);
        var before = await client.TagOfAsync(CandidatePath(candidate.Id), Cancellation);

        using var response = await client.PatchCurrentAsync(CandidatePath(candidate.Id), new { softwareProductId = target.Id }, Cancellation);

        response.StatusCode.ShouldBe(HttpStatusCode.OK, await response.Content.ReadAsStringAsync(Cancellation));
        response.Headers.ETag.ShouldNotBeNull().ToString().ShouldBe(before);
        var changed = (await response.Content.ReadFromJsonAsync<CandidateResponse>(Cancellation)).ShouldNotBeNull();
        changed.DirectoryProduct.ShouldBe(new CandidateDirectoryProductResponse(target.Id, "Beispiel Office"));
        (await ReadAsync(client, candidate.Id)).DirectoryProduct.ShouldBe(new CandidateDirectoryProductResponse(target.Id, "Beispiel Office"));
        (await StoredCandidateAsync(candidate.Id)).SoftwareProductId.ShouldBe(duplicate.Id);

        // Another product is still another product.
        using var another = await client.PatchCurrentAsync(CandidatePath(candidate.Id), new { softwareProductId = other.Id }, Cancellation);
        await ShouldBeValidationProblemAsync(another, "softwareProductId");
        (await StoredCandidateAsync(candidate.Id)).SoftwareProductId.ShouldBe(duplicate.Id);
    }

    /// <summary>#562: the link of S33 is refused for the target of a product another candidate of the project was linked to before the merge.</summary>
    [Fact(DisplayName = "INV:PUB-07 " + nameof(Link_TargetOfAProductAnotherCandidateWasLinkedToBeforeTheMerge_Returns409CandidateDuplicate))]
    [Trait("Invariant", "PUB-07")]
    public async Task Link_TargetOfAProductAnotherCandidateWasLinkedToBeforeTheMerge_Returns409CandidateDuplicate()
    {
        SoftwareProduct target = ASoftwareProduct().Named("Beispiel Office");
        SoftwareProduct duplicate = ASoftwareProduct().Named("Beispiel Ofice");
        await StoreAsync(target, duplicate);
        var (project, linked) = await StoreCandidateAsync(duplicate.Id);
        await MergeAsync(duplicate.Id, target.Id);
        using var client = CreateClient(TestUsers.EditorA);
        using var created = await client.PostAsJsonAsync(CandidatesPath(project.Id), new { name = "Noch eines" }, Cancellation);
        var unlinked = (await created.Content.ReadFromJsonAsync<CandidateResponse>(Cancellation)).ShouldNotBeNull();

        using var response = await client.PatchCurrentAsync(CandidatePath(unlinked.Id), new { softwareProductId = target.Id }, Cancellation);

        await ShouldBeDuplicateAsync(response);
        (await StoredCandidateAsync(unlinked.Id)).SoftwareProductId.ShouldBeNull();
        (await StoredCandidateAsync(linked.Id)).SoftwareProductId.ShouldBe(duplicate.Id);
    }

    [Fact]
    public async Task Link_UnknownProductOrStaleTag_IsRefusedAndLinksNothing()
    {
        var (_, candidate) = await StoreCandidateAsync();
        SoftwareProduct product = ASoftwareProduct().Named("Beispiel Office");
        await StoreAsync(product);
        using var client = CreateClient(TestUsers.EditorA);

        using var unknown = await client.PatchCurrentAsync(CandidatePath(candidate.Id), new { softwareProductId = Guid.NewGuid() }, Cancellation);
        using var stale = await client.SendWithTagAsync(
            HttpMethod.Patch, CandidatePath(candidate.Id), new { softwareProductId = product.Id }, "\"stale\"", Cancellation);

        await ShouldBeValidationProblemAsync(unknown, "softwareProductId");
        stale.StatusCode.ShouldBe(HttpStatusCode.Conflict);
        (await TypeOfAsync(stale)).ShouldEndWith("/problems/" + ProblemTypes.Conflict);
        (await StoredCandidateAsync(candidate.Id)).SoftwareProductId.ShouldBeNull();
    }

    private static string ProjectPath(Guid id) => $"/api/v1/projects/{id}";

    private static string CandidatesPath(Guid projectId) => $"/api/v1/projects/{projectId}/candidates";

    private static string CandidatePath(Guid id) => $"/api/v1/candidates/{id}";

    private static async Task<CandidateResponse> ReadAsync(HttpClient client, Guid id) =>
        (await client.GetFromJsonAsync<CandidateResponse>(CandidatePath(id), Cancellation)).ShouldNotBeNull();

    private async Task<ProcurementProject> StoreProjectAsync()
    {
        var project = ProcurementProject.Create(Fixture.A.Id, "Projekt", TestUsers.OwnerA.Id, Clock.GetUtcNow());
        await StoreAsync(project);
        return project;
    }

    /// <summary>A project of A with one candidate „Produkt“ by „Anbieter“, linked to <paramref name="softwareProductId"/> when given.</summary>
    private async Task<(ProcurementProject Project, CandidateProduct Candidate)> StoreCandidateAsync(Guid? softwareProductId = null)
    {
        var now = Clock.GetUtcNow();
        var project = ProcurementProject.Create(Fixture.A.Id, "Projekt", TestUsers.OwnerA.Id, now);
        var candidate = CandidateProduct.Create(project, new CandidateFacts("Produkt", "Anbieter", null, null), now);
        if (softwareProductId is { } id)
        {
            candidate.LinkSoftwareProduct(id);
        }

        await StoreAsync(project, candidate, CandidatePrivateSection.Of(candidate, null, null));
        return (project, candidate);
    }

    private async Task<CandidateProduct> StoredCandidateAsync(Guid id)
    {
        await using var db = Workspace();
        return await db.CandidateProducts.AsNoTracking().SingleAsync(c => c.Id == id, Cancellation);
    }

    private async Task<int> CandidatesOfAsync(Guid projectId)
    {
        await using var db = Workspace();
        return await db.CandidateProducts.CountAsync(c => c.ProcurementProjectId == projectId, Cancellation);
    }

    /// <summary>A PlatformAdmin's merge of a stored product into another (SPEC §8.31): the duplicate then means the target.</summary>
    private Task MergeAsync(Guid duplicateId, Guid targetId) =>
        ProductMerges.MergeAsync(Api.ConnectionString, duplicateId, targetId, Cancellation);

    private WorkspaceDbContext Workspace() => new(
        new DbContextOptionsBuilder<WorkspaceDbContext>().UseNpgsql(Api.ConnectionString).Options,
        FixedOrganizationContext.Of(Fixture.A.Id, Fixture.B.Id));

    private static async Task ShouldBeDuplicateAsync(HttpResponseMessage response)
    {
        var text = await response.Content.ReadAsStringAsync(Cancellation);
        response.StatusCode.ShouldBe(HttpStatusCode.Conflict, text);
        using var body = JsonDocument.Parse(text);
        body.RootElement.GetProperty("type").GetString().ShouldNotBeNull().ShouldEndWith("/problems/" + ProblemTypes.CandidateDuplicate);
    }

    private static async Task ShouldBeValidationProblemAsync(HttpResponseMessage response, params string[] errorKeys)
    {
        var text = await response.Content.ReadAsStringAsync(Cancellation);
        response.StatusCode.ShouldBe(HttpStatusCode.BadRequest, text);
        using var body = JsonDocument.Parse(text);
        body.RootElement.GetProperty("type").GetString().ShouldNotBeNull().ShouldEndWith("/problems/" + ProblemTypes.Validation);
        body.RootElement.GetProperty("errors").EnumerateObject().Select(p => p.Name).ShouldBe(errorKeys, ignoreOrder: true);
    }

    private static async Task<string> TypeOfAsync(HttpResponseMessage response)
    {
        using var body = JsonDocument.Parse(await response.Content.ReadAsStringAsync(Cancellation));
        return body.RootElement.GetProperty("type").GetString()!;
    }
}
