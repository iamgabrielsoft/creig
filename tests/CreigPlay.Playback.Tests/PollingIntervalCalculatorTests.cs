using CreigPlay.Playback.Engine.Spotify.Polling;
using Xunit;

namespace CreigPlay.Playback.Tests;

public sealed class PollingIntervalCalculatorTests
{
    [Fact]
    public void NextDelay_RespectsRateLimitAndPlayingState()
    {
        var calc = new PollingIntervalCalculator();
        var active = calc.NextDelay(isPlaying: true, consecutiveFailures: 0, rateLimitRemaining: null);
        var idle = calc.NextDelay(isPlaying: false, consecutiveFailures: 0, rateLimitRemaining: null);
        var limited = calc.NextDelay(isPlaying: true, consecutiveFailures: 0, rateLimitRemaining: TimeSpan.FromSeconds(30));

        Assert.True(idle >= active);
        Assert.True(limited >= TimeSpan.FromSeconds(30));
    }
}
