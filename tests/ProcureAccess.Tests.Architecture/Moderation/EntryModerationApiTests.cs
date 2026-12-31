// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

using System.Data.Common;
using System.Reflection;
using System.Text.RegularExpressions;
using Microsoft.EntityFrameworkCore;
using NetArchTest.Rules;
using ProcureAccess.Modules.Directory.Contracts;
using ProcureAccess.Modules.Directory.Domain;
using ProcureAccess.Modules.Moderation.Persistence;
using ProcureAccess.Tests.Architecture.Modules;
using Shouldly;
using Xunit;

namespace ProcureAccess.Tests.Architecture.Moderation;

/// <summary>
/// ARC-04 (ARCHITECTURE §4.3, §5.5; SPEC R-MOD-03; S9-12): the Moderation module reads and
/// state-transitions Directory entries only through the designated API — the one interface
/// <see cref="IEntryModeration"/> in <c>Directory.Contracts</c>, implemented by the Directory and
/// called by Moderation alone. The interface has no member that takes content and one that
/// returns it — the card of the moderator's case, opaque (S9-13a) —, the entry's state has no
/// setter anybody else could reach, and the Moderation context maps nothing of the directory's
/// schema.
/// </summary>
/// <remarks>
/// That the Moderation project references the Directory only through its contracts is the module
/// rule of <c>ModuleReferenceTests</c> (ARC-01); the tests here narrow the contracts down to the
/// one interface.
/// </remarks>
public sealed partial class EntryModerationApiTests
{
    private const string ModerationProject = ModuleMap.Prefix + "Moderation";
    private const string DirectoryProject = ModuleMap.Prefix + "Directory";
    private const string DirectoryModerationFile = "src/ProcureAccess.Modules.Directory/Moderation/EntryModeration.cs";
    private const string WithdrawalFile = "src/ProcureAccess.Modules.Directory/Withdrawal/EntryWithdrawal.cs";

    /// <summary>What Moderation may use of <c>Directory.Contracts</c>: the interface, the types of its members, and the origin kind they carry.</summary>
    private static readonly IReadOnlySet<Type> DesignatedApi = new HashSet<Type>
    {
        typeof(IEntryModeration),
        typeof(ModeratedEntry),
        typeof(ModeratedEntryCase),
        typeof(ModeratedVersion),
        typeof(ModeratedEntryState),
        typeof(EntryTransition),
        typeof(EntryTransitionOutcome),
        typeof(OriginKind),
    };

    [Fact(DisplayName = "INV:ARC-04 " + nameof(ModerationModule_UsesOfDirectoryContracts_AreTheDesignatedApiOnly))]
    [Trait("Invariant", "ARC-04")]
    public void ModerationModule_UsesOfDirectoryContracts_AreTheDesignatedApiOnly()
    {
        var contracts = typeof(IEntryModeration).Assembly;
        var others = ModuleRules.TopLevelTypeNames(contracts).Except(DesignatedApi.Select(t => t.FullName!)).ToList();
        others.ShouldContain(typeof(IPublicationGateway).FullName!);

        ModuleRules.TypesUsingAny(ModuleRules.Load(ModerationProject), ModerationProject, others).ShouldBeEmpty(
            "Moderation reaches the Directory only through IEntryModeration: no publication gateway, no product or candidate contract (ARC-04).");
        // The rule bites: the module does use the designated API.
        Types.InAssembly(ModuleRules.Load(ModerationProject))
            .That().HaveDependencyOn(typeof(IEntryModeration).FullName)
            .GetTypes().ShouldNotBeEmpty();
    }

