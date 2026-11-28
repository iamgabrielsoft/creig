using CreigPlay.Core.Models;
using Xunit;

namespace CreigPlay.Core.Tests;

public sealed class PlaybackProgressTests
{
    [Fact]
    public void Ratio_ComputesClampedFraction()
    {
        var now = DateTimeOffset.UtcNow;
        var half = new PlaybackProgress(TimeSpan.FromSeconds(50), TimeSpan.FromSeconds(100), true, now);
        var zero = new PlaybackProgress(TimeSpan.FromSeconds(10), TimeSpan.Zero, false, now);

        Assert.Equal(0.5, half.Ratio, 4);
        Assert.Equal(0.0, zero.Ratio, 4);
    }
}
