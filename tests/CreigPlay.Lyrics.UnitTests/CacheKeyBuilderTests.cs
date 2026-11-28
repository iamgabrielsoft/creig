using CreigPlay.Core.Models;
using CreigPlay.Lyrics.Caching;
using Xunit;

namespace CreigPlay.Lyrics.UnitTests;

public sealed class CacheKeyBuilderTests
{
    [Fact]
    public void Build_IsDeterministicAndSourceScoped()
    {
        var track = new TrackMetadata(new TrackId("1"), "Midnight Drive", "Neon Horizon", TimeSpan.FromSeconds(214));
        var k1 = CacheKeyBuilder.Build("lrclib", track);
        var k2 = CacheKeyBuilder.Build("lrclib", track);
        var k3 = CacheKeyBuilder.Build("karalyr", track);

        Assert.Equal(k1, k2);
        Assert.NotEqual(k1, k3);
    }
}
