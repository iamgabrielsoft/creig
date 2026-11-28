using CreigPlay.Core.Models;
using CreigPlay.Lyrics.Parsers.Plain;
using Xunit;

namespace CreigPlay.Lyrics.UnitTests;

public sealed class PlainTextDocumentParserTests
{
    [Fact]
    public void Parse_MarksLinesAsPlainTextOrDistributesWithDuration()
    {
        var parser = new PlainTextDocumentParser();
        var plain = parser.Parse("Line one\n\nLine two");
        Assert.Equal(LyricQuality.PlainText, plain.Quality);
        Assert.Single(plain.Lines);

        var timed = parser.Parse("Line one\n\nLine two", duration: TimeSpan.FromSeconds(20));
        Assert.Equal(2, timed.Lines.Count);
        Assert.Equal(LyricQuality.EstimatedLine, timed.Quality);
    }
}
