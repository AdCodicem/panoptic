using Npgsql;
using Testcontainers.PostgreSql;

[assembly: AssemblyFixture(typeof(Panoptic.Server.IntegrationTests.PostgresFixture))]

namespace Panoptic.Server.IntegrationTests;

/// <summary>
/// One real PostgreSQL for the test run, and a fresh database per test class.
/// It is a container, except when <c>PANOPTIC_TEST_POSTGRES</c> names a server
/// that already runs (a machine without Docker). On CI a missing database
/// fails the tests; elsewhere it skips them.
/// </summary>
public sealed class PostgresFixture : IAsyncLifetime
{
    // The PostgreSQL line the deployment files ship (deploy/, milestone M01).
    private const string Image = "postgres:19-alpine";

    private const string ExistingServerVariable = "PANOPTIC_TEST_POSTGRES";

    private PostgreSqlContainer? _container;
    private string? _serverConnectionString;
    private string? _unavailable;

    public async ValueTask InitializeAsync()
    {
        _serverConnectionString = Environment.GetEnvironmentVariable(ExistingServerVariable);
        if (!string.IsNullOrWhiteSpace(_serverConnectionString))
        {
            return;
        }

        try
        {
            _container = new PostgreSqlBuilder(Image).Build();
            await _container.StartAsync(TestContext.Current.CancellationToken);
            _serverConnectionString = _container.GetConnectionString();
        }
        catch (Exception exception) when (!IsContinuousIntegration())
        {
            _unavailable = $"No PostgreSQL: start Docker or set {ExistingServerVariable} ({exception.Message})";
        }
    }

    /// <summary>Creates an empty database and returns its connection string.</summary>
    public async Task<string> CreateDatabaseAsync(CancellationToken cancellationToken)
    {
        Assert.SkipWhen(_unavailable is not null, _unavailable ?? string.Empty);

        var name = $"panoptic_test_{Guid.CreateVersion7():N}";
        var connection = new NpgsqlConnection(_serverConnectionString);
        await using (connection.ConfigureAwait(false))
        {
            await connection.OpenAsync(cancellationToken);
            var command = new NpgsqlCommand($"CREATE DATABASE {name}", connection);
            await using (command.ConfigureAwait(false))
            {
                await command.ExecuteNonQueryAsync(cancellationToken);
            }
        }

        return new NpgsqlConnectionStringBuilder(_serverConnectionString) { Database = name }.ConnectionString;
    }

    public async ValueTask DisposeAsync()
    {
        if (_container is not null)
        {
            await _container.DisposeAsync();
        }
    }

    private static bool IsContinuousIntegration() =>
        string.Equals(Environment.GetEnvironmentVariable("CI"), "true", StringComparison.OrdinalIgnoreCase);
}
