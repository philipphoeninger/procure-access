// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

using ClosedXML.Excel;
using Microsoft.Extensions.Time.Testing;
using ProcureAccess.Modules.Export.Documents;
using ProcureAccess.Modules.Export.Formatting;
using ProcureAccess.Modules.Export.Texts;
using ProcureAccess.Tests.Shared.Time;
using Shouldly;
using Xunit;

namespace ProcureAccess.Tests.Unit.Export;

/// <summary>
/// The file name of an export (SPEC §8.3): the slug of a list name in the file name of a saved export
/// (rule confirmed by the owner in S5-21a), and the date, which is the German day of 🔧
/// <c>App:TimeZone</c> in the name and on the „Info“ sheet alike (S7-16, TD-47).
/// </summary>
public class ExportFileNameTests
{
    [Theory]
    [InlineData(2026, 12, 3, 23, 30, "2026-12-04")] // 0:30 CET on 4 December
    [InlineData(2026, 7, 3, 22, 30, "2026-07-04")] // 0:30 CEST on 4 July
    [InlineData(2026, 12, 3, 22, 30, "2026-12-03")] // 23:30 CET on 3 December
    public void Write_AroundGermanMidnight_NamesTheGermanDayInTheFileAndOnInfo(
        int year, int month, int day, int hour, int minute, string germanDay)
    {
        var clock = new FakeTimeProvider(new DateTimeOffset(year, month, day, hour, minute, 0, TimeSpan.Zero));
        var texts = ExportTexts.LoadGerman();
        var writer = new ExportFileWriter(
            [new CsvExportFormatter(texts), new XlsxExportFormatter(texts, new ExportToolUrl(new Uri("https://procureaccess.de")))],
            GermanTime.Zone,
            clock);
        var content = new ExportContent("2026.1", null, [], [], [], []);

        var xlsx = writer.Write(content, ExportFormat.Xlsx, "Liste");
        var csv = writer.Write(content, ExportFormat.Csv);

        xlsx.FileName.ShouldBe($"ProcureAccess_Kriterien_Liste_2026.1_{germanDay}.xlsx");
        csv.FileName.ShouldBe($"ProcureAccess_Kriterien_2026.1_{germanDay}.csv");
        using var workbook = new XLWorkbook(new MemoryStream(xlsx.Content));
        var generated = workbook.Worksheet("Info").RowsUsed().Single(row => row.Cell(1).GetString() == "Erstellt am").Cell(2);
        DateOnly.FromDateTime(generated.GetDateTime()).ShouldBe(DateOnly.Parse(germanDay, System.Globalization.CultureInfo.InvariantCulture));
    }

    [Theory]
    [InlineData("Vergabe Büro-Software 2027", "Vergabe-Buero-Software-2027")]
    [InlineData("Größe & Übersicht: Ärzte", "Groesse-Uebersicht-Aerzte")]
    [InlineData("Café / Señal", "Cafe-Senal")]
    [InlineData("  --Liste__1--  ", "Liste-1")]
    [InlineData("Straße", "Strasse")]
    [InlineData("„Fachverfahren“ (HR)", "Fachverfahren-HR")]
    public void SlugOf_Name_SpellsOutUmlautsDropsAccentsAndJoinsWithHyphens(string name, string expected)
    {
        ExportFileWriter.SlugOf(name).ShouldBe(expected);
    }

    [Theory]
    [InlineData("")]
    [InlineData("???")]
    [InlineData("名前")]
    public void SlugOf_NameWithoutLettersOrDigits_IsEmpty(string name)
    {
        ExportFileWriter.SlugOf(name).ShouldBeEmpty();
    }

    [Fact]
    public void SlugOf_LongName_IsCutWithoutATrailingHyphen()
    {
        var name = new string('a', 49) + " bcdef";

        var slug = ExportFileWriter.SlugOf(name);

        slug.ShouldBe(new string('a', 49));
        ExportFileWriter.SlugOf(new string('x', 120)).Length.ShouldBe(ExportFileWriter.SlugMaxLength);
    }
}
