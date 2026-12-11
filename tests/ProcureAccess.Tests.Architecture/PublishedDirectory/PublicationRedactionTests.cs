// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

using System.Reflection;
using ProcureAccess.Modules.Directory.Contracts;
using ProcureAccess.Modules.Directory.Domain;
using Shouldly;
using Xunit;

namespace ProcureAccess.Tests.Architecture.PublishedDirectory;

/// <summary>
/// Structural redaction (ARCHITECTURE §4.4, §9.3; S7-22): what must not be published has no place
/// to be put. The checks read the properties of every directory entity and of every type of
/// <c>Directory.Contracts</c> — the input of the factory and whatever a later task adds there.
/// </summary>
/// <remarks>
/// The read DTOs of the directory endpoints do not exist yet (S7-25, S7-27); their part of PRV-01,
/// PRV-03 and PRV-08 comes with them. Until then nothing but these types can carry directory data
/// out of the module.
/// </remarks>
public class PublicationRedactionTests
{
    /// <summary>Private fields of the workspace by name, and name parts of commercial data (PRV-01).</summary>
    private static readonly string[] PrivateFragments =
    [
        "InternalNote", "ContactNote", "Contact", "QualificationNote", "Internal",
        "Price", "Cost", "Budget", "Offer", "Commercial",
    ];

    /// <summary>Name parts that would tie a statement to an organisation, an account or a procurement (PRV-03).</summary>
    private static readonly string[] ProvenanceFragments =
        ["Organization", "Organisation", "Tenant", "Membership", "User", "Account", "Email", "Project"];

    /// <summary>
    /// The properties of the Directory that name an account. The first (owner decision S8-13 2 (a),
    /// S8-13b): who proposed a product, on the request row that is never published and is tied to no
    /// contributor profile and no entry — so it says nothing about who wrote which statement.
    /// Another name here is a new decision.
    /// </summary>
    private static readonly string[] MayNameAnAccount =
    [
        "ProductIdentityRequest.RequestedByUserId",

        // The PlatformAdmin who decided a request or merged a duplicate (R-ADM-02 „logged with user and timestamp“;
        // owner decision O-S8-5 (a), S8-22a): the row names no requester, profile or entry and is read by no endpoint.
        "AdministrationLogEntry.PerformedByUserId",
    ];

    /// <summary>The types that may name the candidate product a workspace publication came from: the input and the entry.</summary>
    private static readonly Type[] MayNameTheSourceCandidate = [typeof(PublicationRequest), typeof(PublishedEntry)];

    [Fact(DisplayName = "INV:PRV-01 " + nameof(DirectoryEntitiesAndContracts_Properties_NameNoPrivateWorkspaceField))]
    [Trait("Invariant", "PRV-01")]
    public void DirectoryEntitiesAndContracts_Properties_NameNoPrivateWorkspaceField()
    {
        PropertiesNaming(PrivateFragments).ShouldBeEmpty(
            "Private candidate fields and commercial data are never published (PRV-01): the type must not have a place for them.");

        // The fragments find the fields as the workspace names them.
        foreach (var name in new[] { "InternalNotes", "ContactNotes", "TesterQualificationNote" })
        {
            PrivateFragments.Any(fragment => name.Contains(fragment, StringComparison.OrdinalIgnoreCase)).ShouldBeTrue(name);
        }
    }

    [Fact(DisplayName = "INV:PRV-03 " + nameof(DirectoryEntitiesAndContracts_Properties_NameNoOrganisationUserOrProject))]
    [Trait("Invariant", "PRV-03")]
    public void DirectoryEntitiesAndContracts_Properties_NameNoOrganisationUserOrProject()
    {
        PropertiesNaming(ProvenanceFragments).ShouldBe(
            MayNameAnAccount,
            ignoreOrder: true,
            "A published statement names its contributor profile and nothing that leads to an organisation, an account or a project (PRV-03).");
        typeof(PublishedEntry).GetProperty("OrganizationId").ShouldBeNull();

        // The row that names the account names no profile, no entry and no product: nothing joins it to a statement.
        typeof(ProductIdentityRequest).GetProperties(AllInstance).Select(p => p.Name).ShouldBe(
            ["Id", "ProposedName", "ProposedVendor", "ProposedWebsiteUrl", "RequestedByUserId", "State", "CreatedAt"], ignoreOrder: true);
        typeof(PublicationRequest).Assembly.GetTypes().SelectMany(type => type.GetProperties(AllInstance))
            .Where(p => p.Name.Contains("User", StringComparison.OrdinalIgnoreCase)).ShouldBeEmpty("No contract of the Directory names an account.");

        foreach (var name in new[] { "OrganizationId", "CreatedByUserId", "ProcurementProjectId" })
        {
            ProvenanceFragments.Any(fragment => name.Contains(fragment, StringComparison.OrdinalIgnoreCase)).ShouldBeTrue(name);
        }
    }

