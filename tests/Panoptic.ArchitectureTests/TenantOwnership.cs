using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using Panoptic.SharedKernel;

namespace Panoptic.ArchitectureTests;

/// <summary>
/// Every table that holds business data carries a tenant identifier
/// (docs/adr/0007-single-tenant-first-tenant-ready-model.md).
/// </summary>
public static class TenantOwnership
{
    /// <summary>Lists the entity types of a model whose table has no tenant identifier.</summary>
    /// <param name="model">The model of a module's database context.</param>
    /// <returns>One sentence per table without a tenant identifier; empty when every table has one.</returns>
    public static IReadOnlyList<string> FindViolations(IReadOnlyModel model)
    {
        ArgumentNullException.ThrowIfNull(model);

        return
        [
            .. model.GetEntityTypes()
                .Where(entity => !entity.IsOwned() && !HasTenantIdentifier(entity))
                .Select(entity =>
                    $"{entity.ClrType.Name} (table {entity.GetSchemaQualifiedTableName()}) has no tenant identifier: " +
                    $"derive it from {nameof(TenantOwned)}."),
        ];
    }

    // The tenants table itself is the one exception: its key is the tenant identifier.
    private static bool HasTenantIdentifier(IReadOnlyEntityType entity) =>
        typeof(TenantOwned).IsAssignableFrom(entity.ClrType)
        || entity.FindPrimaryKey() is { Properties: [{ ClrType: var key }] } && key == typeof(TenantId);
}
