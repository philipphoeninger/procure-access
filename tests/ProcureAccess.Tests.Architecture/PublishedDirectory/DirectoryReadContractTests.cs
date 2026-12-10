// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

using System.Reflection;
using System.Text.RegularExpressions;
using ProcureAccess.Modules.Directory.Administration;
using ProcureAccess.Modules.Directory.Contracts;
using ProcureAccess.Modules.Directory.Contribution;
using ProcureAccess.Modules.Directory.Domain;
using ProcureAccess.Modules.Directory.Entries;
using ProcureAccess.Modules.Directory.Identity;
using ProcureAccess.Modules.Directory.MyContributions;
using ProcureAccess.Modules.Directory.Projection;
using ProcureAccess.Modules.Directory.Search;
using ProcureAccess.Modules.Directory.VendorPublications;
using ProcureAccess.Modules.IdentityAccess.Contracts.Contributors;
using ProcureAccess.Tests.Architecture.Modules;
using Shouldly;
using Xunit;

namespace ProcureAccess.Tests.Architecture.PublishedDirectory;

/// <summary>
/// What the read types of the directory can hold at all (S7-27a; TESTING §4.1, §4.3): reflection
/// over every type a directory endpoint serialises and over the stored entities. The integration
/// tests (<c>ProductPageTests</c>) check the answers; these fail already when a type gains a place
/// for a verdict, a stored fulfilment result or a way back to an account.
/// </summary>
public partial class DirectoryReadContractTests
{
    private const BindingFlags AllInstance = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance;

    /// <summary>The answers of the directory endpoints; a new endpoint adds its answer type here.</summary>
    private static readonly Type[] Answers =
    [
        typeof(DirectorySearchResponse), typeof(DirectoryProductResponse), typeof(ProductEntriesResponse), typeof(EntryDetailResponse),
        typeof(IdentityMatchesResponse), typeof(ContributionResponse), typeof(ContributionCriteriaResponse),
        typeof(ProductRequestResponse), typeof(VendorPublicationResponse), typeof(VendorPublicationPreviewResponse),
        typeof(MyContributionsResponse), typeof(ProductIdentityResponse),

        // The administration's answers (S8-22a): not public, but held to the same rules — no verdict, no way to an account.
        typeof(OpenProductRequestsResponse), typeof(AcceptedProductRequestResponse), typeof(RejectedProductRequestResponse),
        typeof(MergedProductResponse),
    ];

    private static readonly string[] CountNames =
    [
        nameof(FulfillmentCounts.Fulfilled), nameof(FulfillmentCounts.SlightRestriction), nameof(FulfillmentCounts.Restriction),
        nameof(FulfillmentCounts.Barrier), nameof(FulfillmentCounts.Blockade), nameof(FulfillmentCounts.NotApplicable),
        nameof(FulfillmentCounts.Unknown), nameof(FulfillmentCounts.NotCovered),
    ];

    [Fact(DisplayName = "INV:SIG-02 " + nameof(ReadTypes_Properties_NameNoScoreRatingPercentageOverallOrAverage))]
    [Trait("Invariant", "SIG-02")]
    public void ReadTypes_Properties_NameNoScoreRatingPercentageOverallOrAverage()
    {
        var read = ReadTypes();

        read.ShouldContain(typeof(EntryResponse));
        read.ShouldContain(typeof(ExperienceReportResponse));
        read.ShouldContain(typeof(FulfillmentCounts));
        read.ShouldContain(typeof(DirectoryProductSummary));
        read.ShouldContain(typeof(EntryAssessmentResponse));
        read.ShouldContain(typeof(ComparisonResponse));
        read.ShouldContain(typeof(EntryProcedureAnswerResponse));
        PropertyNames(read).Where(name => Verdict().IsMatch(name)).ShouldBeEmpty(
            "No directory answer has a place for an overall verdict (SIG-02).");
    }

