using CreigPlay.Core.Models;
using CreigPlay.Lyrics.Parsers.Ttml;
using Xunit;

namespace CreigPlay.Lyrics.UnitTests;

public sealed class TtmlDocumentParserTests
{
    [Fact]
    public void Parse_ExtractsSpansAndTranslations()
    {
        var ttml = """
<tt xmlns="http://www.w3.org/ns/ttml" xmlns:ttm="http://www.w3.org/ns/ttml#metadata">
  <body><div>
    <p begin="00:00:01.000" end="00:00:04.000">
      <span begin="00:00:01.000" end="00:00:02.500">Golden </span>
      <span begin="00:00:02.500" end="00:00:04.000">light</span>
    </p>
  </div></body>
</tt>
""";
        var parser = new TtmlDocumentParser();
        Assert.True(parser.CanParse(ttml));
        var doc = parser.Parse(ttml);

        Assert.Equal(LyricFormat.Ttml, doc.Format);
        Assert.Single(doc.Lines);
        Assert.Equal(LyricQuality.WordSynced, doc.Quality);
    }
}
