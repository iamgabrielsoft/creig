using CreigPlay.Core.Models;
using CreigPlay.Lyrics.Parsers.Lrc;
using Xunit;

namespace CreigPlay.Lyrics.UnitTests;

public sealed class LrcDocumentParserTests
{
    [Fact]
    public void Parse_ProducesSortedLinesAndDetectsWordSync()
    {
        var parser = new LrcDocumentParser();
        var content = "[00:04.00]<00:04.00>Second <00:04.50>line\n[00:01.00]<00:01.00>First <00:01.50>line";

        Assert.True(parser.CanParse(content));
        var doc = parser.Parse(content);

        Assert.Equal(2, doc.Lines.Count);
        Assert.Equal(TimeSpan.FromSeconds(1), doc.Lines[0].Start);
        Assert.Equal(LyricQuality.WordSynced, doc.Quality);
    }
}
