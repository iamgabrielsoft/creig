using CreigPlay.Core.Models;
using CreigPlay.Presentation.Rendering;
using Xunit;

namespace CreigPlay.Presentation.Tests;

public sealed class SweepLayoutBuilderTests
{
    [Fact]
    public void BuildAndAggregate_ComputesWeightedLineSweepProgress()
    {
        var line = new LyricLine(TimeSpan.FromSeconds(0), "Hello world")
        {
            Words =
            [
                new LyricWord(TimeSpan.FromSeconds(0), TimeSpan.FromSeconds(2), "Hello"),
                new LyricWord(TimeSpan.FromSeconds(2), TimeSpan.FromSeconds(4), "world")
            ]
        };

        var segments = SweepLayoutBuilder.Build(line, TimeSpan.FromSeconds(2));
        var progress = SweepLayoutBuilder.AggregateProgress(segments);

        Assert.Equal(2, segments.Count);
        Assert.True(progress is > 0.4 and < 0.6);
    }
}
