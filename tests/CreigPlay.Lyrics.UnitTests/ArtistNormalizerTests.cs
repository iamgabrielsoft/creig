using CreigPlay.Lyrics.Matching;
using Xunit;

namespace CreigPlay.Lyrics.UnitTests;

public sealed class ArtistNormalizerTests
{
    [Fact]
    public void NormalizePrimary_ExtractsLeadArtist()
    {
        var artist = ArtistNormalizer.NormalizePrimary("Neon Horizon, Guest Vocalist");
        Assert.Equal("neonhorizon", artist);
    }
}
