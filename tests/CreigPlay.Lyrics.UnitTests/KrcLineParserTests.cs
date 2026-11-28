using CreigPlay.Lyrics.Parsers.Krc;
using Xunit;

namespace CreigPlay.Lyrics.UnitTests;

public sealed class KrcLineParserTests
{
    [Fact]
    public void TryParse_ExtractsWordsAndLineBounds()
    {
        var ok = KrcLineParser.TryParse("[1000,3000]<0,1000,0>Hello <1000,2000,0>world", TimeSpan.Zero, null, out var line);

        Assert.True(ok);
        Assert.NotNull(line);
        Assert.Equal(TimeSpan.FromSeconds(1), line.Start);
        Assert.Equal(2, line.Words.Count);
    }
}
