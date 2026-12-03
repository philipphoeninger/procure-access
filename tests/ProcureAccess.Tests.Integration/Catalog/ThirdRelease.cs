// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

using System.Text.Json.Nodes;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Time.Testing;
using ProcureAccess.Modules.Catalog;
using ProcureAccess.Modules.Catalog.Persistence;
using ProcureAccess.Modules.Catalog.Releases;
using ProcureAccess.Tests.Shared.Fixtures;
using Shouldly;

namespace ProcureAccess.Tests.Integration.Catalog;

/// <summary>
/// A third release <c>T.3</c> after the MiniCatalog's <c>T.1</c> and <c>T.2</c>, for chains of
/// successors (TESTING V442, V446): the files of <c>T.2</c> after a change of the test, imported
/// like any release folder.
/// </summary>
internal static class ThirdRelease
{
    public const string Version = "T.3";

    /// <summary>The criterion file <paramref name="json"/> as one that replaces <paramref name="oldKeys"/>.</summary>
    public static string Superseding(string json, params string[] oldKeys)
    {
        var criterion = JsonNode.Parse(json)!.AsObject();
        criterion.Remove("supersedes");
        if (oldKeys.Length > 0)
        {
            criterion["supersedes"] = new JsonArray([.. oldKeys.Select(k => JsonValue.Create(k))]);
        }

        return criterion.ToJsonString();
    }

    /// <summary>
    /// Stores <c>T.3</c> as the files of <c>T.2</c> after <paramref name="change"/>, written below
    /// <paramref name="releasesPath"/>, and activates it when <paramref name="activate"/> is set.
    /// The criteria of <c>T.2</c> no longer name what they replaced: those are criteria of
    /// <c>T.1</c>, and a release names only criteria of the release before it.
    /// </summary>
    public static async Task ImportAsync(
        IServiceProvider services,
        FakeTimeProvider clock,
        string releasesPath,
        Action<Dictionary<string, string>> change,
        bool activate,
        CancellationToken cancellationToken)
    {
        var files = TestReleaseFolders.FilesOf(MiniCatalog.T2Version);
        files["release.json"] = files["release.json"].Replace(
            $"\"version\": \"{MiniCatalog.T2Version}\"", $"\"version\": \"{Version}\"", StringComparison.Ordinal);
        foreach (var file in files.Keys.Where(f => f.StartsWith("criteria/", StringComparison.Ordinal)).ToList())
        {
            files[file] = Superseding(files[file]);
        }

        change(files);
        foreach (var (path, content) in files)
        {
            var target = Path.Combine(releasesPath, Version, path);
            Directory.CreateDirectory(Path.GetDirectoryName(target)!);
            await File.WriteAllTextAsync(target, content, cancellationToken);
        }

        await using (var scope = services.CreateAsyncScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<CatalogDbContext>();
            (await new CatalogReleaseImporter(db, clock).ImportAsync(releasesPath, Version, cancellationToken)).Errors.ShouldBeEmpty();
        }

        if (!activate)
        {
            return;
        }

        var error = new StringWriter();
        var exitCode = await CatalogModule.RunCommandAsync(
            services, ["catalog", "activate", Version], TextWriter.Null, error, cancellationToken);
        exitCode.ShouldBe(0, error.ToString());
    }
}
