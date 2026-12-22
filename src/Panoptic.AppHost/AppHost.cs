using Microsoft.Extensions.Configuration;

// Local development only (docs/adr/0014-local-development-with-aspire.md):
// `dotnet run --project src/Panoptic.AppHost` starts PostgreSQL, applies the
// migrations, then starts the server and the interface's development server,
// with their telemetry in the dashboard. Nothing that ships depends on it.
var builder = DistributedApplication.CreateBuilder(args);

const string DatabaseName = "panoptic";
const string ServerProject = "../Panoptic.Server/Panoptic.Server.csproj";

// The PostgreSQL line the deployment files ship; Renovate updates it.
const string PostgresImageTag = "18-alpine";

// A PostgreSQL container, unless ConnectionStrings:panoptic names a server
// that already runs (a machine without a container runtime).
IResourceBuilder<IResourceWithConnectionString> database;
if (builder.Configuration.GetConnectionString(DatabaseName) is null)
{
    var postgres = builder.AddPostgres("postgres").WithImageTag(PostgresImageTag);
    if (builder.Configuration.GetValue("UseVolumes", defaultValue: true))
    {
        postgres.WithDataVolume();
    }

    database = postgres.AddDatabase(DatabaseName);
}
else
{
    database = builder.AddConnectionString(DatabaseName);
}

// The same command a deployment runs once before the server starts
// (docs/adr/0013-database-migrations.md).
var migrate = builder.AddDotnetProject("migrate", ServerProject, options => options.ExcludeLaunchProfile = true)
    .WithArgs("migrate")
    .WithReference(database)
    .WaitFor(database);

var server = builder.AddDotnetProject("server", ServerProject)
    .WithReference(database)
    .WaitForCompletion(migrate)
    .WithHttpHealthCheck("/health/ready");

// The interface's development server, with hot reload; it proxies /api to
// the server (src/web/vite.config.ts). Off in the tests, which read the server.
if (builder.Configuration.GetValue("UseInterface", defaultValue: true))
{
    builder.AddViteApp("web", "../web")
        .WithPnpm()
        .WithEnvironment("PANOPTIC_SERVER_URL", server.GetEndpoint("http"))
        .WaitFor(server);
}

await builder.Build().RunAsync().ConfigureAwait(false);
