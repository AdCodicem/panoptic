using System.Net;
using System.Net.Http.Json;
using System.Text.Json.Nodes;
using Aspire.Hosting;
using Aspire.Hosting.Testing;

namespace Panoptic.AppHost.IntegrationTests;

/// <summary>
/// Starts the application as the AppHost wires it: PostgreSQL in a container,
/// the migrations, then the server, each as its own process. On CI a missing
/// container runtime fails the test; elsewhere it is skipped, unless
/// <c>ConnectionStrings__panoptic</c> names a PostgreSQL that already runs.
/// </summary>
public sealed class AppHostTests
{
    // The first run pulls the PostgreSQL image.
    private static readonly TimeSpan StartTimeout = TimeSpan.FromMinutes(5);

    [Fact]
    public async Task AppHost_should_start_a_ready_server_on_a_migrated_database()
    {
        var cancellationToken = TestContext.Current.CancellationToken;
        Assert.SkipUnless(CanStart(), "No container runtime: start Docker or set ConnectionStrings__panoptic.");

        // Fresh data each run, and no development server: the test reads the server.
        var builder = await DistributedApplicationTestingBuilder.CreateAsync<Projects.Panoptic_AppHost>(
            ["UseVolumes=false", "UseInterface=false"],
            cancellationToken);
        var app = await builder.BuildAsync(cancellationToken).WaitAsync(StartTimeout, cancellationToken);
        await using (app.ConfigureAwait(true))
        {
            await app.StartAsync(cancellationToken).WaitAsync(StartTimeout, cancellationToken);
            await app.ResourceNotifications
                .WaitForResourceHealthyAsync("server", cancellationToken)
                .WaitAsync(StartTimeout, cancellationToken);
            using var client = app.CreateHttpClient("server", "http");

            using var ready = await client.GetAsync(new Uri("/health/ready", UriKind.Relative), cancellationToken);
            var version = await client.GetFromJsonAsync<JsonObject>(
                new Uri("/api/v1/version", UriKind.Relative),
                cancellationToken);

            ready.StatusCode.Should().Be(HttpStatusCode.OK);
            (await ready.Content.ReadAsStringAsync(cancellationToken)).Should().Be("Healthy");
            version!["version"]!.GetValue<string>().Should().NotBeNullOrWhiteSpace();
        }
    }

    private static bool CanStart() =>
        IsSet("CI") || IsSet("ConnectionStrings__panoptic") || HasDocker();

    private static bool IsSet(string variable) =>
        !string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable(variable));

    private static bool HasDocker() =>
        File.Exists("/var/run/docker.sock")
        || IsSet("DOCKER_HOST")
        || OperatingSystem.IsWindows();
}
