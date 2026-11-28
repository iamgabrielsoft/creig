using CreigPlay.Lyrics.Matching;
using Xunit;

namespace CreigPlay.Lyrics.UnitTests;

public sealed class FilenameMetadataParserTests
{
    [Fact]
    public void SplitArtistAndTitle_SplitsDashSeparatedFilename()
    {
        var (artist, title) = FilenameMetadataParser.SplitArtistAndTitle("Neon Horizon - Midnight Drive");
        Assert.Equal("Neon Horizon", artist);
        Assert.Equal("Midnight Drive", title);
    }
}
