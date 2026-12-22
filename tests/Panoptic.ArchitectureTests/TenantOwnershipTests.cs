using AdCodicem.ValueObjects.EntityFrameworkCore;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Panoptic.SharedKernel;

namespace Panoptic.ArchitectureTests;

public sealed class TenantOwnershipTests
{
    [Fact]
    public async Task FindViolations_should_find_none_in_any_database_context_of_the_server()
    {
        IServiceCollection? registered = null;
        var factory = new WebApplicationFactory<Program>().WithWebHostBuilder(builder =>
        {
            // The models are built, never connected.
            builder.UseSetting("ConnectionStrings:panoptic", "Host=database.invalid");
            builder.ConfigureServices(services => registered = services);
        });
        await using (factory.ConfigureAwait(true))
        {
            var scope = factory.Services.CreateAsyncScope();
            await using (scope.ConfigureAwait(true))
            {
                DbContext[] contexts =
                [
                    .. registered!
                        .Select(descriptor => descriptor.ServiceType)
                        .Where(type => type.IsAssignableTo(typeof(DbContext)))
                        .Distinct()
                        .Select(type => (DbContext)scope.ServiceProvider.GetRequiredService(type)),
                ];

                contexts.Should().NotBeEmpty("the server registers at least the Organization module's context");
                contexts.SelectMany(context => TenantOwnership.FindViolations(context.Model)).Should().BeEmpty();
            }
        }
    }

    [Fact]
    public void FindViolations_should_report_a_business_table_without_a_tenant_identifier()
    {
        using var context = new SampleContext();

        TenantOwnership.FindViolations(context.Model).Should().ContainSingle()
            .Which.Should().StartWith("Unowned (table samples.unowned) has no tenant identifier");
    }

    private sealed class Owned(TenantId tenantId, Guid id) : TenantOwned(tenantId)
    {
        public Guid Id { get; private init; } = id;
    }

    private sealed class Unowned
    {
        public Guid Id { get; init; }
    }

    private sealed class Tenant
    {
        public required TenantId Id { get; init; }
    }

    private sealed class SampleContext : DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder) =>
            optionsBuilder.UseNpgsql("Host=database.invalid");

        protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder) =>
            configurationBuilder.ConfigureValueObjects(typeof(TenantId).Assembly);

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.HasDefaultSchema("samples");
            modelBuilder.Entity<Owned>().ToTable("owned");
            modelBuilder.Entity<Unowned>().ToTable("unowned");
            modelBuilder.Entity<Tenant>().ToTable("tenants").Property(tenant => tenant.Id).ValueGeneratedNever();
        }
    }
}
