// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

using System.Reflection;
using System.Text.RegularExpressions;
using ProcureAccess.Modules.Directory.Domain;
using ProcureAccess.Modules.Directory.Publication;
using ProcureAccess.Tests.Architecture.Modules;
using Shouldly;
using Xunit;

namespace ProcureAccess.Tests.Architecture.PublishedDirectory;

/// <summary>
/// PUB-01 and ARC-07, construction part (ARCHITECTURE §4.3, §5.5; S7-21, owner decision 1 (a);
/// S7-22): a published entry or version is constructed only at the call sites listed in
/// <see cref="ConstructionAllowList"/>, which holds <c>PublishedEntryFactory</c> alone. The second
/// half of ARC-07 — which services call the factory and which call
/// <c>ProductIdentityResolver.Create</c> — is
/// <see cref="FactoryAndResolverCreate_ProductionSources_AreCalledOnlyByTheWritePaths"/> (S8-10).
/// </summary>
/// <remarks>
/// <para>A source scan, as TEN-02: a type-level rule cannot tell "constructs" from "uses", and
/// the context, the configurations and the interceptor all use the two types. The constructors
/// are private, so <c>new</c> outside the entity does not compile; what the scan guards is the
/// call of the entities' <c>Create</c> methods. Test code is not scanned: builders construct
/// entries directly.</para>
/// <para>The second test guards the other way around a stored version (PUB-13): the immutability
/// interceptor sees only <c>SaveChanges</c>, so the Directory module uses no bulk statement
/// (<c>ExecuteUpdate</c>, <c>ExecuteDelete</c>). Raw SQL is already allow-listed per call site by
/// <c>IgnoreQueryFiltersAllowListTests</c> (TEN-02), which has no entry for this module.</para>
/// </remarks>
public partial class PublishedEntryConstructionTests
{
    private static readonly string[] ProductionFolders = ["src", "API", "DAL", "SERVICES"];

    private const string DirectoryModuleFolder = "src/ProcureAccess.Modules.Directory";

    private const string Factory = DirectoryModuleFolder + "/Publication/PublishedEntryFactory.cs";

    /// <summary>
    /// Allowed call sites: repository-relative path → expected number of constructions in that
    /// file. The factory builds the entry once and the version once (<c>Build</c>); nothing else
    /// belongs here.
    /// </summary>
    private static readonly IReadOnlyDictionary<string, int> ConstructionAllowList =
        new Dictionary<string, int>(StringComparer.Ordinal) { [Factory] = 2 };

    [Fact(DisplayName = "INV:ARC-07 " + nameof(PublishedEntryAndVersion_ProductionSources_AreConstructedOnlyAtAllowListedCallSites))]
    [Trait("Invariant", "ARC-07")]
    public void PublishedEntryAndVersion_ProductionSources_AreConstructedOnlyAtAllowListedCallSites()
    {
        var found = ProductionSources(ProductionFolders)
            .Select(file => (file.Path, Count: CountMatches(file.FullPath, Construction())))
            .Where(hit => hit.Count > 0)
            .ToDictionary(hit => hit.Path, hit => hit.Count, StringComparer.Ordinal);

        found.ShouldBe(ConstructionAllowList, ignoreOrder: true,
            "Only PublishedEntryFactory constructs a PublishedEntry or a PublishedEntryVersion (PUB-01, ARC-07): " +
            $"list a call site with its reason in {nameof(ConstructionAllowList)}.");
    }

    /// <summary>
    /// PUB-01: the constructors are not public, so <c>new</c> compiles only inside the entities, and
    /// the one caller of their <c>Create</c> methods is the factory — the scan above with the name
    /// of the only file it may find.
    /// </summary>
    [Fact(DisplayName = "INV:PUB-01 " + nameof(PublishedEntryAndVersion_Construction_IsTheFactoryAlone))]
    [Trait("Invariant", "PUB-01")]
    public void PublishedEntryAndVersion_Construction_IsTheFactoryAlone()
    {
        foreach (var entity in new[] { typeof(PublishedEntry), typeof(PublishedEntryVersion) })
        {
            entity.GetConstructors(BindingFlags.Public | BindingFlags.Instance).ShouldBeEmpty($"{entity.Name} has a public constructor.");
            entity.IsPublic.ShouldBeFalse();
        }

        typeof(PublishedEntryFactory).IsPublic.ShouldBeFalse("only the write paths inside the module and the gateway reach the factory");
        ProductionSources(ProductionFolders)
            .Where(file => CountMatches(file.FullPath, Construction()) > 0)
            .Select(file => file.Path)
            .ShouldBe([Factory]);
    }

