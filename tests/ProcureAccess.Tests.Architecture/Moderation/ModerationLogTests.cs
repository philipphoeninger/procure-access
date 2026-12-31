// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

using System.Text.RegularExpressions;
using Microsoft.EntityFrameworkCore;
using ProcureAccess.Modules.Moderation.Domain;
using ProcureAccess.Modules.Moderation.Persistence;
using ProcureAccess.Modules.Moderation.Persistence.Configurations;
using ProcureAccess.Tests.Architecture.Modules;
using Shouldly;
using Xunit;

namespace ProcureAccess.Tests.Architecture.Moderation;

/// <summary>
/// MOD-03 (ARCHITECTURE §5.6; SPEC R-MOD-14; S9-13a): <c>ModerationAction</c> is append-only — no
/// update or delete path exists. The type cannot be changed once built, the module's sources have
/// no statement that could change or remove a stored row past the change tracker, the only place
/// a row is built is the decisions service, and the model declares the database's trigger. The
/// integration attempt (<c>ModerationLogAppendOnlyTests</c>) shows the context and the database
/// refusing a change.
/// </summary>
public sealed partial class ModerationLogTests
{
    private const string ModerationSources = "src/ProcureAccess.Modules.Moderation";

    [Fact(DisplayName = "INV:MOD-03 " + nameof(ModerationAction_Type_CannotBeChangedOnceBuilt))]
    [Trait("Invariant", "MOD-03")]
    public void ModerationAction_Type_CannotBeChangedOnceBuilt()
    {
        var type = typeof(ModerationAction);

        type.IsSealed.ShouldBeTrue();
        type.GetProperties().ShouldNotBeEmpty();
        // Init-only and private: set once by the factory method, by nothing afterwards.
        type.GetProperties().ShouldAllBe(p => p.SetMethod != null
            && p.SetMethod.IsPrivate
            && p.SetMethod.ReturnParameter.GetRequiredCustomModifiers().Contains(typeof(System.Runtime.CompilerServices.IsExternalInit)));
        type.GetConstructors().ShouldBeEmpty("a row is built only by its factory method");
    }

    /// <summary>
    /// No bulk statement and no raw SQL in the module (they pass the context's refusal by), no
    /// removal of an entity at all — the module deletes nothing (MOD-04) —, and a row of the log
    /// is built in one place.
    /// </summary>
    [Fact(DisplayName = "INV:MOD-03 INV:MOD-04 " + nameof(ModerationModule_Sources_HaveNoUpdateOrDeletePath))]
    [Trait("Invariant", "MOD-03")]
    [Trait("Invariant", "MOD-04")]
    public void ModerationModule_Sources_HaveNoUpdateOrDeletePath()
    {
        var root = ProjectGraph.FindRepositoryRoot();
        var files = Directory.EnumerateFiles(Path.Combine(root, ModerationSources), "*.cs", SearchOption.AllDirectories)
            .Select(file => (Path: Path.GetRelativePath(root, file).Replace('\\', '/'), Code: Code(file)))
            .Where(file => !file.Path.Contains("/bin/", StringComparison.Ordinal) && !file.Path.Contains("/obj/", StringComparison.Ordinal))
            // A migration is the schema's own history: its SQL creates the trigger and never runs in a request.
            .Where(file => !file.Path.Contains("/Persistence/Migrations/", StringComparison.Ordinal))
            .ToList();
        files.Count.ShouldBeGreaterThan(10);

        files.Where(file => Forbidden().IsMatch(file.Code)).Select(file => file.Path).ShouldBeEmpty(
            "the Moderation module changes rows only through tracked entities and removes none (MOD-03, MOD-04)");
        files.Where(file => file.Code.Contains("ModerationAction.OfEntry(", StringComparison.Ordinal)).Select(file => file.Path)
            .ShouldBe([$"{ModerationSources}/Decisions/ModerationDecisions.cs"]);

        // The pattern bites.
        Forbidden().Matches(
            "db.ModerationActions.Remove(a); x.RemoveRange(y); q.ExecuteDeleteAsync(); q.ExecuteUpdate(s); db.Database.ExecuteSqlRawAsync(sql); " +
            "set.FromSqlRaw(sql); db.Database.ExecuteSql($\"\"); db.Entry(a).State = EntityState.Modified; db.Update(a); db.Attach(a);").Count.ShouldBe(10);
    }

    [Fact(DisplayName = "INV:MOD-03 " + nameof(ModerationModel_Log_DeclaresTheAppendOnlyTriggerAndNoKeyThatCouldCascade))]
    [Trait("Invariant", "MOD-03")]
    public void ModerationModel_Log_DeclaresTheAppendOnlyTriggerAndNoKeyThatCouldCascade()
    {
        using var db = new ModerationDbContext(
            new DbContextOptionsBuilder<ModerationDbContext>().UseNpgsql("Host=never-opened;Database=model-only;Username=model-only").Options);

        var log = db.Model.FindEntityType(typeof(ModerationAction)).ShouldNotBeNull();
        log.GetDeclaredTriggers().Select(t => t.ModelName).ShouldBe([ModerationActionConfiguration.AppendOnlyTrigger]);
        // Nothing can delete a row by deleting another: the log has no foreign key in either direction.
        log.GetForeignKeys().ShouldBeEmpty();
        log.GetReferencingForeignKeys().ShouldBeEmpty();
    }

    /// <summary>The code of a file; comment lines name the statements without using them.</summary>
    private static string Code(string file) =>
        string.Join('\n', File.ReadLines(file).Where(line => !line.TrimStart().StartsWith("//", StringComparison.Ordinal)));

    [GeneratedRegex(@"\.\s*(Remove|RemoveRange|ExecuteDelete(Async)?|ExecuteUpdate(Async)?|ExecuteSql\w*|FromSql\w*|SqlQuery\w*|Update|UpdateRange|Attach|AttachRange)\s*\(|EntityState\.(Modified|Deleted)\s*;")]
    private static partial Regex Forbidden();
}
