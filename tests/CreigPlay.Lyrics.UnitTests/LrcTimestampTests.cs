using CreigPlay.Lyrics.Parsers.Lrc;
using Xunit;

namespace CreigPlay.Lyrics.UnitTests;

public sealed class LrcTimestampTests
{
    [Fact]
    public void MatchLineTimestamps_ParsesMinuteSecondCentisecond()
    {
        var matches = LrcTimestamp.MatchLineTimestamps("[01:23.45]Line text");
        Assert.Single(matches);
        Assert.True(LrcTimestamp.TryRead(matches[0], out var ts));
        Assert.Equal(TimeSpan.FromSeconds(83.45), ts);
    }

    [Fact]
    public void StripWordTimestamps_RemovesInlineAngleTags()
    {
        var stripped = LrcTimestamp.StripWordTimestamps("<00:01.00>Hello <00:01.50>world");
        Assert.Equal("Hello world", stripped);
    }
}
