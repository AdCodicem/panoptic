using AdCodicem.ValueObjects;
using AdCodicem.ValueObjects.Annotations;

namespace Panoptic.SharedKernel;

/// <summary>
/// Identifies the tenant that owns a row of business data. Every business
/// table carries one (docs/adr/0007-single-tenant-first-tenant-ready-model.md).
/// </summary>
[ValueObject<Guid>]
public readonly partial struct TenantId : IValueObjectValidator<Guid>
{
    /// <summary>Rejects the empty identifier: a row owned by no tenant would escape tenant isolation.</summary>
    /// <param name="value">The candidate identifier.</param>
    /// <returns>Success, or the reason the value is refused.</returns>
    public static ValidationResult ValidateValue(in Guid value) =>
        value == Guid.Empty ? ValidationResult.Required("A tenant identifier cannot be empty.") : ValidationResult.Success;

    /// <summary>Creates a new, time-ordered tenant identifier.</summary>
    /// <param name="timeProvider">The clock the identifier's timestamp is read from.</param>
    /// <returns>A tenant identifier that no other call returns.</returns>
    public static TenantId New(TimeProvider timeProvider)
    {
        ArgumentNullException.ThrowIfNull(timeProvider);

        return Create(Guid.CreateVersion7(timeProvider.GetUtcNow()));
    }
}
