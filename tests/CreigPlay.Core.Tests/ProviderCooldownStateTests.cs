using CreigPlay.Core.Models;
using Xunit;

namespace CreigPlay.Core.Tests;

public sealed class ProviderCooldownStateTests
{
    [Fact]
    public void IsActive_TracksCooldownBoundary()
    {
        var now = new DateTimeOffset(2026, 6, 1, 12, 0, 0, TimeSpan.Zero);
        var state = new ProviderCooldownState("lrclib", now.AddMinutes(2), "timeout");

        Assert.True(state.IsActive(now));
        Assert.False(state.IsActive(now.AddMinutes(3)));
    }
}
