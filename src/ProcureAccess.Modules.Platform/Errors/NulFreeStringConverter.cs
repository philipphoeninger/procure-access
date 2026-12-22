// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

using System.Text.Json;
using System.Text.Json.Serialization;
using ProcureAccess.Modules.Platform.Contracts.Errors;

namespace ProcureAccess.Modules.Platform.Errors;

/// <summary>
/// Reads every string of a minimal-API request body and refuses one that holds U+0000
/// (<see cref="RequestText"/>, #528). The serializer adds the JSON path to the exception, and
/// <see cref="BadRequestExceptionHandler"/> answers 400 <c>validation</c> keyed by the field path
/// ("$.items[0].note" → "items[0].note"), so no endpoint has to remember the rule. Writing is
/// unchanged; a property the target type does not have is skipped without being read.
/// </summary>
internal sealed class NulFreeStringConverter : JsonConverter<string>
{
    public override string? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) =>
        Checked(reader.GetString());

    public override void Write(Utf8JsonWriter writer, string value, JsonSerializerOptions options) =>
        writer.WriteStringValue(value);

    // The key of a dictionary with string keys.
    public override string ReadAsPropertyName(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) =>
        Checked(reader.GetString())!;

    public override void WriteAsPropertyName(Utf8JsonWriter writer, string value, JsonSerializerOptions options) =>
        writer.WritePropertyName(value);

    private static string? Checked(string? value) =>
        RequestText.HasNul(value) ? throw new JsonException(RequestText.NulMessage) : value;
}
