using TeamPulse.Domain;
using Xunit;

namespace TeamPulse.Tests;

public sealed class DomainRulesTests
{
    [Fact]
    public void PulseEntry_ScoreMustBeBetween1And5()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            new PulseEntry(Guid.NewGuid(), 0, null, Guid.NewGuid(), DateTimeOffset.UtcNow));

        Assert.Throws<ArgumentOutOfRangeException>(() =>
            new PulseEntry(Guid.NewGuid(), 6, null, Guid.NewGuid(), DateTimeOffset.UtcNow));
    }
}
