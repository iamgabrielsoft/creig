using CreigPlay.Playback.Engine.Timeline;
using Xunit;

namespace CreigPlay.Playback.Tests;

public sealed class LyricOffsetCalculatorTests
{
    [Fact]
    public void Apply_NeverReturnsNegativeTime()
    {
        Assert.Equal(TimeSpan.FromSeconds(12), LyricOffsetCalculator.Apply(TimeSpan.FromSeconds(10), 2.0));
        Assert.Equal(TimeSpan.Zero, LyricOffsetCalculator.Apply(TimeSpan.FromSeconds(1), -5.0));
    }
}
