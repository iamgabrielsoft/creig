using CreigPlay.Core.Models;
using CreigPlay.Lyrics.Parsers.Krc;
using Xunit;

namespace CreigPlay.Lyrics.UnitTests;

public sealed class KrcDocumentParserTests
{
    [Fact]
    public void Parse_ParsesDecodedKrcDocument()
    {
        var parser = new KrcDocumentParser();
        var krc = "[1000,2500]<0,1000,0>Bright <1000,1500,0>sky\n[4000,2000]<0,2000,0>Tonight";

        Assert.True(parser.CanParse(krc));
        var doc = parser.Parse(krc);

        Assert.Equal(LyricFormat.Krc, doc.Format);
        Assert.Equal(2, doc.Lines.Count);
        Assert.Equal(LyricQuality.WordSynced, doc.Quality);
    }
}
