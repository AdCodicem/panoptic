namespace Panoptic.SharedKernel.UnitTests;

public sealed class TenantIdTests
{
    [Fact]
    public void New_should_return_a_version_7_identifier_stamped_by_the_clock()
    {
        var now = new DateTimeOffset(2026, 12, 22, 10, 30, 0, TimeSpan.Zero);

        var id = TenantId.New(new FixedTimeProvider(now));

        id.Value.Version.Should().Be(7);
        ReadTimestamp(id.Value).Should().Be(now);
    }

    [Fact]
    public void New_should_return_a_different_identifier_on_each_call()
    {
        var clock = new FixedTimeProvider(new DateTimeOffset(2026, 12, 22, 10, 30, 0, TimeSpan.Zero));

        var first = TenantId.New(clock);
        var second = TenantId.New(clock);

        first.Should().NotBe(second);
    }

    // The first 48 bits of a version 7 UUID are its Unix time in milliseconds.
    private static DateTimeOffset ReadTimestamp(Guid value)
    {
        var bytes = value.ToByteArray(bigEndian: true);
        long milliseconds = 0;
        foreach (var part in bytes.AsSpan(0, 6))
        {
            milliseconds = (milliseconds << 8) | part;
        }

        return DateTimeOffset.FromUnixTimeMilliseconds(milliseconds);
    }

    private sealed class FixedTimeProvider(DateTimeOffset now) : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => now;
    }
}
