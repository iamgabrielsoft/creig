using CreigPlay.Core.Models;
using CreigPlay.Playback.Engine.Timeline;
using Xunit;

namespace CreigPlay.Playback.Tests;

public sealed class WordSweepCalculatorTests
{
    [Fact]
    public void ComputeLineProgress_AdvancesAcrossWordSpans()
    {
        var words = new[]
        {
            new LyricWord(TimeSpan.FromSeconds(0), TimeSpan.FromSeconds(2), "Hello"),
            new LyricWord(TimeSpan.FromSeconds(2), TimeSpan.FromSeconds(4), "world")
        };

        Assert.Equal(0.0, WordSweepCalculator.ComputeLineProgress(words, TimeSpan.Zero), 4);
        Assert.Equal(0.5, WordSweepCalculator.ComputeLineProgress(words, TimeSpan.FromSeconds(2)), 4);
        Assert.Equal(1.0, WordSweepCalculator.ComputeLineProgress(words, TimeSpan.FromSeconds(5)), 4);
    }
}
