using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Panoptic.Organization.Tenants;

namespace Panoptic.Organization.Persistence;

internal sealed class TenantConfiguration : IEntityTypeConfiguration<Tenant>
{
    public const int NameMaxLength = 200;

    public void Configure(EntityTypeBuilder<Tenant> builder)
    {
        builder.ToTable("tenants");
        builder.HasKey(tenant => tenant.Id).HasName("pk_tenants");
        builder.Property(tenant => tenant.Id).HasColumnName("id").ValueGeneratedNever();
        builder.Property(tenant => tenant.Name).HasColumnName("name").HasMaxLength(NameMaxLength);
        builder.Property(tenant => tenant.CreatedAt).HasColumnName("created_at");

        // A single-tenant instance needs its tenant before anyone can sign in.
        builder.HasData(new Tenant(
            Tenant.DefaultId,
            "Default",
            new DateTimeOffset(2026, 12, 22, 0, 0, 0, TimeSpan.Zero)));
    }
}
