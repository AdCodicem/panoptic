using System.Net;
using System.Net.Http.Json;
using System.Text.Json.Nodes;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Npgsql;

namespace Panoptic.Server.IntegrationTests;

/// <summary>What the server answers without a database.</summary>
public sealed class ServerTests : IDisposable
{
    private readonly PanopticServerFactory _factory = new();
    private readonly DirectoryInfo _webRoot = Directory.CreateTempSubdirectory("panoptic-webroot-");

    public void Dispose()
    {
        _factory.Dispose();
        _webRoot.Delete(recursive: true);
    }

    [Fact]
    public async Task GetVersion_should_return_the_version_of_the_build()
    {
        using var client = _factory.CreateClient();

        var body = await client.GetFromJsonAsync<JsonObject>(
            new Uri("/api/v1/version", UriKind.Relative),
            TestContext.Current.CancellationToken);

        body!["version"]!.GetValue<string>().Should().MatchRegex(@"^\d+\.\d+\.\d+(-[0-9A-Za-z.-]+)?$");
    }

    [Fact]
    public async Task Live_should_answer_healthy_without_a_database_and_ready_should_not()
    {
        var cancellationToken = TestContext.Current.CancellationToken;
        using var client = _factory.CreateClient();

        using var live = await client.GetAsync(new Uri("/health/live", UriKind.Relative), cancellationToken);
        using var ready = await client.GetAsync(new Uri("/health/ready", UriKind.Relative), cancellationToken);

        live.StatusCode.Should().Be(HttpStatusCode.OK);
        ready.StatusCode.Should().Be(HttpStatusCode.ServiceUnavailable);
    }

    [Fact]
    public async Task OpenApi_should_match_the_description_committed_for_the_interface()
    {
        using var client = _factory.CreateClient();
        var committedPath = Path.Combine(FindRepositoryRoot(), "src", "web", "src", "api", "openapi.json");

        var served = await client.GetStringAsync(
            new Uri("/openapi/v1.json", UriKind.Relative),
            TestContext.Current.CancellationToken);
        var committed = await File.ReadAllTextAsync(committedPath, TestContext.Current.CancellationToken);

        JsonNode.DeepEquals(JsonNode.Parse(served), JsonNode.Parse(committed)).Should().BeTrue(
            "the interface's API client is generated from src/web/src/api/openapi.json: build the server, " +
            "run `pnpm run api:generate` in src/web, and commit both files");
    }

    [Fact]
    public async Task Responses_should_carry_the_security_headers()
    {
        using var client = _factory.CreateClient();

        using var response = await client.GetAsync(
            new Uri("/api/v1/version", UriKind.Relative),
            TestContext.Current.CancellationToken);

        var policy = response.Headers.GetValues("Content-Security-Policy").Should().ContainSingle().Subject;
        policy.Should().Contain("default-src 'self'").And.Contain("frame-ancestors 'none'").And.Contain("object-src 'none'");
        policy.Should().NotContain("unsafe-inline").And.NotContain("unsafe-eval");
        response.Headers.GetValues("X-Content-Type-Options").Should().Equal("nosniff");
        response.Headers.GetValues("X-Frame-Options").Should().Equal("DENY");
        response.Headers.GetValues("Referrer-Policy").Should().Equal("no-referrer");
        response.Headers.GetValues("Cross-Origin-Opener-Policy").Should().Equal("same-origin");
    }

    [Fact]
    public async Task Interface_routes_should_get_the_page_with_the_nonce_of_the_policy()
    {
        var cancellationToken = TestContext.Current.CancellationToken;
        await File.WriteAllTextAsync(
            Path.Combine(_webRoot.FullName, "index.html"),
            """<html><head><meta property="csp-nonce" nonce="__CSP_NONCE__"></head><body>Panoptic</body></html>""",
            cancellationToken);
        _factory.WebRoot = _webRoot.FullName;
        using var client = _factory.CreateClient();

        using var first = await client.GetAsync(new Uri("/projects/42", UriKind.Relative), cancellationToken);
        using var second = await client.GetAsync(new Uri("/", UriKind.Relative), cancellationToken);
        var page = await first.Content.ReadAsStringAsync(cancellationToken);

        first.StatusCode.Should().Be(HttpStatusCode.OK);
        first.Content.Headers.ContentType!.MediaType.Should().Be("text/html");
        var nonce = ReadNonce(first);
        page.Should().Contain($"nonce=\"{nonce}\"").And.NotContain("__CSP_NONCE__");
        ReadNonce(second).Should().NotBe(nonce, "a nonce is used once");
    }

