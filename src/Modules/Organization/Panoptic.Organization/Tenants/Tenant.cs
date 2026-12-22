using Panoptic.SharedKernel;

namespace Panoptic.Organization.Tenants;

/// <summary>
/// An organization that owns a tree of projects and everything below it. A
/// single-tenant instance has exactly one, created by the first migration.
/// </summary>
internal sealed class Tenant
{
    /// <summary>The identifier of the tenant every single-tenant instance starts with.</summary>
    public static readonly TenantId DefaultId = TenantId.Create(Guid.Parse("01940000-0000-7000-8000-000000000001"));

    public Tenant(TenantId id, string name, DateTimeOffset createdAt)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);

        Id = id;
        Name = name;
        CreatedAt = createdAt;
    }

    /// <summary>Gets the tenant's identifier: the value every business row of the tenant carries.</summary>
    public TenantId Id { get; private init; }

    public string Name { get; private set; }

    public DateTimeOffset CreatedAt { get; private init; }
}
