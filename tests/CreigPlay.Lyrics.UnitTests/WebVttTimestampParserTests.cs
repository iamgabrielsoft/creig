using CreigPlay.Lyrics.Parsers.WebVtt;
using Xunit;

namespace CreigPlay.Lyrics.UnitTests;

public sealed class WebVttTimestampParserTests
{
    [Fact]
    public void TryParseRange_SupportsMinuteAndHourFormats()
    {
        Assert.True(WebVttTimestampParser.TryParseRange("00:01.500 --> 00:04.250", out var s1, out var e1));
        Assert.Equal(TimeSpan.FromSeconds(1.5), s1);
        Assert.Equal(TimeSpan.FromSeconds(4.25), e1);
    }
}
