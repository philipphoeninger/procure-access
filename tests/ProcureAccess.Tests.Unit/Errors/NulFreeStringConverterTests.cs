// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

using System.Text.Json;
using ProcureAccess.Modules.Platform.Errors;
using Shouldly;
using Xunit;

namespace ProcureAccess.Tests.Unit.Errors;

/// <summary>
/// Platform's one rule for U+0000 in a request body (#528, S9-05): the reader refuses the
/// character at the path of its field, wherever the string is; everything else reads as before.
/// </summary>
public sealed class NulFreeStringConverterTests
{
    private static readonly JsonSerializerOptions Options = new(JsonSerializerDefaults.Web) { Converters = { new NulFreeStringConverter() } };

    private sealed record Item(string? Note);

    private sealed record Body(string Name, IReadOnlyList<Item> Items, Dictionary<string, string>? Labels);

    [Theory]
    [InlineData("""{"name":"Na\u0000me","items":[]}""", "$.name")]
    [InlineData("""{"name":"Name","items":[{"note":"ok"},{"note":"Zeile\u0000"}]}""", "$.items[1].note")]
    [InlineData("""{"name":"Name","items":[],"labels":{"a":"b\u0000"}}""", "$.labels.a")]
    public void Read_NulCharacter_ThrowsAtItsPath(string json, string path)
    {
        var error = Should.Throw<JsonException>(() => JsonSerializer.Deserialize<Body>(json, Options));

        error.Path.ShouldBe(path);
    }

    [Fact]
    public void Read_NulCharacterInADictionaryKey_Throws()
    {
        Should.Throw<JsonException>(() => JsonSerializer.Deserialize<Body>("""{"name":"N","items":[],"labels":{"a\u0000":"b"}}""", Options));
    }

    [Fact]
    public void Read_OtherTextNullAndAnUnknownProperty_ReadAsWithoutTheRule()
    {
        // Line breaks and other control characters are the field's own rule; an unknown property is skipped unread.
        var body = JsonSerializer.Deserialize<Body>(
            """{"name":"Zeile 1\nZeile 2\t","items":[{"note":null}],"labels":{"a":"b"},"unknown":"x\u0000"}""", Options);

        body.ShouldNotBeNull().ShouldSatisfyAllConditions(
            b => b.Name.ShouldBe("Zeile 1\nZeile 2\t"),
            b => b.Items.Single().Note.ShouldBeNull(),
            b => b.Labels.ShouldNotBeNull()["a"].ShouldBe("b"));
    }

    [Fact]
    public void Read_ANumberForAString_StaysAReaderErrorAtItsPath()
    {
        var error = Should.Throw<JsonException>(() => JsonSerializer.Deserialize<Body>("""{"name":5,"items":[]}""", Options));

        error.Path.ShouldBe("$.name");
    }

    [Fact]
    public void Write_AString_IsWrittenAsBefore()
    {
        JsonSerializer.Serialize(new Body("A\"b", [new Item("ä")], new() { ["k"] = "v" }), Options)
            .ShouldBe(JsonSerializer.Serialize(new Body("A\"b", [new Item("ä")], new() { ["k"] = "v" }), new JsonSerializerOptions(JsonSerializerDefaults.Web)));
    }
}
