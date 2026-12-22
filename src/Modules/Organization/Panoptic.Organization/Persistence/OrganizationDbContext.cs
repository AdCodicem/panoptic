using AdCodicem.ValueObjects.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Panoptic.Organization.Tenants;
using Panoptic.SharedKernel;

namespace Panoptic.Organization.Persistence;

/// <summary>The Organization module's data: its own PostgreSQL schema, which no other module reads.</summary>
internal sealed class OrganizationDbContext(DbContextOptions<OrganizationDbContext> options) : DbContext(options)
{
    public const string Schema = "organization";

    public const string MigrationsHistoryTable = "__ef_migrations_history";

    public DbSet<Tenant> Tenants => Set<Tenant>();

    protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder) =>
        configurationBuilder.ConfigureValueObjects(typeof(TenantId).Assembly);

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema(Schema);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(OrganizationDbContext).Assembly);
    }
}