    [Fact]
    public async Task Page_requested_by_its_file_name_should_carry_the_nonce_of_the_policy()
    {
        var cancellationToken = TestContext.Current.CancellationToken;
        await File.WriteAllTextAsync(
            Path.Combine(_webRoot.FullName, "index.html"),
            """<html><head><meta property="csp-nonce" nonce="__CSP_NONCE__"></head><body>Panoptic</body></html>""",
            cancellationToken);
        _factory.WebRoot = _webRoot.FullName;
        using var client = _factory.CreateClient();

        using var response = await client.GetAsync(new Uri("/index.html", UriKind.Relative), cancellationToken);
        var page = await response.Content.ReadAsStringAsync(cancellationToken);

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        page.Should().Contain($"nonce=\"{ReadNonce(response)}\"").And.NotContain("__CSP_NONCE__");
    }

    [Theory]
    [InlineData("/api/v1/nothing")]
    [InlineData("/api")]
    [InlineData("/health/nothing")]
    [InlineData("/openapi/nothing")]
    public async Task Unknown_server_routes_should_answer_not_found_as_problem_details(string path)
    {
        using var client = _factory.CreateClient();

        using var response = await client.GetAsync(
            new Uri(path, UriKind.Relative),
            TestContext.Current.CancellationToken);

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        response.Content.Headers.ContentType!.MediaType.Should().Be("application/problem+json");
    }

    [Fact]
    public async Task Interface_routes_should_answer_not_found_when_the_interface_is_not_built()
    {
        using var client = _factory.CreateClient();

        using var response = await client.GetAsync(
            new Uri("/", UriKind.Relative),
            TestContext.Current.CancellationToken);

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task Database_password_should_come_from_the_file_the_configuration_names()
    {
        var file = Path.Combine(_webRoot.FullName, "database-password");
        await File.WriteAllTextAsync(file, "from-a-file\n", TestContext.Current.CancellationToken);
        _factory.ConnectionString = "Host=database.invalid;Username=panoptic";
        _factory.DatabasePasswordFile = file;

        var connectionString = _factory.Services.GetRequiredService<IConfiguration>().GetConnectionString("panoptic");

        new NpgsqlConnectionStringBuilder(connectionString).Should().BeEquivalentTo(
            new { Host = "database.invalid", Username = "panoptic", Password = "from-a-file" },
            options => options.ExcludingMissingMembers());
    }

    [Fact]
    public void Server_should_refuse_to_start_when_the_password_file_is_missing()
    {
        _factory.DatabasePasswordFile = Path.Combine(_webRoot.FullName, "absent");

        var start = () => _factory.Services;

        start.Should().Throw<InvalidOperationException>().WithMessage("*Database:PasswordFile*does not exist*");
    }

    private static string ReadNonce(HttpResponseMessage response)
    {
        var policy = response.Headers.GetValues("Content-Security-Policy").Single();
        const string marker = "script-src 'self' 'nonce-";
        var start = policy.IndexOf(marker, StringComparison.Ordinal) + marker.Length;
        return policy[start..policy.IndexOf('\'', start)];
    }

    private static string FindRepositoryRoot()
    {
        for (var directory = new DirectoryInfo(AppContext.BaseDirectory); directory is not null; directory = directory.Parent)
        {
            if (File.Exists(Path.Combine(directory.FullName, "Panoptic.slnx")))
            {
                return directory.FullName;
            }
        }

        throw new InvalidOperationException($"Panoptic.slnx was not found above {AppContext.BaseDirectory}.");
    }
}
