using CreigPlay.Lyrics.Providers;
using Xunit;

namespace CreigPlay.Lyrics.UnitTests;

public sealed class LrclibQueryBuilderTests
{
    [Fact]
    public void BuildUrl_EncodesTrackArtistAndDuration()
    {
        var url = LrclibQueryBuilder.BuildUrl("Midnight Drive", "Neon Horizon", TimeSpan.FromSeconds(214));
        Assert.StartsWith(LrclibQueryBuilder.BaseUrl, url, StringComparison.Ordinal);
        Assert.Contains("Midnight", url, StringComparison.Ordinal);
        Assert.Contains("214", url, StringComparison.Ordinal);
    }
}
