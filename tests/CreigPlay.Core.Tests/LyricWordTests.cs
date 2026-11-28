using CreigPlay.Core.Models;
using Xunit;

namespace CreigPlay.Core.Tests;

public sealed class LyricWordTests
{
    [Fact]
    public void ProgressAt_ClampsBetweenZeroAndOne()
    {
        var word = new LyricWord(TimeSpan.FromSeconds(2), TimeSpan.FromSeconds(4), "glow");

        Assert.Equal(TimeSpan.FromSeconds(2), word.Duration);
        Assert.Equal(0.0, word.ProgressAt(TimeSpan.FromSeconds(1)));
        Assert.Equal(0.5, word.ProgressAt(TimeSpan.FromSeconds(3)), 4);
        Assert.Equal(1.0, word.ProgressAt(TimeSpan.FromSeconds(5)));
    }
}
