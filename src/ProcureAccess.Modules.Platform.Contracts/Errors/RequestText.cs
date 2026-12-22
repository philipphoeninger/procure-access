// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

namespace ProcureAccess.Modules.Platform.Contracts.Errors;

/// <summary>
/// The one rule for U+0000 in text of a request (#528, S9-05): PostgreSQL does not store it in a
/// <c>text</c> column, so a request that carries it would fail at the insert with a 500. Platform
/// refuses it in every JSON body of a minimal API with 400 <see cref="ProblemTypes.Validation"/> at
/// the field; an endpoint that reads free text from the query string, which no JSON reader sees,
/// asks <see cref="HasNul"/> itself and answers with <see cref="NulMessage"/>.
/// </summary>
/// <remarks>
/// Only U+0000. Whether a single-line field (a name) refuses the other control characters too is
/// the field's own rule (the display name, the identity matches, the product request do).
/// </remarks>
public static class RequestText
{
    /// <summary>The message of the field error; the client shows its own text by field code.</summary>
    public const string NulMessage = "The text may not contain the character U+0000.";

    /// <summary>Whether <paramref name="value"/> holds U+0000; null and empty do not.</summary>
    public static bool HasNul(string? value) => value is not null && value.Contains('\0', StringComparison.Ordinal);
}
