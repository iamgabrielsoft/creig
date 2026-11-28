using CreigPlay.Lyrics.Matching;
using Xunit;

namespace CreigPlay.Lyrics.UnitTests;

public sealed class VersionTagExtractorTests
{
    [Fact]
    public void ExtractLanguageCode_IdentifiesExplicitLanguageVersions()
    {
        Assert.Equal("en", VersionTagExtractor.ExtractLanguageCode("Song Name (English Ver.)"));
        Assert.Null(VersionTagExtractor.ExtractLanguageCode("Song Name"));
    }
}
