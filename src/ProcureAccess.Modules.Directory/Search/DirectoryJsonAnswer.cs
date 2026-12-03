// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Microsoft.AspNetCore.Http;
using Microsoft.Net.Http.Headers;

namespace ProcureAccess.Modules.Directory.Search;

/// <summary>
/// The 200 answer of a public directory endpoint with the HTTP caching of ARCHITECTURE §9.6
/// (TEN-04, directory part): an <c>ETag</c> over language and body, 304 for a matching
/// <c>If-None-Match</c>, and <c>public, max-age=3600, must-revalidate</c>. The answer names its
/// language and varies by <c>Accept-Language</c> (API-06). The same shape as the catalog's
/// <c>CatalogJsonAnswer</c>, which is internal to the Catalog module.
/// </summary>
/// <remarks>
/// A signed-in request still leaves with <c>no-cache,no-store</c>: the cookie handler sets it when
/// it renews the session (ARCHITECTURE §9.6, C165). An anonymous reader may see a new publication
/// or a withdrawal up to an hour late (S7-25 protocol, open points).
/// </remarks>
internal static class DirectoryJsonAnswer
{
    /// <summary><c>Cache-Control</c> of a public directory answer (ARCHITECTURE §9.6).</summary>
    public const string PublicCacheControl = "public, max-age=3600, must-revalidate";

    /// <summary>
    /// The language of every directory answer: its catalog names come from releases with German
    /// texts only, and the statements are in the language they were written in. When a release
    /// gains English texts, this becomes a negotiation like the catalog's (API-06).
    /// </summary>
    public const string Language = "de";

    private const string JsonContentType = "application/json; charset=utf-8";

    public static IResult Create<T>(T response, JsonSerializerOptions options, HttpContext context)
    {
        ArgumentNullException.ThrowIfNull(options);
        ArgumentNullException.ThrowIfNull(context);
        var body = JsonSerializer.SerializeToUtf8Bytes(response, options);
        var etag = new EntityTagHeaderValue($"\"{Convert.ToHexStringLower(Hash(body))}\"");

        context.Response.GetTypedHeaders().ETag = etag;
        context.Response.Headers.CacheControl = PublicCacheControl;
        context.Response.Headers.ContentLanguage = Language;
        context.Response.Headers.Append(HeaderNames.Vary, HeaderNames.AcceptLanguage);

        var ifNoneMatch = context.Request.GetTypedHeaders().IfNoneMatch;
        if (ifNoneMatch.Any(tag => tag.Equals(EntityTagHeaderValue.Any) || tag.Compare(etag, useStrongComparison: false)))
        {
            return TypedResults.StatusCode(StatusCodes.Status304NotModified);
        }

        return TypedResults.Bytes(body, JsonContentType);
    }

    /// <summary>The first 16 bytes of the SHA-256 of the language and the body.</summary>
    private static byte[] Hash(byte[] body)
    {
        using var hash = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
        hash.AppendData(Encoding.UTF8.GetBytes(Language + "\n"));
        hash.AppendData(body);
        return hash.GetHashAndReset()[..16];
    }
}
