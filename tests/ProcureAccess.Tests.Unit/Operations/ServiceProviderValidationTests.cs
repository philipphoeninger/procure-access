// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

using API.ProcureAccess.Extensions;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using ProcureAccess.Modules.IdentityAccess.DataProtection;
using ProcureAccess.Tests.Shared.DataProtection;
using Shouldly;
using Xunit;

namespace ProcureAccess.Tests.Unit.Operations;

/// <summary>
/// The API's service container, built as <c>Program.cs</c> builds it (<see cref="ApiServiceRegistration"/>)
/// but with <c>ValidateScopes</c> and <c>ValidateOnBuild</c> (#589, S9-02). The framework switches
/// both on only in the environment <c>Development</c>; the integration host (<c>Testing</c>) and the
/// E2E stack (<c>E2E</c>) run without, so a scoped service held by a singleton or a constructor
/// parameter nobody registered showed only when the first request reached it (S8-04 R6).
/// <para>
/// Building the container connects to nothing: no service is created, only its construction is
/// checked. Not covered: what an endpoint handler or a controller takes as a parameter, because the
/// container does not know them as services, and a service somebody resolves by hand from the root
/// provider at run time.
/// </para>
/// </summary>
public sealed class ServiceProviderValidationTests
{
    /// <summary>A throwaway certificate for the key ring: outside Development and E2E the API does not start without one (S4-26).</summary>
    private static readonly Lazy<string> Certificate = new(() => TestCertificates.NewRsaPfxBase64());

    private static readonly ServiceProviderOptions Validating = new() { ValidateScopes = true, ValidateOnBuild = true };

    /// <summary>
    /// The environments whose registrations differ: <c>Development</c> and <c>E2E</c> may add the test
    /// clock and take a key ring without certificate, <c>Production</c> stands for every deployment.
    /// </summary>
    [Theory]
    [InlineData("Development")]
    [InlineData("E2E")]
    [InlineData("Production")]
    public void ApiServices_BuiltWithScopeValidation_HaveNoCaptiveOrMissingDependency(string environment)
    {
        var builder = ApiBuilder(environment);

        Should.NotThrow(() => builder.Services.BuildServiceProvider(Validating).Dispose());
    }

    [Fact]
    public void ApiServices_WithAScopedServiceInASingleton_FailValidation()
    {
        var builder = ApiBuilder("Production");
        builder.Services.AddScoped<ScopedService>();
        builder.Services.AddSingleton<SingletonHoldingScoped>();

        var failure = Should.Throw<AggregateException>(() => builder.Services.BuildServiceProvider(Validating).Dispose());

        failure.Message.ShouldContain(nameof(SingletonHoldingScoped));
        failure.Message.ShouldContain(nameof(ScopedService));
    }

    [Fact]
    public void ApiServices_WithAnUnregisteredDependency_FailValidation()
    {
        var builder = ApiBuilder("Production");
        builder.Services.AddScoped<NeedsUnregistered>();

        var failure = Should.Throw<AggregateException>(() => builder.Services.BuildServiceProvider(Validating).Dispose());

        failure.Message.ShouldContain(nameof(IUnregistered));
    }

    /// <summary>
    /// The builder of <c>Program.cs</c> with the shipped <c>appsettings.json</c> and what a deployment
    /// must set (the settings the integration host passes too). None of it is used: nothing connects.
    /// </summary>
    private static WebApplicationBuilder ApiBuilder(string environment)
    {
        var builder = WebApplication.CreateBuilder(new WebApplicationOptions
        {
            EnvironmentName = environment,
            ContentRootPath = AppContext.BaseDirectory,
        });
        builder.Configuration.AddInMemoryCollection(new Dictionary<string, string?>
        {
            ["ConnectionStrings:ProcureAccess"] = "Host=localhost;Database=unit_test_never_connects",
            ["Email:Smtp:Username"] = "unit-test",
            ["Email:Smtp:Password"] = "unit-test",
            ["Email:From"] = "noreply@example.test",
            ["App:BaseUrl"] = "https://procureaccess.example.test",
            [TestClockExtensions.EnabledKey] = "true",
            [KeyRingCertificates.CertificateSettingName] = Certificate.Value,
        });
        builder.Services.AddProcureAccessApi(builder.Configuration, builder.Environment);
        return builder;
    }

    private sealed class ScopedService;

    private sealed class SingletonHoldingScoped(ScopedService scoped)
    {
        public ScopedService Scoped { get; } = scoped;
    }

    private interface IUnregistered;

    private sealed class NeedsUnregistered(IUnregistered missing)
    {
        public IUnregistered Missing { get; } = missing;
    }
}
