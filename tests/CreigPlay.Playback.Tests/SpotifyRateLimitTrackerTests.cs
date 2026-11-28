using CreigPlay.Playback.Engine.Spotify.Polling;
using Xunit;

namespace CreigPlay.Playback.Tests;

public sealed class SpotifyRateLimitTrackerTests
{
    [Fact]
    public void RecordAndClear_TogglesLimitState()
    {
        var tracker = new SpotifyRateLimitTracker();
        tracker.Record(TimeSpan.FromSeconds(20), "429");

        Assert.True(tracker.IsLimited);
        Assert.True(tracker.Remaining > TimeSpan.Zero);

        tracker.Clear();
        Assert.False(tracker.IsLimited);
    }
}
