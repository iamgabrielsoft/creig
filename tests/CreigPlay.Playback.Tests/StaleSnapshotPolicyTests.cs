using CreigPlay.Playback.Engine.Spotify.Polling;
using Xunit;

namespace CreigPlay.Playback.Tests;

public sealed class StaleSnapshotPolicyTests
{
    [Fact]
    public void IsStale_DetectsExpiredSnapshots()
    {
        var policy = new StaleSnapshotPolicy { MaxStaleAge = TimeSpan.FromSeconds(10) };
        var now = new DateTimeOffset(2026, 6, 1, 12, 0, 0, TimeSpan.Zero);

        Assert.False(policy.IsStale(now.AddSeconds(-4), now));
        Assert.True(policy.IsStale(now.AddSeconds(-15), now));
    }
}
