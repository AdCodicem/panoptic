using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Panoptic.Organization.Persistence;

namespace Panoptic.Organization;

/// <summary>
/// The entry point of the Organization module: tenants, the organization tree
/// and its projects. It is the module's only public type; everything else is
/// internal and reached through this registration.
/// </summary>
public static class OrganizationModule
{
    /// <summary>The name of the connection string every module reads.</summary>
    public const string ConnectionStringName = "panoptic";

    /// <summary>The tag of the health checks that decide readiness.</summary>
    public const string ReadyTag = "ready";

    /// <summary>Registers the services of the Organization module.</summary>
    /// <param name="services">The host's service collection.</param>
    /// <param name="configuration">The host's configuration, read for the connection string.</param>
    /// <returns>The same service collection, for chaining.</returns>
    public static IServiceCollection AddOrganizationModule(this IServiceCollection services, IConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(configuration);

        services.AddDbContext<OrganizationDbContext>(options => options.UseNpgsql(
            configuration.GetConnectionString(ConnectionStringName),
            npgsql => npgsql.MigrationsHistoryTable(
                OrganizationDbContext.MigrationsHistoryTable,
                OrganizationDbContext.Schema)));

        services.AddHealthChecks()
            .AddCheck<PendingMigrationsHealthCheck>("organization-database", tags: [ReadyTag]);

        return services;
    }

    /// <summary>
    /// Applies the module's pending migrations. Called by the host's
    /// <c>migrate</c> command only, never when the server starts.
    /// </summary>
    /// <param name="services">A service provider scope of the host.</param>
    /// <param name="cancellationToken">Cancels the migration.</param>
    /// <returns>The names of the migrations that were applied, in order.</returns>
    public static async Task<IReadOnlyList<string>> MigrateOrganizationModuleAsync(
        this IServiceProvider services,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(services);

        var database = services.GetRequiredService<OrganizationDbContext>().Database;
        var pending = await database.GetPendingMigrationsAsync(cancellationToken).ConfigureAwait(false);
        string[] applied = [.. pending];
        await database.MigrateAsync(cancellationToken).ConfigureAwait(false);

        return applied;
    }
}
