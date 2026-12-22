// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

using System.Globalization;
using ProcureAccess.Modules.Directory.Domain;
using ProcureAccess.Modules.Platform.Contracts.Errors;

namespace ProcureAccess.Modules.Directory.Search;

/// <summary>The three orders of the directory — never one by fulfilment or by matching (D3, DIR-02).</summary>
internal enum DirectorySort
{
    /// <summary><c>name</c>, the default: name, then vendor.</summary>
    Name,

    /// <summary><c>recent</c>: the latest publication of a visible entry first.</summary>
    Recent,

    /// <summary><c>entries</c>: the most visible entries first, experience reports included.</summary>
    Entries,
}

/// <summary>
/// The parameters of <c>GET /api/v1/directory/products</c> that the Directory checks itself; the
/// catalog keys (<c>useCase</c>, <c>appTypeIds[]</c>, <c>testTypeIds[]</c>) are checked by the
/// catalog (<c>ICatalogFilterCheck</c>).
/// </summary>
/// <param name="KeyPattern">The <c>LIKE</c> pattern for <see cref="SoftwareProduct.NormalizedKey"/>, or <c>null</c> without search text.</param>
/// <param name="OtherTests">„Andere Prüfung“ (<c>testKinds[]=other</c>).</param>
/// <param name="OwnTests">„Eigene Prüfung ohne festes Verfahren“ (<c>testKinds[]=own</c>).</param>
/// <param name="Channel">One channel, or <c>null</c> for both („Herkunft der Angaben“ with both or no box checked).</param>
internal sealed record DirectorySearchRequest(
    string? KeyPattern,
    bool OtherTests,
    bool OwnTests,
    Channel? Channel,
    DirectorySort Sort,
    int Page,
    int PageSize)
{
    public const string SearchParameter = "q";
    public const string UseCaseParameter = "useCase";
    public const string AppTypesParameter = "appTypeIds[]";
    public const string TestTypesParameter = "testTypeIds[]";
    public const string TestKindsParameter = "testKinds[]";
    public const string ChannelParameter = "channel";
    public const string SortParameter = "sort";
    public const string PageParameter = "page";
    public const string PageSizeParameter = "pageSize";

    /// <summary>Results per page (SPEC R-DIR-06), also the largest page a client may ask for.</summary>
    public const int DefaultPageSize = 20;

    /// <summary>The longest search text: a product or vendor name (SPEC §7.2).</summary>
    public const int SearchMaxLength = SoftwareProduct.NameMaxLength;

    /// <summary>The escape character of <see cref="KeyPattern"/>.</summary>
    public const string LikeEscape = "\\";

    private const string TestKindsField = "testKinds";

    /// <summary>
    /// Reads the parameters as sent. Returns the request, or the field errors keyed as the client
    /// sends them (<c>sort</c>, <c>testKinds[1]</c>). Empty values count as not given.
    /// </summary>
    public static (DirectorySearchRequest? Request, Dictionary<string, string[]> Errors) Read(
        string? search,
        IReadOnlyList<string?>? testKinds,
        string? channel,
        string? sort,
        string? page,
        string? pageSize)
    {
        var errors = new Dictionary<string, string[]>(StringComparer.Ordinal);

        string? pattern = null;
        var text = search?.Trim();
        if (text is { Length: > SearchMaxLength })
        {
            errors[SearchParameter] = [$"The search text may have at most {SearchMaxLength} characters."];
        }
        else if (RequestText.HasNul(text))
        {
            // The query string passes no JSON reader: Platform's one rule, asked here (#528).
            errors[SearchParameter] = [RequestText.NulMessage];
        }
        else if (!string.IsNullOrEmpty(text))
        {
            pattern = $"%{EscapeLike(SoftwareProduct.NormalizeKey(text, null))}%";
        }

        var (other, own) = (false, false);
        for (var i = 0; i < (testKinds?.Count ?? 0); i++)
        {
            switch (testKinds![i])
            {
                case null or "":
                    break;
                case "other":
                    other = true;
                    break;
                case "own":
                    own = true;
                    break;
                default:
                    errors[$"{TestKindsField}[{i}]"] = [$"Unknown test kind '{testKinds[i]}'; use 'other' or 'own'."];
                    break;
            }
        }

        Channel? selectedChannel = channel switch
        {
            null or "" => null,
            "vendorOrAuditor" => Domain.Channel.VendorOrAuditor,
            "independent" => Domain.Channel.Independent,
            _ => Unknown<Channel?>(errors, ChannelParameter, $"Unknown channel '{channel}'; use 'vendorOrAuditor' or 'independent'."),
        };

        // Only these three, compared exactly: never an order by fulfilment or matching (D3, DIR-02).
        var selectedSort = sort switch
        {
            null or "" or "name" => DirectorySort.Name,
            "recent" => DirectorySort.Recent,
            "entries" => DirectorySort.Entries,
            _ => Unknown<DirectorySort>(errors, SortParameter, $"Unknown sort '{sort}'; use 'name', 'recent' or 'entries'."),
        };

        var pageNumber = Number(page, 1, 1, int.MaxValue, PageParameter, errors);
        var size = Number(pageSize, DefaultPageSize, 1, DefaultPageSize, PageSizeParameter, errors);

        return errors.Count == 0
            ? (new DirectorySearchRequest(pattern, other, own, selectedChannel, selectedSort, pageNumber, size), errors)
            : (null, errors);
    }

    /// <summary>
    /// <paramref name="text"/> with the <c>LIKE</c> wildcards and the escape character taken
    /// literally: a search for <c>50%</c> finds „50%“, not every name that starts with 50.
    /// </summary>
    internal static string EscapeLike(string text) =>
        text.Replace(LikeEscape, LikeEscape + LikeEscape, StringComparison.Ordinal)
            .Replace("%", LikeEscape + "%", StringComparison.Ordinal)
            .Replace("_", LikeEscape + "_", StringComparison.Ordinal);

    private static int Number(string? value, int fallback, int min, int max, string parameter, Dictionary<string, string[]> errors)
    {
        if (string.IsNullOrEmpty(value))
        {
            return fallback;
        }

        if (int.TryParse(value, NumberStyles.None, CultureInfo.InvariantCulture, out var number) && number >= min && number <= max)
        {
            return number;
        }

        errors[parameter] = [max == int.MaxValue
            ? $"'{parameter}' must be a whole number from {min}."
            : $"'{parameter}' must be a whole number from {min} to {max}."];
        return fallback;
    }

    /// <summary>Records the error of a value that is not one of the allowed ones; the result is never used.</summary>
    private static T Unknown<T>(Dictionary<string, string[]> errors, string parameter, string message)
    {
        errors[parameter] = [message];
        return default!;
    }
}
