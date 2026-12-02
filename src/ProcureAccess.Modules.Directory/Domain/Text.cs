// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

namespace ProcureAccess.Modules.Directory.Domain;

/// <summary>
/// The length rules the directory entities share (SPEC §7.2). The entities refuse what the
/// database would refuse; what a request may contain is checked by the write paths.
/// </summary>
internal static class Text
{
    /// <summary>Longest key of a catalog value (app type, use case, test type), as the Configurator stores it.</summary>
    public const int ValueKeyMaxLength = 64;

    /// <summary>Longest URL (SPEC §7.2).</summary>
    public const int UrlMaxLength = 2048;

    /// <summary>A text that must say something: not empty and at most <paramref name="maxLength"/> characters.</summary>
    public static string Required(string? value, int maxLength, string parameter)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(value, parameter);
        return value.Length <= maxLength
            ? value
            : throw new ArgumentException($"At most {maxLength} characters.", parameter);
    }

    /// <summary>A text that may be missing: <c>null</c>, or not empty and at most <paramref name="maxLength"/> characters.</summary>
    public static string? Optional(string? value, int maxLength, string parameter) =>
        value is null ? null : Required(value, maxLength, parameter);
}
