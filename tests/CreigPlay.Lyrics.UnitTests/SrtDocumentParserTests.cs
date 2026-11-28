using CreigPlay.Lyrics.Parsers.Srt;
using Xunit;

namespace CreigPlay.Lyrics.UnitTests;

public sealed class SrtDocumentParserTests
{
    [Fact]
    public void Parse_ReadsSrtCuesAndTimestamps()
    {
        var srt = "1\n00:00:01,000 --> 00:00:04,500\nFirst line\n\n2\n00:00:05,000 --> 00:00:08,000\nSecond line";
        var parser = new SrtDocumentParser();

        Assert.True(parser.CanParse(srt));
        var doc = parser.Parse(srt);

        Assert.Equal(2, doc.Lines.Count);
        Assert.Equal(TimeSpan.FromSeconds(1), doc.Lines[0].Start);
        Assert.Equal("First line", doc.Lines[0].Text);
    }
}
