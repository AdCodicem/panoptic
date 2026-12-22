using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.OpenApi;
using Panoptic.Organization;
using Panoptic.Server.Features.Version;
using Panoptic.Server.Hosting;
using Panoptic.ServiceDefaults;

if (HealthcheckCommand.IsRequested(args))
{
    return await HealthcheckCommand.RunAsync(CancellationToken.None).ConfigureAwait(false);
}

var builder = WebApplication.CreateBuilder(args);

// Telemetry, resilience and service discovery, from standard configuration.
builder.AddServiceDefaults();
builder.Configuration.AddDatabasePasswordFile();

builder.Services.AddProblemDetails();
builder.Services.AddOpenApi(options =>
{
    // 3.1: what the interface's client generator reads.
    options.OpenApiVersion = OpenApiSpecVersion.OpenApi3_1;
    options.AddDocumentTransformer(static (document, _, _) =>
    {
        // The same description whatever the host and the version, so that the
        // committed copy changes only when the API does.
        document.Info = new OpenApiInfo { Title = "Panoptic API", Version = "v1" };
        document.Servers = [];
        return Task.CompletedTask;
    });
});
builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddSingleton(ServerVersion.Current);
builder.Services.AddHealthChecks();

// The composition root: one Add<Module>Module call per module, nothing else
// reaches into a module (docs/adr/0011-solution-structure.md).
builder.Services.AddOrganizationModule(builder.Configuration);

var app = builder.Build();

if (MigrateCommand.IsRequested(args))
{
    await MigrateCommand.RunAsync(app, CancellationToken.None).ConfigureAwait(false);
    return 0;
}

app.UseExceptionHandler();
app.UseStatusCodePages();
if (!app.Environment.IsDevelopment())
{
    app.UseHsts();
}

app.UseSecurityHeaders();
app.UseWebInterfaceFiles();

// Liveness: the process answers. Readiness: its dependencies do too, and the
// database holds every migration of this version.
app.MapHealthChecks(ServiceDefaultsExtensions.LivenessPath, new HealthCheckOptions { Predicate = static _ => false });
app.MapHealthChecks("/health/ready", new HealthCheckOptions
{
    Predicate = static check => check.Tags.Contains(OrganizationModule.ReadyTag),
});

app.MapOpenApi();
app.MapGroup("/api/v1").MapGetVersion();
app.MapWebInterface();

await app.RunAsync().ConfigureAwait(false);
return 0;