    [Fact(DisplayName = "INV:SIG-07 " + nameof(FulfillmentCounts_Properties_AreExactlyTheEightCountsAndOnlyOnATestResultEntry))]
    [Trait("Invariant", "SIG-07")]
    public void FulfillmentCounts_Properties_AreExactlyTheEightCountsAndOnlyOnATestResultEntry()
    {
        // Eight numbers and nothing computed from them: no total, no relevant or conformant criteria.
        typeof(FulfillmentCounts).GetProperties(AllInstance).Where(p => p.Name != "EqualityContract")
            .Select(p => (p.Name, p.PropertyType))
            .ShouldBe(CountNames.Select(name => (name, typeof(int))));

        // The counts hang on a test-result entry and nowhere else: not on the product, not on a
        // search result, not on an experience report (SIG-06, SIG-14).
        ReadTypes()
            .Where(type => type.GetProperties(AllInstance).Any(p => Unwrapped(p.PropertyType) == typeof(FulfillmentCounts)))
            .ShouldBe([typeof(EntryResponse)]);
        // The compared list is named beside the entries and holds no number (owner decision S7-27b 1 (a)).
        typeof(ComparisonResponse).GetProperties(AllInstance).Where(p => p.Name != "EqualityContract")
            .Select(p => (p.Name, p.PropertyType))
            .ShouldBe([("ConfigurationId", typeof(Guid)), ("Name", typeof(string)), ("Release", typeof(string))]);
        Reachable(typeof(EntryResponse)).ShouldNotContain(typeof(ComparisonResponse));
        var reportSide = Reachable(typeof(ExperienceReportResponse));
        reportSide.ShouldNotContain(typeof(FulfillmentCounts));
        reportSide.ShouldNotContain(typeof(DocumentationResponse));
        reportSide.ShouldNotContain(typeof(EntryProcedureAnswerResponse));
        typeof(ExperienceReportResponse).GetProperty("WasTested", AllInstance).ShouldBeNull("SIG-12");
    }

    [Fact(DisplayName = "INV:SIG-04 " + nameof(EntryResponse_TheTwoSignals_AreTwoBranchesWithoutACommonType))]
    [Trait("Invariant", "SIG-04")]
    public void EntryResponse_TheTwoSignals_AreTwoBranchesWithoutACommonType()
    {
        typeof(EntryResponse).GetProperty(nameof(EntryResponse.Documentation))!.PropertyType.ShouldBe(typeof(DocumentationResponse));
        Unwrapped(typeof(EntryResponse).GetProperty(nameof(EntryResponse.Fulfillment))!.PropertyType).ShouldBe(typeof(FulfillmentCounts));

        var documentation = Reachable(typeof(DocumentationResponse));
        var fulfillment = Reachable(typeof(FulfillmentCounts));
        documentation.Intersect(fulfillment).ShouldBeEmpty();
        PropertyNames(documentation).Intersect(PropertyNames(fulfillment)).ShouldBeEmpty();
        // No number in the stored signal that could be read as a level, and no text in the computed one.
        documentation.SelectMany(t => t.GetProperties(AllInstance)).ShouldAllBe(p => p.PropertyType != typeof(int));
    }

    [Fact(DisplayName = "INV:SIG-05 " + nameof(DirectoryEntities_Properties_StoreNoFulfilmentResult))]
    [Trait("Invariant", "SIG-05")]
    public void DirectoryEntities_Properties_StoreNoFulfilmentResult()
    {
        var entities = typeof(PublishedEntry).Assembly.GetTypes()
            .Where(type => type.Namespace == typeof(PublishedEntry).Namespace && type is { IsClass: true } && !IsCompilerGenerated(type))
            .ToList();
        entities.ShouldContain(typeof(PublishedEntryVersion));
        entities.ShouldContain(typeof(SoftwareProduct));
        var properties = entities.SelectMany(type => type.GetProperties(AllInstance | BindingFlags.DeclaredOnly)
            .Select(property => (Type: type, Property: property))).ToList();

        // The one stored level is the statement about one criterion; a product, an entry and a
        // version have none.
        properties.Where(p => Unwrapped(p.Property.PropertyType) == typeof(Fulfillment))
            .Select(p => $"{p.Type.Name}.{p.Property.Name}")
            .ShouldBe([$"{nameof(PublishedAssessment)}.{nameof(PublishedAssessment.Fulfillment)}"]);
        // Nothing projected or counted is an entity property.
        properties.Where(p => Unwrapped(p.Property.PropertyType) == typeof(ProjectedFulfillment)
                || Unwrapped(p.Property.PropertyType) == typeof(FulfillmentCounts))
            .ShouldBeEmpty();
        properties.Select(p => p.Property.Name)
            .Where(name => Verdict().IsMatch(name) || StoredResult().IsMatch(name) || CountNames.Contains(name, StringComparer.OrdinalIgnoreCase))
            .ShouldBeEmpty("Erfüllungsgrad is computed per request and never stored (SIG-05, ADR-003).");
        // The only whole number an entity keeps is the number of a version and the id of a criterion revision.
        properties.Where(p => Unwrapped(p.Property.PropertyType) == typeof(int))
            .Select(p => $"{p.Type.Name}.{p.Property.Name}")
            .ShouldBe(
                [$"{nameof(PublishedEntryVersion)}.{nameof(PublishedEntryVersion.VersionNumber)}",
                 $"{nameof(PublishedAssessment)}.{nameof(PublishedAssessment.CriterionRevisionId)}"],
                ignoreOrder: true);
    }

