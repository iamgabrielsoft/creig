using CreigPlay.Core.Models;
using Xunit;

namespace CreigPlay.Core.Tests;

public sealed class LyricOffsetEntryTests
{
    [Fact]
    public void Clamp_KeepsOffsetWithinSupportedRange()
    {
        var high = new LyricOffsetEntry("track", 99.0).Clamp();
        var low = new LyricOffsetEntry("track", -99.0).Clamp();

        Assert.Equal(LyricOffsetEntry.MaxOffsetSeconds, high.OffsetSeconds);
        Assert.Equal(LyricOffsetEntry.MinOffsetSeconds, low.OffsetSeconds);
    }
}