    [Fact(DisplayName = "INV:ARC-04 " + nameof(EntryModeration_Members_AreReadsAndStateTransitionsThatTakeNoContent))]
    [Trait("Invariant", "ARC-04")]
    public void EntryModeration_Members_AreReadsAndStateTransitionsThatTakeNoContent()
    {
        var methods = typeof(IEntryModeration).GetMethods();
        typeof(IEntryModeration).GetProperties().ShouldBeEmpty();

        // A new member is a decision: it widens what Moderation can do to an entry.
        methods.Select(m => m.Name).ShouldBe(
            [
                "FindAsync", "GetAsync", "ListOpenCasesAsync", "FindVersionIdAsync", "ReadCaseAsync",
                "FlagAsync", "BeginReviewAsync", "RestoreAsync", "RestrictAsync", "WithdrawAsync",
            ],
            ignoreOrder: true);

        // No parameter carries content: an entry is named by its id, a version by its number.
        Type[] allowedParameters = [typeof(Guid), typeof(int), typeof(IReadOnlyCollection<Guid>), typeof(DbTransaction), typeof(CancellationToken)];
        methods.SelectMany(m => m.GetParameters()).ShouldAllBe(p => allowedParameters.Contains(p.ParameterType));

        // A transition answers whether the state allowed it, and takes the caller's transaction (ADR-014 rule 7).
        var transitions = methods.Where(m => m.ReturnType == typeof(Task<EntryTransition>)).ToList();
        transitions.Select(m => m.Name).ShouldBe(["FlagAsync", "BeginReviewAsync", "RestoreAsync", "RestrictAsync", "WithdrawAsync"], ignoreOrder: true);
        transitions.ShouldAllBe(m => m.GetParameters().Select(p => p.ParameterType)
            .SequenceEqual(new[] { typeof(Guid), typeof(DbTransaction), typeof(CancellationToken) }));

        // What Moderation learns of an entry: identity, state, product name, origin, profile, current version — no content.
        typeof(ModeratedEntry).GetProperties().Select(p => p.Name).ShouldBe(
            [
                "Id", "State", "SoftwareProductId", "ProductName", "OriginKind", "ContributorProfileId",
                "CurrentVersionId", "CurrentVersionNumber", "CurrentVersionPublishedAt", "IsVisible",
            ],
            ignoreOrder: true);

        // The one member that hands over content (S9-13a, owner decision D1 (a)): the card of the
        // case S83, as an opaque object — Moderation can put it into its answer and nothing else.
        // No type of the contracts describes what a card holds, so Moderation cannot read it.
        typeof(ModeratedEntryCase).GetProperties().ToDictionary(p => p.Name, p => p.PropertyType).ShouldBe(
            new Dictionary<string, Type>
            {
                ["Entry"] = typeof(ModeratedEntry),
                ["Card"] = typeof(object),
                ["Versions"] = typeof(IReadOnlyDictionary<Guid, ModeratedVersion>),
            },
            ignoreOrder: true);
        typeof(ModeratedVersion).GetProperties().ToDictionary(p => p.Name, p => p.PropertyType).ShouldBe(
            new Dictionary<string, Type> { ["Number"] = typeof(int), ["PublishedAt"] = typeof(DateTimeOffset) },
            ignoreOrder: true);
        methods.Where(m => m.ReturnType == typeof(Task<ModeratedEntryCase?>) || m.ReturnType == typeof(Task<ModeratedEntryCase>))
            .Select(m => m.Name).ShouldBe(["ReadCaseAsync"]);
    }

    [Fact(DisplayName = "INV:ARC-04 " + nameof(EntryModeration_AcrossTheModules_IsImplementedByTheDirectoryAndUsedByModerationOnly))]
    [Trait("Invariant", "ARC-04")]
    public void EntryModeration_AcrossTheModules_IsImplementedByTheDirectoryAndUsedByModerationOnly()
    {
        var assemblies = ModuleMap.AllModuleProjects.Append(ModuleMap.Host).Select(ModuleRules.Load).ToList();

        var users = assemblies
            .SelectMany(assembly => Types.InAssembly(assembly).That().HaveDependencyOn(typeof(IEntryModeration).FullName).GetTypes())
            .Where(type => type != typeof(IEntryModeration))
            .ToList();

        users.ShouldNotBeEmpty();
        users.Select(type => type.Assembly.GetName().Name).Distinct().ShouldBe([DirectoryProject, ModerationProject], ignoreOrder: true);
        assemblies.SelectMany(a => a.GetTypes())
            .Where(type => type.IsClass && typeof(IEntryModeration).IsAssignableFrom(type))
            .Select(type => type.FullName)
            .ShouldBe(["ProcureAccess.Modules.Directory.Moderation.EntryModeration"]);
    }