    [Fact(DisplayName = "INV:ARC-07 " + nameof(ConstructionScan_KnownCalls_AreFound))]
    [Trait("Invariant", "ARC-07")]
    public void ConstructionScan_KnownCalls_AreFound()
    {
        // The scan must not pass because it finds nothing at all: these are the forms it has to see.
        Construction().Count("var entry = PublishedEntry.Create(product, channel, origin, profile, now);").ShouldBe(1);
        Construction().Count("return PublishedEntryVersion.Create(entry, 1, now, release, true, id, hash);").ShouldBe(1);
        Construction().Count("Domain.PublishedEntry.Create(\n    product);").ShouldBe(1);
        Construction().Count("NotAPublishedEntry.Create(x); PublishedEntryBuilder.Create(x); SoftwareProduct.Create(x)").ShouldBe(0);

        // And the entities are where the scan looks, with the methods it looks for.
        var root = ProjectGraph.FindRepositoryRoot();
        foreach (var entity in new[] { "PublishedEntry", "PublishedEntryVersion" })
        {
            File.ReadAllText(Path.Combine(root, DirectoryModuleFolder, "Domain", entity + ".cs"))
                .ShouldContain($"public static {entity} Create(");
        }
    }

    /// <summary>
    /// ARC-07, second half (S8-10): who calls the factory and who creates a product identity. The
    /// write paths are listed as they are built — Flow B's <c>PublicationService</c>, since S8-13
    /// Flow D's <c>ContributionService</c>, which publishes and never creates a product (PUB-03),
    /// and since S8-17 Flow E's <c>VendorPublicationService</c>, which may create one like Flow B —
    /// the three services of ARC-07 — and beside them only the seeder of the test directory,
    /// which runs in Development and E2E alone (S7-24, SEC-06). Since S8-22a the PlatformAdmin's
    /// acceptance of a product request creates an identity too, without publishing anything.
    /// </summary>
    [Fact(DisplayName = "INV:ARC-07 INV:PUB-03 " + nameof(FactoryAndResolverCreate_ProductionSources_AreCalledOnlyByTheWritePaths))]
    [Trait("Invariant", "ARC-07")]
    [Trait("Invariant", "PUB-03")]
    public void FactoryAndResolverCreate_ProductionSources_AreCalledOnlyByTheWritePaths()
    {
        string[] creators =
        [
            DirectoryModuleFolder + "/Publication/PublicationService.cs",
            DirectoryModuleFolder + "/VendorPublications/VendorPublicationService.cs",
            DirectoryModuleFolder + "/Seeding/TestDirectorySeeder.cs",
        ];
        string[] callers = [.. creators, DirectoryModuleFolder + "/Contribution/ContributionService.cs"];

        // The PlatformAdmin's acceptance of a product request creates the identity Flow D may not (S8-22a, R-ADM-02); it publishes nothing.
        creators = [.. creators, DirectoryModuleFolder + "/Administration/ProductRequestAdministration.cs"];

        // Both types are internal to the module, so nothing outside it can call them.
        typeof(PublishedEntryFactory).IsPublic.ShouldBeFalse();
        typeof(ProcureAccess.Modules.Directory.Identity.ProductIdentityResolver).IsPublic.ShouldBeFalse();
        var sources = ProductionSources([DirectoryModuleFolder]).ToList();
        sources.Where(file => CountMatches(file.FullPath, FactoryCall()) > 0).Select(file => file.Path)
            .ShouldBe(callers, ignoreOrder: true, "Only a write path publishes through PublishedEntryFactory (ARC-07).");
        sources.Where(file => CountMatches(file.FullPath, IdentityCreation()) > 0).Select(file => file.Path)
            .ShouldBe(creators, ignoreOrder: true, "Only Flows B and E and the acceptance of a product request create a product identity (ARC-07, PUB-03).");

        // The forms the scan has to see, and one it must not take for a call.
        FactoryCall().Count("var result = await factory.PublishAsync(request, ct);").ShouldBe(1);
        FactoryCall().Count("public async Task<PublicationResult> PublishAsync(PublicationRequest request)").ShouldBe(0);
        IdentityCreation().Count("productId = resolver.Create(name, vendor, website).Id;").ShouldBe(1);
        IdentityCreation().Count("var product = SoftwareProduct.Create(name, vendor, website, now);").ShouldBe(0);
    }

