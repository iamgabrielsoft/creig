using CreigPlay.Lyrics.Parsers.Lrc;
using Xunit;

namespace CreigPlay.Lyrics.UnitTests;

public sealed class EnhancedLrcParserTests
{
    [Fact]
    public void ExtractWords_BuildsWordLevelTimingList()
    {
        var raw = "<00:01.00>We <00:01.50>shine <00:02.00>bright";
        var words = EnhancedLrcParser.ExtractWords(raw, "We shine bright", TimeSpan.FromSeconds(1), TimeSpan.Zero);

        Assert.True(words.Count >= 3);
        Assert.Equal(TimeSpan.FromSeconds(1.0), words[0].Start);
        Assert.Equal(TimeSpan.FromSeconds(1.5), words[1].Start);
    }
}
