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
    /// <summary>Lists the tables of a model that have no tenant identifier.</summary>
    /// <param name="model">The model of a module's database context.</param>
    /// <returns>One sentence per table without a tenant identifier; empty when every table has one.</returns>
    public static IReadOnlyList<string> FindViolations(IReadOnlyModel model)
    {
        ArgumentNullException.ThrowIfNull(model);

        // The table decides, not the type: an entity that derives from
        // TenantOwned and ignores the property, or an owned collection in a
        // table of its own, has no tenant column whatever its base type says.
        return
        [
            .. model.GetEntityTypes()
                .GroupBy(entity => entity.GetSchemaQualifiedTableName() ?? entity.Name, StringComparer.Ordinal)
                .Where(table => !table.Any(HasTenantIdentifier))
                .Select(table =>
                    $"{table.First().ClrType.Name} (table {table.Key}) has no tenant identifier: " +
                    $"derive it from {nameof(TenantOwned)}."),
        ];
    }

    // A mapped column of type TenantId: the property TenantOwned gives, or the
    // key of the tenants table itself. The type cannot be null, so neither can the column.
    private static bool HasTenantIdentifier(IReadOnlyEntityType entity) =>
        entity.GetProperties().Any(property => property.ClrType == typeof(TenantId));
}
