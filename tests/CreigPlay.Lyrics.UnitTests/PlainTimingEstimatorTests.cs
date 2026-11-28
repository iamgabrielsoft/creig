using CreigPlay.Lyrics.Parsers.Plain;
using Xunit;

namespace CreigPlay.Lyrics.UnitTests;

public sealed class PlainTimingEstimatorTests
{
    [Fact]
    public void DistributeAcrossDuration_SpreadsLinesEvenly()
    {
        var lines = PlainTimingEstimator.DistributeAcrossDuration(["One", "Two", "Three"], TimeSpan.FromSeconds(30));

        Assert.Equal(3, lines.Count);
        Assert.True(lines[0].Start < lines[1].Start);
        Assert.True(lines[1].Start < lines[2].Start);
        Assert.All(lines, line => Assert.True(line.IsEstimatedTiming));
    }
}
