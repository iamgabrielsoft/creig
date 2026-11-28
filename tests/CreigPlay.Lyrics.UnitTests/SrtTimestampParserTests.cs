using CreigPlay.Lyrics.Parsers.Srt;
using Xunit;

namespace CreigPlay.Lyrics.UnitTests;

public sealed class SrtTimestampParserTests
{
    [Fact]
    public void TryParseRange_ReadsCommaMilliseconds()
    {
        var ok = SrtTimestampParser.TryParseRange("00:01:02,250 --> 00:01:05,750", out var start, out var end);
        Assert.True(ok);
        Assert.Equal(TimeSpan.FromSeconds(62.25), start);
        Assert.Equal(TimeSpan.FromSeconds(65.75), end);
    }
}
