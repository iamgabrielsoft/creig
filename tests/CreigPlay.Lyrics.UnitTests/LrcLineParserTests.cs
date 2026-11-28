using CreigPlay.Lyrics.Parsers.Lrc;
using Xunit;

namespace CreigPlay.Lyrics.UnitTests;

public sealed class LrcLineParserTests
{
    [Fact]
    public void ParseLine_ExpandsMultipleTimestamps()
    {
        var lines = LrcLineParser.ParseLine("[00:05.00][00:25.00]Chorus repeats", TimeSpan.Zero, stripCredits: true).ToList();
        Assert.Equal(2, lines.Count);
        Assert.Equal(TimeSpan.FromSeconds(5), lines[0].Start);
        Assert.Equal(TimeSpan.FromSeconds(25), lines[1].Start);
    }
}
