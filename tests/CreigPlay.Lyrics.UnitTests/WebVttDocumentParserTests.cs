using CreigPlay.Lyrics.Parsers.WebVtt;
using Xunit;

namespace CreigPlay.Lyrics.UnitTests;

public sealed class WebVttDocumentParserTests
{
    [Fact]
    public void Parse_ParsesWebVttCues()
    {
        var vtt = "WEBVTT\n\n00:00:01.000 --> 00:00:04.000\nOpening line\n\n00:00:05.000 --> 00:00:08.500\nSecond line";
        var parser = new WebVttDocumentParser();

        Assert.True(parser.CanParse(vtt));
        var doc = parser.Parse(vtt);

        Assert.Equal(2, doc.Lines.Count);
        Assert.Equal("Opening line", doc.Lines[0].Text);
    }
}
