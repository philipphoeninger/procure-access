// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

using ProcureAccess.Modules.Directory.Entries;
using Shouldly;
using Xunit;

namespace ProcureAccess.Tests.Unit.PublishedDirectory;

/// <summary>The age of a published version in calendar days (SPEC R-ENT-07, SD7; the data of DIR-03, S7-27a).</summary>
public class EntryAgeTests
{
    [Theory]
    [InlineData("2026-03-15", "2026-03-15", 0)]
    [InlineData("2026-03-15", "2026-04-14", 0)]
    [InlineData("2026-03-15", "2026-04-15", 1)]
    [InlineData("2025-06-03", "2026-12-02", 17)]
    [InlineData("2025-06-03", "2026-12-03", 18)]
    [InlineData("2024-01-31", "2024-02-28", 0)]
    [InlineData("2024-01-31", "2024-02-29", 1)] // no 31st in February: the month is full on its last day, as for IsStale
    [InlineData("2024-08-31", "2026-03-01", 18)] // stale since this day (below) and 18 months old, not 17
    [InlineData("2024-01-31", "2024-03-31", 2)]
    [InlineData("2026-12-03", "2026-11-01", 0)] // a clock behind the publication never shows a negative age
    public void Months_FromPublicationToToday_AreFullCalendarMonths(string published, string today, int expected) =>
        EntryAge.Months(DateOnly.Parse(published), DateOnly.Parse(today)).ShouldBe(expected);

    [Theory]
    [InlineData("2025-06-03", "2026-12-02", false)]
    [InlineData("2025-06-03", "2026-12-03", false)] // exactly 18 months: not older than the threshold
    [InlineData("2025-06-03", "2026-12-04", true)]
    [InlineData("2024-08-31", "2026-02-28", false)] // 18 months after 31 August is the last day of February
    [InlineData("2024-08-31", "2026-03-01", true)]
    public void IsStale_AtTheThreshold_TurnsTheDayAfter(string published, string today, bool expected) =>
        EntryAge.IsStale(DateOnly.Parse(published), DateOnly.Parse(today), staleAfterMonths: 18).ShouldBe(expected);

    [Fact]
    public void IsStale_AnotherThreshold_IsRead() =>
        EntryAge.IsStale(new DateOnly(2026, 1, 1), new DateOnly(2026, 2, 2), staleAfterMonths: 1).ShouldBeTrue();
}