    /// <summary>
    /// ARC-07 and PUB-07 (S8-26; S7-23 open point 2): each of the three write paths takes the
    /// product a statement is about through <c>ProductIdentityResolver.ResolveAsync</c> — a merged
    /// product means its target — before it calls the factory, so none of them resolves a chosen
    /// product on its own. Other callers of <c>ResolveAsync</c> are reads and the merge, which
    /// publish nothing and are not counted here.
    /// </summary>
    [Fact(DisplayName = "INV:ARC-07 INV:PUB-07 " + nameof(WritePaths_ProductionSources_EachTakeTheirProductThroughTheResolver))]
    [Trait("Invariant", "ARC-07")]
    [Trait("Invariant", "PUB-07")]
    public void WritePaths_ProductionSources_EachTakeTheirProductThroughTheResolver()
    {
        var root = ProjectGraph.FindRepositoryRoot();
        string[] writePaths =
        [
            DirectoryModuleFolder + "/Publication/PublicationService.cs",
            DirectoryModuleFolder + "/Contribution/ContributionService.cs",
            DirectoryModuleFolder + "/VendorPublications/VendorPublicationService.cs",
        ];

        foreach (var path in writePaths)
        {
            var file = Path.Combine(root, path);
            CountMatches(file, FactoryCall()).ShouldBeGreaterThan(0, $"{path} publishes through the factory");
            CountMatches(file, IdentityResolution()).ShouldBeGreaterThan(0, $"{path} must take its product through ProductIdentityResolver.ResolveAsync (PUB-07)");
        }

        IdentityResolution().Count("if (await resolver.ResolveAsync(chosen, cancellationToken) is not { } resolved)").ShouldBe(1);
        IdentityResolution().Count("var resolved = await selections.ResolveAsync(release, query, cancellationToken);").ShouldBe(0);
    }

    /// <summary>
    /// ARC-07, the test side (S8-26, owner decision D1 (a)): test code constructs a published entry
    /// or version only in the builder of <c>Tests.Shared</c> — for a stored row in a state no path
    /// produces — and in the unit tests of the two entities. Every other test gets its entries from
    /// the builder, the seeder or a real write path; the contract tests across the paths
    /// (<c>WritePath…ContractTests</c>) use the endpoints alone.
    /// </summary>
    [Fact(DisplayName = "INV:ARC-07 " + nameof(PublishedEntryAndVersion_TestSources_AreConstructedOnlyByTheBuilderAndTheEntityTests))]
    [Trait("Invariant", "ARC-07")]
    public void PublishedEntryAndVersion_TestSources_AreConstructedOnlyByTheBuilderAndTheEntityTests()
    {
        string[] allowed =
        [
            "tests/ProcureAccess.Tests.Shared/Builders/PublishedDirectory/PublishedEntryBuilder.cs",
            "tests/ProcureAccess.Tests.Unit/PublishedDirectory/PublishedEntryTests.cs",
            "tests/ProcureAccess.Tests.Unit/PublishedDirectory/PublishedEntryVersionTests.cs",
            // This file: the forms the scan has to see, as text.
            "tests/ProcureAccess.Tests.Architecture/PublishedDirectory/PublishedEntryConstructionTests.cs",
        ];

        ProductionSources(["tests"])
            .Where(file => CountMatches(file.FullPath, Construction()) > 0)
            .Select(file => file.Path)
            .ShouldBe(allowed, ignoreOrder: true, "A test takes a published entry from PublishedEntryBuilder, the seeder or a write path (ARC-07).");

        // The contract tests across the write paths use neither: every entry of theirs comes from an endpoint.
        var contracts = ProductionSources(["tests/ProcureAccess.Tests.Integration/PublishedDirectory"])
            .Where(file => Path.GetFileName(file.Path).StartsWith("WritePath", StringComparison.Ordinal))
            .ToList();
        contracts.Count.ShouldBeGreaterThanOrEqualTo(4, "the base and the three contract classes of S8-26");
        foreach (var file in contracts)
        {
            CountMatches(file.FullPath, EntryBuilder()).ShouldBe(0, $"{file.Path} publishes through the endpoints only");
        }

        EntryBuilder().Count("await StoreAsync(AVendorPublication().About(product).Build().RowsWithoutProduct); APublishedEntry(); AnExperienceReport()").ShouldBe(3);
        EntryBuilder().Count("SoftwareProduct product = ASoftwareProduct().Named(name);").ShouldBe(0);
    }

