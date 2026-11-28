using CreigPlay.Lyrics.Matching;
using Xunit;

namespace CreigPlay.Lyrics.UnitTests;

public sealed class InstrumentalDetectorTests
{
    [Fact]
    public void IsInstrumental_DetectsInstrumentalMarkers()
    {
        Assert.True(InstrumentalDetector.IsInstrumental("Midnight Drive (Instrumental)"));
        Assert.True(InstrumentalDetector.IsInstrumental("Harbor Echo - Karaoke Version"));
        Assert.False(InstrumentalDetector.IsInstrumental("Midnight Drive"));
    }
}
