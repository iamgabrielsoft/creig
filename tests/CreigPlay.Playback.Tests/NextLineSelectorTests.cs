using CreigPlay.Core.Models;
using CreigPlay.Playback.Engine.Timeline;
using Xunit;

namespace CreigPlay.Playback.Tests;

public sealed class NextLineSelectorTests
{
    [Fact]
    public void Select_ReturnsFollowingLineOrNullAtEnd()
    {
        var lines = new[]
        {
            new LyricLine(TimeSpan.FromSeconds(2), "Line 1"),
            new LyricLine(TimeSpan.FromSeconds(6), "Line 2")
        };

        Assert.Equal("Line 2", NextLineSelector.Select(lines, 0)?.Text);
        Assert.Null(NextLineSelector.Select(lines, 1));
    }
}