    [Fact(DisplayName = "INV:PUB-11 " + nameof(SoftwareProduct_Properties_CarryNoContext))]
    [Trait("Invariant", "PUB-11")]
    public void SoftwareProduct_Properties_CarryNoContext() =>
        typeof(SoftwareProduct).GetProperties(AllInstance).Select(p => p.Name)
            .Where(name => name.Contains("AppType", StringComparison.OrdinalIgnoreCase)
                || name.Contains("UseCase", StringComparison.OrdinalIgnoreCase)
                || name.Contains("Context", StringComparison.OrdinalIgnoreCase))
            .ShouldBeEmpty("App types and use cases are the context of one statement, never of the product (C32, ADR-005).");

    [Fact(DisplayName = "INV:PRV-01 INV:PRV-03 INV:PRV-08 " + nameof(ReadTypes_Properties_NameNoPrivateFieldNoProvenanceAndNoConsent))]
    [Trait("Invariant", "PRV-01")]
    [Trait("Invariant", "PRV-03")]
    [Trait("Invariant", "PRV-08")]
    public void ReadTypes_Properties_NameNoPrivateFieldNoProvenanceAndNoConsent()
    {
        var names = PropertyNames(ReadTypes());

        names.Where(name => PrivateOrProvenance().IsMatch(name)).ShouldBeEmpty(
            "A directory answer names no private workspace field, no organisation, account, project or candidate and no consent.");
        foreach (var name in new[]
        {
            "InternalNotes", "ContactNotes", "TesterQualificationNote", "OrganizationId", "CreatedByUserId",
            "SourceCandidateProductId", "ConsentedAt", "ConsentTextVersion", "ConsentGivenBy", "ProcurementProjectId",
        })
        {
            PrivateOrProvenance().IsMatch(name).ShouldBeTrue(name);
        }
    }

    [Fact(DisplayName = "INV:PRV-04 " + nameof(ContributorOfAStatement_ReadTypesAndContract_NameAProfileAndNeverIdentifyItOrAUser))]
    [Trait("Invariant", "PRV-04")]
    public void ContributorOfAStatement_ReadTypesAndContract_NameAProfileAndNeverIdentifyItOrAUser()
    {
        // What an answer says about a contributor: the pseudonym and the kind — no id of the
        // profile, with which two statements could be joined beyond what the name shows.
        typeof(ContributorResponse).GetProperties(AllInstance).Where(p => p.Name != "EqualityContract")
            .Select(p => (p.Name, p.PropertyType))
            .ShouldBe([(nameof(ContributorResponse.DisplayName), typeof(string)), (nameof(ContributorResponse.Kind), typeof(string))]);
        PropertyNames(ReadTypes()).Where(name => UserOrProfileId().IsMatch(name)).ShouldBeEmpty();

        // The contract through which the Directory reads profiles knows no user: neither what it
        // takes nor what it returns names one.
        var contract = typeof(IContributorProfiles);
        var contractTypes = contract.Assembly.GetTypes().Where(t => t.Namespace == contract.Namespace).ToList();
        contractTypes.ShouldContain(typeof(PublicContributor));
        contractTypes.SelectMany(t => t.GetProperties(AllInstance)).Select(p => p.Name)
            .Concat(contract.GetMethods().SelectMany(m => m.GetParameters().Select(p => p.Name!).Append(m.Name)))
            .Where(name => UserOrAccount().IsMatch(name))
            .ShouldBeEmpty();
        typeof(PublicContributor).GetProperties(AllInstance).Select(p => p.PropertyType).ShouldNotContain(typeof(Guid));
    }

