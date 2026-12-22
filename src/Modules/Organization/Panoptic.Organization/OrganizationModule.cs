using Microsoft.Extensions.DependencyInjection;

namespace Panoptic.Organization;

/// <summary>
/// The entry point of the Organization module: tenants, the organization tree
/// and its projects. It is the module's only public type; everything else is
/// internal and reached through this registration.
/// </summary>
public static class OrganizationModule
{
    /// <summary>Registers the services of the Organization module.</summary>
    /// <param name="services">The host's service collection.</param>
    /// <returns>The same service collection, for chaining.</returns>
    public static IServiceCollection AddOrganizationModule(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);

        return services;
    }
}