    /// <summary>
    /// No setter is reachable: the state changes only through the entity's transitions (MOD-01),
    /// and production code calls those only in the Directory's implementation of the designated
    /// API and — the withdrawal — in <c>EntryWithdrawal</c>.
    /// </summary>
    [Fact(DisplayName = "INV:ARC-04 INV:MOD-01 " + nameof(EntryState_ProductionSources_ChangesOnlyThroughTheTransitionsOfTheDesignatedApiAndTheWithdrawal))]
    [Trait("Invariant", "ARC-04")]
    [Trait("Invariant", "MOD-01")]
    public void EntryState_ProductionSources_ChangesOnlyThroughTheTransitionsOfTheDesignatedApiAndTheWithdrawal()
    {
        var state = typeof(PublishedEntry).GetProperty(nameof(PublishedEntry.State))!;
        state.SetMethod!.IsPrivate.ShouldBeTrue();
        typeof(PublishedEntry).GetMethods(BindingFlags.Instance | BindingFlags.Public | BindingFlags.DeclaredOnly)
            .Where(m => !m.IsSpecialName)
            .Select(m => m.Name)
            .ShouldBe(["ShowVersion", "Flag", "BeginReview", "Restore", "Restrict", "Withdraw", "ForgetSourceCandidate"], ignoreOrder: true);

        var root = ProjectGraph.FindRepositoryRoot();
        var callers = new[] { "src", "API", "DAL", "SERVICES" }
            .Select(folder => Path.Combine(root, folder))
            .Where(Directory.Exists)
            .SelectMany(folder => Directory.EnumerateFiles(folder, "*.cs", SearchOption.AllDirectories))
            .Select(file => (Path: Path.GetRelativePath(root, file).Replace('\\', '/'), FullPath: file))
            .Where(file => !file.Path.Contains("/bin/", StringComparison.Ordinal) && !file.Path.Contains("/obj/", StringComparison.Ordinal))
            .Select(file => (file.Path, Calls: Transition().Count(Code(file.FullPath))))
            .Where(file => file.Calls > 0)
            .ToDictionary(file => file.Path, file => file.Calls, StringComparer.Ordinal);

        callers.ShouldBe(
            new Dictionary<string, int>(StringComparer.Ordinal) { [DirectoryModerationFile] = 5, [WithdrawalFile] = 1 },
            ignoreOrder: true,
            "A state transition of an entry is called only by the designated API of the moderation and by the withdrawal (ARC-04, MOD-01).");
        Transition().Count("entry.Flag(); e.BeginReview (); x.Restore(); y.Restrict(); z.Withdraw(now); list.Where(x); FlagAsync(id)").ShouldBe(5);
    }

    [Fact(DisplayName = "INV:ARC-04 " + nameof(ModerationContext_Model_MapsOnlyItsOwnSchema))]
    [Trait("Invariant", "ARC-04")]
    public void ModerationContext_Model_MapsOnlyItsOwnSchema()
    {
        using var db = new ModerationDbContext(
            new DbContextOptionsBuilder<ModerationDbContext>().UseNpgsql("Host=never-opened;Database=model-only;Username=model-only").Options);

        var entities = db.Model.GetEntityTypes().ToList();
        entities.ShouldNotBeEmpty();
        entities.ShouldAllBe(e => e.GetSchema() == ModerationDbContext.Schema && e.ClrType.Assembly == typeof(ModerationDbContext).Assembly);
        // No shared table and no key into another context (ADR-014).
        entities.SelectMany(e => e.GetForeignKeys()).ShouldAllBe(key => key.PrincipalEntityType.GetSchema() == ModerationDbContext.Schema);
    }

    /// <summary>The code of a file; comment lines name the methods without calling them.</summary>
    private static string Code(string file) =>
        string.Join('\n', File.ReadLines(file).Where(line => !line.TrimStart().StartsWith("//", StringComparison.Ordinal)));

    /// <summary>A call of one of the five transitions of <see cref="PublishedEntry"/> on something, also across white space.</summary>
    [GeneratedRegex(@"\.\s*(Flag|BeginReview|Restore|Restrict|Withdraw)\s*\(")]
    private static partial Regex Transition();
}
