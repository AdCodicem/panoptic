namespace Panoptic.SharedKernel;

/// <summary>
/// The base type of every entity that holds business data: it gives the
/// entity, and so its table, the identifier of the tenant that owns the row
/// (docs/adr/0007-single-tenant-first-tenant-ready-model.md). An architecture
/// test refuses a table mapped from a type that does not derive from it.
/// </summary>
public abstract class TenantOwned
{
    /// <summary>Initializes an entity owned by <paramref name="tenantId"/>.</summary>
    /// <param name="tenantId">The tenant that owns the entity.</param>
    protected TenantOwned(TenantId tenantId) => TenantId = tenantId;

    /// <summary>Gets the tenant that owns the entity. It never changes.</summary>
    public TenantId TenantId { get; private init; }
}
