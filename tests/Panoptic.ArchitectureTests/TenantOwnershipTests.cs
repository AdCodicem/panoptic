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

    [Fact]
    public void FindViolations_should_report_a_tenant_owned_entity_whose_tenant_identifier_is_not_mapped()
    {
        using var context = new UnmappedContext();

        TenantOwnership.FindViolations(context.Model).Should().ContainSingle()
            .Which.Should().StartWith("Unmapped (table samples.unmapped) has no tenant identifier");
    }

    [Fact]
    public void FindViolations_should_report_an_owned_collection_in_a_table_of_its_own()
    {
        using var context = new OwnedCollectionContext();

        TenantOwnership.FindViolations(context.Model).Should().ContainSingle()
            .Which.Should().StartWith("Line (table samples.lines) has no tenant identifier");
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

    private sealed class Unmapped() : TenantOwned(TenantId.Create(Guid.Parse("0193e5a0-7c1e-7d3a-9a55-2f1c8e0b6d41")))
    {
        public Guid Id { get; init; }
    }

    private sealed class Order(TenantId tenantId, Guid id) : TenantOwned(tenantId)
    {
        public Guid Id { get; private init; } = id;

        public IList<Line> Lines { get; } = [];
    }

    private sealed class Line
    {
        public required string Text { get; init; }
    }

    private abstract class SampleContextBase : DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder) =>
            optionsBuilder.UseNpgsql("Host=database.invalid");

        protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder) =>
            configurationBuilder.ConfigureValueObjects(typeof(TenantId).Assembly);
    }

    private sealed class UnmappedContext : SampleContextBase
    {
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.HasDefaultSchema("samples");
            modelBuilder.Entity<Unmapped>().ToTable("unmapped").Ignore(unmapped => unmapped.TenantId);
        }
    }

    private sealed class OwnedCollectionContext : SampleContextBase
    {
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.HasDefaultSchema("samples");
            modelBuilder.Entity<Order>().ToTable("orders").OwnsMany(order => order.Lines, lines => lines.ToTable("lines"));
        }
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
