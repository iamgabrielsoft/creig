using CreigPlay.Core.Models;
using Xunit;

namespace CreigPlay.Core.Tests;

public sealed class RateLimitWindowTests
{
    [Fact]
    public void Remaining_IsZeroAfterWindowExpires()
    {
        var now = new DateTimeOffset(2026, 6, 1, 12, 0, 0, TimeSpan.Zero);
        var active = new RateLimitWindow(now.AddSeconds(25), "429");
        var expired = new RateLimitWindow(now.AddSeconds(-5), "429");

        Assert.True(active.IsBlocked(now));
        Assert.Equal(TimeSpan.FromSeconds(25), active.Remaining(now));
        Assert.False(expired.IsBlocked(now));
        Assert.Equal(TimeSpan.Zero, expired.Remaining(now));
    }
}
