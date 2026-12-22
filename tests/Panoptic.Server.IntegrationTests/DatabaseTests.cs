using System.Collections.Concurrent;
using System.Diagnostics;
using System.Net;
using System.Net.Http.Json;
using Microsoft.Extensions.DependencyInjection;
using Npgsql;
using Panoptic.Organization;

namespace Panoptic.Server.IntegrationTests;

public sealed class DatabaseTests(PostgresFixture postgres) : IAsyncLifetime
{
    private readonly PanopticServerFactory _factory = new();

    public async ValueTask InitializeAsync() =>
        _factory.ConnectionString = await postgres.CreateDatabaseAsync(TestContext.Current.CancellationToken);

    public ValueTask DisposeAsync() => _factory.DisposeAsync();

    [Fact]
    public async Task Ready_should_answer_unavailable_until_the_migrations_are_applied()
    {
        var cancellationToken = TestContext.Current.CancellationToken;
        using var client = _factory.CreateClient();

        using var before = await client.GetAsync(new Uri("/health/ready", UriKind.Relative), cancellationToken);
        var applied = await MigrateAsync(cancellationToken);
        using var after = await client.GetAsync(new Uri("/health/ready", UriKind.Relative), cancellationToken);

        before.StatusCode.Should().Be(HttpStatusCode.ServiceUnavailable);
        applied.Should().ContainSingle().Which.Should().EndWith("_Initial");
        after.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task Migrate_should_create_the_default_tenant_and_apply_nothing_twice()
    {
        var cancellationToken = TestContext.Current.CancellationToken;

        await MigrateAsync(cancellationToken);
        var second = await MigrateAsync(cancellationToken);

        second.Should().BeEmpty();
        (await ReadTenantsAsync(cancellationToken)).Should().Equal(
            (Guid.Parse("01940000-0000-7000-8000-000000000001"), "Default"));
    }

    [Fact]
    public async Task Server_should_answer_health_and_version_on_a_migrated_database()
    {
        var cancellationToken = TestContext.Current.CancellationToken;
        await MigrateAsync(cancellationToken);
        using var client = _factory.CreateClient();

        using var live = await client.GetAsync(new Uri("/health/live", UriKind.Relative), cancellationToken);
        using var ready = await client.GetAsync(new Uri("/health/ready", UriKind.Relative), cancellationToken);
        var version = await client.GetFromJsonAsync<VersionBody>(
            new Uri("/api/v1/version", UriKind.Relative),
            cancellationToken);

        live.StatusCode.Should().Be(HttpStatusCode.OK);
        ready.StatusCode.Should().Be(HttpStatusCode.OK);
        version!.Version.Should().MatchRegex(@"^\d+\.\d+\.\d+");
    }

    [Fact]
    public async Task Request_that_reaches_the_database_should_be_one_trace_with_the_database_span()
    {
        var cancellationToken = TestContext.Current.CancellationToken;
        await MigrateAsync(cancellationToken);
        // The caller's trace context, as a browser or a gateway would send it.
        var traceId = ActivityTraceId.CreateRandom();
        ConcurrentQueue<Activity> stopped = [];
        // The server ends the request's span after it has sent the response:
        // the test waits for that span instead of racing with it.
        TaskCompletionSource requestSpanStopped = new(TaskCreationOptions.RunContinuationsAsynchronously);
        using var listener = new ActivityListener
        {
            ShouldListenTo = static source => source.Name is "Npgsql" or "Microsoft.AspNetCore",
            Sample = static (ref ActivityCreationOptions<ActivityContext> _) => ActivitySamplingResult.AllDataAndRecorded,
            ActivityStopped = activity =>
            {
                stopped.Enqueue(activity);
                if (activity.TraceId == traceId && activity.Source.Name == "Microsoft.AspNetCore")
                {
                    requestSpanStopped.TrySetResult();
                }
            },
        };
        ActivitySource.AddActivityListener(listener);
        using var client = _factory.CreateClient();

        using var request = new HttpRequestMessage(HttpMethod.Get, new Uri("/health/ready", UriKind.Relative));
        request.Headers.Add("traceparent", $"00-{traceId}-{ActivitySpanId.CreateRandom()}-01");

        using var ready = await client.SendAsync(request, cancellationToken);

        ready.StatusCode.Should().Be(HttpStatusCode.OK);
        await requestSpanStopped.Task.WaitAsync(TimeSpan.FromSeconds(30), cancellationToken);
        var trace = stopped.Where(activity => activity.TraceId == traceId).ToList();
        trace.Should().ContainSingle(activity => activity.Source.Name == "Microsoft.AspNetCore")
            .Which.GetTagItem("url.path").Should().Be("/health/ready");
        trace.Should().Contain(
            activity => activity.Source.Name == "Npgsql",
            "the driver's spans belong to the trace of the request that caused them");
    }

    private async Task<IReadOnlyList<string>> MigrateAsync(CancellationToken cancellationToken)
    {
        var scope = _factory.Services.CreateAsyncScope();
        await using (scope.ConfigureAwait(false))
        {
            return await scope.ServiceProvider.MigrateOrganizationModuleAsync(cancellationToken);
        }
    }

    private async Task<List<(Guid Id, string Name)>> ReadTenantsAsync(CancellationToken cancellationToken)
    {
        List<(Guid, string)> tenants = [];
        var connection = new NpgsqlConnection(_factory.ConnectionString);
        await using (connection.ConfigureAwait(false))
        {
            await connection.OpenAsync(cancellationToken);
            var command = new NpgsqlCommand("SELECT id, name FROM organization.tenants ORDER BY id", connection);
            await using (command.ConfigureAwait(false))
            {
                var reader = await command.ExecuteReaderAsync(cancellationToken);
                await using (reader.ConfigureAwait(false))
                {
                    while (await reader.ReadAsync(cancellationToken))
                    {
                        tenants.Add((reader.GetGuid(0), reader.GetString(1)));
                    }
                }
            }
        }

        return tenants;
    }

    private sealed record VersionBody(string Version);
}
