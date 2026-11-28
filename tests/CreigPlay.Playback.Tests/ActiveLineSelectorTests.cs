using CreigPlay.Core.Models;
using CreigPlay.Playback.Engine.Timeline;
using Xunit;

namespace CreigPlay.Playback.Tests;

public sealed class ActiveLineSelectorTests
{
    [Fact]
    public void SelectIndex_ReturnsLatestLineAtOrBeforePosition()
    {
        var lines = new[]
        {
            new LyricLine(TimeSpan.FromSeconds(2), "Line 1"),
            new LyricLine(TimeSpan.FromSeconds(6), "Line 2"),
            new LyricLine(TimeSpan.FromSeconds(10), "Line 3")
        };

        Assert.Equal(-1, ActiveLineSelector.SelectIndex(lines, TimeSpan.FromSeconds(1)));
        Assert.Equal(0, ActiveLineSelector.SelectIndex(lines, TimeSpan.FromSeconds(2)));
        Assert.Equal(1, ActiveLineSelector.SelectIndex(lines, TimeSpan.FromSeconds(8)));
        Assert.Equal(2, ActiveLineSelector.SelectIndex(lines, TimeSpan.FromSeconds(15)));
    }
}
