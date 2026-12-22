using AdCodicem.ValueObjects.Testing;

namespace Panoptic.SharedKernel.UnitTests;

public sealed class TenantIdContract : ValueObjectContract<TenantId, Guid>
{
    protected override IEnumerable<Guid> AcceptedValues =>
        [Guid.Parse("0193e5a0-7c1e-7d3a-9a55-2f1c8e0b6d41")];

    protected override IEnumerable<Guid> RejectedValues => [Guid.Empty];
}
