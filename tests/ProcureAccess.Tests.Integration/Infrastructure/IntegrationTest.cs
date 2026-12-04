// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

using System.Net;
using Microsoft.AspNetCore.Mvc.Testing.Handlers;
using Microsoft.Extensions.Time.Testing;
using Npgsql;
using ProcureAccess.Tests.Shared.Auth;
using Shouldly;
using Xunit;

namespace ProcureAccess.Tests.Integration.Infrastructure;

/// <summary>
/// Base class of every integration test class. The database is emptied once before the class
/// runs (TESTING §5.2); each test stores the data it needs with <see cref="StoreAsync"/>.
/// </summary>
public abstract class IntegrationTest(ApiFixture api) : IClassFixture<DatabaseReset>
{
    /// <summary>Base address of the test client. HTTPS, so cookies marked <c>Secure</c> are kept.</summary>
    public static readonly Uri BaseAddress = new("https://localhost");

    protected ApiFixture Api { get; } = api;

    /// <summary>The clock the API reads; see <see cref="ApiFixture.Clock"/>.</summary>
    protected FakeTimeProvider Clock => Api.Clock;

    /// <summary>
    /// Creates a client with its own cookie jar and the antiforgery hook. Without a
    /// <paramref name="user"/> the client is anonymous.
    /// </summary>
    protected HttpClient CreateClient(TestUser? user = null)
    {
        var cookies = new CookieContainer();
        var client = Api.Factory.CreateDefaultClient(
            BaseAddress,
            new AntiforgeryHandler(cookies),
            new CookieContainerHandler(cookies));

        if (user is not null)
        {
            client.DefaultRequestHeaders.Add(TestAuthHandler.UserHeader, user.Name);
        }

        return client;
    }

    /// <inheritdoc cref="ApiFixture.StoreAsync"/>
    protected Task StoreAsync(params object[] entities) => Api.StoreAsync(entities);

    /// <summary>
    /// Waits until <paramref name="expected"/> sessions of the database wait for a lock — a row lock
    /// or an advisory lock the test holds —, at most 15 seconds, then fails with
    /// <paramref name="because"/>. On a connection of its own: inside a transaction PostgreSQL keeps
    /// its first view of <c>pg_stat_activity</c>, so the lock holder would never see the waiters
    /// arrive. PostgreSQL serves the waiters of a lock in the order they arrived, so a test decides
    /// the order by starting one request, waiting for it here and then starting the next (S7-08, S8-02).
    /// </summary>
    protected async Task WaitForLockWaitersAsync(int expected, string because)
    {
        var cancellationToken = TestContext.Current.CancellationToken;
        await using var connection = new NpgsqlConnection(Api.ConnectionString);
        await connection.OpenAsync(cancellationToken);
        await using var command = new NpgsqlCommand(
            "SELECT count(*) FROM pg_stat_activity WHERE datname = current_database() AND wait_event_type = 'Lock'", connection);
        var deadline = DateTime.UtcNow.AddSeconds(15);
        while ((long)(await command.ExecuteScalarAsync(cancellationToken))! < expected)
        {
            DateTime.UtcNow.ShouldBeLessThan(deadline, because);
            await Task.Delay(50, cancellationToken);
        }
    }
}

/// <summary>Class fixture that empties the database once per test class.</summary>
public sealed class DatabaseReset(ApiFixture api) : IAsyncLifetime
{
    public async ValueTask InitializeAsync() => await api.ResetDatabaseAsync();

    public ValueTask DisposeAsync() => ValueTask.CompletedTask;
}