    [Fact(DisplayName = "INV:PUB-13 " + nameof(DirectoryModule_Sources_UseNoBulkStatementAroundTheInterceptor))]
    [Trait("Invariant", "PUB-13")]
    public void DirectoryModule_Sources_UseNoBulkStatementAroundTheInterceptor()
    {
        var sources = ProductionSources([DirectoryModuleFolder]).ToList();

        sources.ShouldNotBeEmpty();
        sources.Where(file => CountMatches(file.FullPath, BulkStatement()) > 0).Select(file => file.Path).ShouldBeEmpty(
            "ExecuteUpdate and ExecuteDelete bypass DirectoryImmutabilityInterceptor (PUB-13): change entities and save them.");
        BulkStatement().Count("await db.PublishedAssessments.ExecuteDeleteAsync(ct); query.ExecuteUpdate(s => s);").ShouldBe(2);
    }

    /// <summary>The production <c>.cs</c> files below <paramref name="folders"/>, without build output and migrations.</summary>
    private static IEnumerable<(string Path, string FullPath)> ProductionSources(IEnumerable<string> folders)
    {
        var root = ProjectGraph.FindRepositoryRoot();
        return folders
            .Select(folder => Path.Combine(root, folder))
            .Where(Directory.Exists)
            .SelectMany(folder => Directory.EnumerateFiles(folder, "*.cs", SearchOption.AllDirectories))
            .Select(file => (Path: Path.GetRelativePath(root, file).Replace('\\', '/'), FullPath: file))
            .Where(file => !file.Path.Contains("/bin/", StringComparison.Ordinal) && !file.Path.Contains("/obj/", StringComparison.Ordinal));
    }

    /// <summary>Matches in the code of a file; comment lines name the methods without calling them.</summary>
    private static int CountMatches(string file, Regex pattern) =>
        pattern.Count(string.Join('\n', File.ReadLines(file).Where(line => !line.TrimStart().StartsWith("//", StringComparison.Ordinal))));

    /// <summary><c>PublishedEntry.Create(</c> and <c>PublishedEntryVersion.Create(</c>, also across a line break.</summary>
    [GeneratedRegex(@"\bPublishedEntry(Version)?\s*\.\s*Create\s*\(")]
    private static partial Regex Construction();

    /// <summary>A call of <c>PublishAsync</c> on something: in the Directory module only the factory has that method to call.</summary>
    [GeneratedRegex(@"\.\s*PublishAsync\s*\(")]
    private static partial Regex FactoryCall();

    /// <summary><c>resolver.Create(</c>: the resolver is injected under this name wherever the module uses it.</summary>
    [GeneratedRegex(@"\bresolver\s*\.\s*Create\s*\(", RegexOptions.IgnoreCase)]
    private static partial Regex IdentityCreation();

    /// <summary><c>resolver.ResolveAsync(</c>: the identity resolver under its injected name, not the catalog's selection resolver.</summary>
    [GeneratedRegex(@"\bresolver\s*\.\s*ResolveAsync\s*\(")]
    private static partial Regex IdentityResolution();

    /// <summary>The entry builders of <c>DirectoryData</c> and the builder type itself.</summary>
    [GeneratedRegex(@"\b(APublishedEntry|AVendorPublication|AnExperienceReport)\s*\(|\bPublishedEntryBuilder\b")]
    private static partial Regex EntryBuilder();

    [GeneratedRegex(@"\.\s*Execute(Update|Delete)(Async)?\s*\(")]
    private static partial Regex BulkStatement();
}
