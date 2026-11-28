using CreigPlay.Lyrics.Parsers.Ttml;
using Xunit;

namespace CreigPlay.Lyrics.UnitTests;

public sealed class TtmlClockParserTests
{
    [Fact]
    public void TryParse_SupportsHourMinuteSecondAndSecondsSuffix()
    {
        Assert.True(TtmlClockParser.TryParse("00:01:05.250", out var full));
        Assert.Equal(TimeSpan.FromSeconds(65.25), full);

        Assert.True(TtmlClockParser.TryParse("12.5s", out var sec));
        Assert.Equal(TimeSpan.FromSeconds(12.5), sec);

        Assert.False(TtmlClockParser.TryParse("", out _));
    }
}
