// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

using ProcureAccess.Modules.Platform.Settings;
using Shouldly;
using Xunit;

namespace ProcureAccess.Tests.Unit.Configuration;

/// <summary>
/// The zone <c>GET /api/v1/settings</c> answers (S8-07) is an IANA name, the only kind the browser's
/// <c>Intl.DateTimeFormat</c> takes — also when a deployment names the zone by its Windows id.
/// </summary>
public sealed class AppSettingsEndpointTests
{
    [Theory]
    [InlineData("Europe/Berlin", "Europe/Berlin")]
    [InlineData("Europe/Vienna", "Europe/Vienna")]
    [InlineData("W. Europe Standard Time", "Europe/Berlin")]
    public void IanaNameOf_ConfiguredZoneId_IsTheIanaName(string configured, string expected)
    {
        var zone = TimeZoneInfo.FindSystemTimeZoneById(configured);

        AppSettingsEndpoint.IanaNameOf(zone).ShouldBe(expected);
    }
}
