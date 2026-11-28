using CreigPlay.Core.Models;
using CreigPlay.Playback.Engine.Timeline;
using Xunit;

namespace CreigPlay.Playback.Tests;

public sealed class LinearTimelineEstimatorTests
{
    [Fact]
    public void EstimatePosition_AdvancesWhenPlayingAndFreezesWhenPaused()
    {
        var estimator = new LinearTimelineEstimator();
        var t0 = new DateTimeOffset(2026, 6, 1, 12, 0, 0, TimeSpan.Zero);
        var playing = new PlaybackProgress(TimeSpan.FromSeconds(10), TimeSpan.FromSeconds(100), true, t0);
        var paused = new PlaybackProgress(TimeSpan.FromSeconds(10), TimeSpan.FromSeconds(100), false, t0);

        Assert.Equal(TimeSpan.FromSeconds(15), estimator.EstimatePosition(playing, t0.AddSeconds(5)));
        Assert.Equal(TimeSpan.FromSeconds(10), estimator.EstimatePosition(paused, t0.AddSeconds(5)));
    }
}
