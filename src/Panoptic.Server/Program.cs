using Panoptic.Organization;

var builder = WebApplication.CreateBuilder(args);

// The composition root: one Add<Module>Module call per module, nothing else
// reaches into a module (docs/adr/0011-solution-structure.md).
builder.Services.AddOrganizationModule();

var app = builder.Build();

await app.RunAsync().ConfigureAwait(false);
