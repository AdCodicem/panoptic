using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace Panoptic.Organization.Persistence;

/// <summary>
/// Ready when the database answers and holds every migration of this version:
/// the server never migrates by itself (docs/adr/0013-database-migrations.md).
/// </summary>
internal sealed class PendingMigrationsHealthCheck(OrganizationDbContext context) : IHealthCheck
{
    public async Task<HealthCheckResult> CheckHealthAsync(
        HealthCheckContext context1,
        CancellationToken cancellationToken = default)
    {
        if (!await context.Database.CanConnectAsync(cancellationToken).ConfigureAwait(false))
        {
            return HealthCheckResult.Unhealthy("The database does not answer.");
        }

        var pending = await context.Database.GetPendingMigrationsAsync(cancellationToken).ConfigureAwait(false);
        var count = pending.Count();

        return count == 0
            ? HealthCheckResult.Healthy()
            : HealthCheckResult.Unhealthy($"{count} migration(s) of the Organization module are not applied. Run the migrate command.");
    }
}