    [Fact(DisplayName = "INV:PRV-03 " + nameof(SourceCandidateProductId_Types_OnlyTheRequestAndTheEntry))]
    [Trait("Invariant", "PRV-03")]
    public void SourceCandidateProductId_Types_OnlyTheRequestAndTheEntry()
    {
        // It goes in with the request and stays on the entry. A result or a read type that names
        // it would hand a workspace id to the outside.
        Scanned()
            .Where(type => type.GetProperties(AllInstance).Any(p => p.Name.Contains("Candidate", StringComparison.OrdinalIgnoreCase)))
            .ShouldBe(MayNameTheSourceCandidate, ignoreOrder: true);
    }

    [Fact(DisplayName = "INV:PRV-08 " + nameof(ConsentRecords_ContractTypes_AreInputOnly))]
    [Trait("Invariant", "PRV-08")]
    public void ConsentRecords_ContractTypes_AreInputOnly()
    {
        // Everything a caller of the factory gets back, followed through its properties.
        var returned = ReachableFrom(typeof(PublicationResult));

        returned.ShouldContain(typeof(PublicationError));
        returned.ShouldNotContain(typeof(PublicationConsentRecord));
        returned.ShouldNotContain(typeof(PublicationExperienceReport));
        returned.ShouldNotContain(typeof(PublicationRequest));
        returned.SelectMany(type => type.GetProperties(AllInstance))
            .Where(p => p.Name.Contains("Consent", StringComparison.OrdinalIgnoreCase))
            .ShouldBeEmpty("A consent record is stored with its version and never handed out (PRV-08).");

        // The consent goes in through the request, and only there.
        typeof(PublicationRequest).Assembly.GetTypes()
            .Where(type => type.GetProperties(AllInstance).Any(p => p.PropertyType == typeof(PublicationConsentRecord)))
            .ShouldBe([typeof(PublicationRequest)]);
    }

    private const BindingFlags AllInstance = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance;

    /// <summary>The directory entities and every class and record of the module's contracts.</summary>
    private static List<Type> Scanned()
    {
        var entities = typeof(PublishedEntry).Assembly.GetTypes()
            .Where(type => type.Namespace == typeof(PublishedEntry).Namespace);
        var contracts = typeof(PublicationRequest).Assembly.GetTypes();
        List<Type> scanned = [.. entities.Concat(contracts).Where(type => type is { IsClass: true } && !IsCompilerGenerated(type))];

        scanned.ShouldContain(typeof(PublishedEntryVersion));
        scanned.ShouldContain(typeof(PublishedTestEvidence));
        scanned.ShouldContain(typeof(PublicationTestEvidence));
        return scanned;
    }

    private static List<string> PropertiesNaming(string[] fragments) =>
    [
        .. Scanned()
            .SelectMany(type => type.GetProperties(AllInstance | BindingFlags.DeclaredOnly).Select(p => $"{type.Name}.{p.Name}"))
            .Where(name => fragments.Any(fragment => name[(name.IndexOf('.', StringComparison.Ordinal) + 1)..]
                .Contains(fragment, StringComparison.OrdinalIgnoreCase))),
    ];

    private static HashSet<Type> ReachableFrom(Type root)
    {
        var contracts = root.Assembly;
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

            if (type.Assembly != contracts || !seen.Add(type))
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

    private static bool IsCompilerGenerated(Type type) =>
        type.Name.StartsWith('<') || type.GetCustomAttribute<System.Runtime.CompilerServices.CompilerGeneratedAttribute>() is not null;
}
