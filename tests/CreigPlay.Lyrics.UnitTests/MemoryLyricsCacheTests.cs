using CreigPlay.Core.Models;
using CreigPlay.Lyrics.Caching;
using Xunit;

namespace CreigPlay.Lyrics.UnitTests;

public sealed class MemoryLyricsCacheTests
{
    [Fact]
    public async Task WriteAndRead_ReturnsCachedDocument()
    {
        var cache = new MemoryLyricsCache();
        var track = new TrackMetadata(new TrackId("1"), "Midnight Drive", "Neon Horizon", TimeSpan.FromSeconds(214));
        var doc = new LyricDocument(LyricFormat.Lrc, [new LyricLine(TimeSpan.FromSeconds(1), "Hello")]);

        await cache.WriteAsync("lrclib", track, doc, CancellationToken.None);
        var fetched = await cache.ReadAsync("lrclib", track, CancellationToken.None);

        Assert.NotNull(fetched);
        Assert.Single(fetched!.Lines);
    }
}
