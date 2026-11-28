using CreigPlay.Core.Models;
using CreigPlay.Lyrics.Parsers;
using Xunit;

namespace CreigPlay.Lyrics.UnitTests;

public sealed class CompositeLyricParserTests
{
    [Fact]
    public void Parse_DispatchesToMatchingParser()
    {
        var composite = new CompositeLyricParser();

        var lrc = composite.Parse("[00:01.00]Hello\n[00:04.00]World");
        Assert.Equal(LyricFormat.Lrc, lrc.Format);
        Assert.Equal(2, lrc.Lines.Count);

        var empty = composite.Parse("   ");
        Assert.True(empty.IsEmpty);
    }
}