    [Fact(DisplayName = "INV:PRV-04 " + nameof(UserContributorLink_Sources_IsNamedOnlyInsideIdentityAccess))]
    [Trait("Invariant", "PRV-04")]
    public void UserContributorLink_Sources_IsNamedOnlyInsideIdentityAccess()
    {
        var root = ProjectGraph.FindRepositoryRoot();
        var home = Path.Combine(root, "src", "ProcureAccess.Modules.IdentityAccess") + Path.DirectorySeparatorChar;
        var naming = new[] { "src", "API", "DAL", "SERVICES" }
            .Select(folder => Path.Combine(root, folder))
            .Where(Directory.Exists)
            .SelectMany(folder => Directory.EnumerateFiles(folder, "*.cs", SearchOption.AllDirectories))
            .Where(file => !file.Contains($"{Path.DirectorySeparatorChar}obj{Path.DirectorySeparatorChar}", StringComparison.Ordinal)
                && !file.Contains($"{Path.DirectorySeparatorChar}bin{Path.DirectorySeparatorChar}", StringComparison.Ordinal))
            // Code only: a comment may say that the link is not returned (the personal data export does).
            .Where(file => File.ReadLines(file)
                .Where(line => !line.TrimStart().StartsWith("//", StringComparison.Ordinal))
                .Any(line => line.Contains("UserContributorLink", StringComparison.Ordinal)))
            .ToList();

        naming.ShouldNotBeEmpty("the scan must find the link where it lives");
        naming.Where(file => !file.StartsWith(home, StringComparison.Ordinal)).ShouldBeEmpty(
            "Which account owns a contributor profile never leaves IdentityAccess — not even its contracts (PRV-04).");
    }

    /// <summary>Every type a directory answer is made of.</summary>
    private static List<Type> ReadTypes() => [.. Answers.SelectMany(Reachable).Distinct()];

    private static HashSet<Type> Reachable(Type root)
    {
        HashSet<Type> seen = [];
        Stack<Type> open = new([root]);
        while (open.TryPop(out var type))
        {
            if (type.IsGenericType)
            {
                foreach (var argument in type.GetGenericArguments())
                {
                    open.Push(argument);
                }
            }

            if (type.Assembly != typeof(EntryResponse).Assembly || !seen.Add(type))
            {
                continue;
            }

            foreach (var property in type.GetProperties(AllInstance))
            {
                open.Push(property.PropertyType);
            }
        }

        return seen;
    }

    private static List<string> PropertyNames(IEnumerable<Type> types) =>
        [.. types.SelectMany(t => t.GetProperties(AllInstance)).Select(p => p.Name).Where(n => n != "EqualityContract").Distinct()];

    private static Type Unwrapped(Type type) => Nullable.GetUnderlyingType(type) ?? type;

    private static bool IsCompilerGenerated(Type type) =>
        type.Name.StartsWith('<') || type.GetCustomAttribute<System.Runtime.CompilerServices.CompilerGeneratedAttribute>() is not null;

    /// <summary>The pattern of SIG-01 and SIG-02 (TESTING §4.1).</summary>
    [GeneratedRegex("score|rating|percent|overall|average", RegexOptions.IgnoreCase)]
    private static partial Regex Verdict();

    [GeneratedRegex("total|sum|conformant|relevant|result|count|projected", RegexOptions.IgnoreCase)]
    private static partial Regex StoredResult();

    [GeneratedRegex(
        "internal|contact|qualification|price|cost|budget|offer|commercial|organi[sz]ation|tenant|member|user|account|email|project|candidate|consent",
        RegexOptions.IgnoreCase)]
    private static partial Regex PrivateOrProvenance();

    [GeneratedRegex("user|account|email|profileId|contributorId|contributorProfile", RegexOptions.IgnoreCase)]
    private static partial Regex UserOrProfileId();

    [GeneratedRegex("user|account|email|login|link", RegexOptions.IgnoreCase)]
    private static partial Regex UserOrAccount();
}
