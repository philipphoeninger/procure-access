// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

using System.Text.RegularExpressions;
using Microsoft.Extensions.Configuration;

namespace ProcureAccess.Modules.Platform.Settings;

/// <summary>One external product directory of S84 (SPEC R-EXT-01), as <c>GET /api/v1/settings</c> answers it.</summary>
/// <param name="Name">The name of the directory, the text of its link.</param>
/// <param name="Url">Its <c>https://</c> address.</param>
/// <param name="Description">One line about it; null without one (owner decision S9-20 D2).</param>
internal sealed record ExternalDirectory(string Name, string Url, string? Description);

/// <summary>
/// The addresses outside ProcureAccess the client links to (SPEC R-ADV-01, R-EXT-01, §8.39; S9-20):
/// 🔧 <c>Contact:Advice</c>, the advice of the project WERTE.IT, and 🔧 <c>ExternalDirectories</c>.
/// Both may be empty — the client then shows neither the note nor the menu item. Read once at the
/// start, so a wrong value stops it with the setting's name. The API only hands the addresses on; it
/// never requests one.
/// </summary>
/// <param name="AdviceUrl">An <c>https://</c> address or <c>mailto:&lt;address&gt;</c>; null while empty.</param>
/// <param name="Directories">The directories in the order of the setting; empty while none is configured.</param>
internal sealed partial record ExternalLinkSettings(string? AdviceUrl, IReadOnlyList<ExternalDirectory> Directories)
{
    public const string AdviceSetting = "Contact:Advice";
    public const string DirectoriesSetting = "ExternalDirectories";

    // SPEC §7.2 „External directory in the configuration“
    internal const int MaxDirectories = 20;
    internal const int MaxNameLength = 120;
    internal const int MaxUrlLength = 2048;
    internal const int MaxDescriptionLength = 300;

    public static ExternalLinkSettings From(IConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(configuration);
        return new ExternalLinkSettings(AdviceFrom(configuration), DirectoriesFrom(configuration));
    }

    private static string? AdviceFrom(IConfiguration configuration)
    {
        var value = TextOf(configuration, AdviceSetting);
        if (value is null || IsHttps(value) || MailAddress().IsMatch(value))
        {
            return value;
        }

        throw new InvalidOperationException(
            $"{AdviceSetting} '{value}' is neither an https:// address nor mailto:<address>. Leave it empty to show no advice note.");
    }

    private static List<ExternalDirectory> DirectoriesFrom(IConfiguration configuration)
    {
        var section = configuration.GetSection(DirectoriesSetting);
        if (!string.IsNullOrWhiteSpace(section.Value))
        {
            throw new InvalidOperationException($"{DirectoriesSetting} is a list of entries with Name, Url and Description, not a single value.");
        }

        var directories = section.GetChildren().Select(DirectoryFrom).ToList();
        return directories.Count <= MaxDirectories
            ? directories
            : throw new InvalidOperationException(
                $"{DirectoriesSetting} has {directories.Count} entries; at most {MaxDirectories} are allowed.");
    }

    private static ExternalDirectory DirectoryFrom(IConfigurationSection entry)
    {
        var url = Required(entry, "Url", MaxUrlLength);
        if (!IsHttps(url))
        {
            throw new InvalidOperationException($"{entry.Path}:Url '{url}' is not an https:// address.");
        }

        return new ExternalDirectory(Required(entry, "Name", MaxNameLength), url, Limited(entry, "Description", MaxDescriptionLength));
    }

    private static string Required(IConfigurationSection entry, string key, int maxLength) =>
        Limited(entry, key, maxLength) ?? throw new InvalidOperationException($"{entry.Path}:{key} is required.");

    private static string? Limited(IConfigurationSection entry, string key, int maxLength)
    {
        var value = TextOf(entry, key);
        return value is null || value.Length <= maxLength
            ? value
            : throw new InvalidOperationException($"{entry.Path}:{key} has {value.Length} characters; at most {maxLength} are allowed.");
    }

    /// <summary>The trimmed value of <paramref name="key"/>; null when it is missing or blank.</summary>
    private static string? TextOf(IConfiguration configuration, string key) =>
        configuration[key]?.Trim() is { Length: > 0 } value ? value : null;

    private static bool IsHttps(string value) =>
        Uri.TryCreate(value, UriKind.Absolute, out var uri) && uri.Scheme == Uri.UriSchemeHttps;

    /// <summary>
    /// <c>mailto:</c> with one address and nothing else, the form the release check and the client's
    /// suggestion channel accept too (<c>check-release-config.mjs</c>).
    /// </summary>
    [GeneratedRegex(@"^mailto:[^\s?#@/]+@[^\s?#@/]+\z", RegexOptions.CultureInvariant)]
    private static partial Regex MailAddress();
}
