using CreigPlay.Core.Models;
using CreigPlay.Lyrics.Caching;
using Xunit;

namespace CreigPlay.Lyrics.UnitTests;

public sealed class TieredLyricsCacheTests
{
    [Fact]
    public async Task Read_PromotesSecondaryHitIntoPrimary()
    {
        var primary = new MemoryLyricsCache();
        var secondary = new MemoryLyricsCache();
        var tiered = new TieredLyricsCache(primary, secondary);
        var track = new TrackMetadata(new TrackId("1"), "Song", "Artist", TimeSpan.FromSeconds(180));
        var doc = new LyricDocument(LyricFormat.Lrc, [new LyricLine(TimeSpan.FromSeconds(2), "Line")]);

        await secondary.WriteAsync("lrclib", track, doc, CancellationToken.None);
        var result = await tiered.ReadAsync("lrclib", track, CancellationToken.None);
        var promoted = await primary.ReadAsync("lrclib", track, CancellationToken.None);

        Assert.NotNull(result);
        Assert.NotNull(promoted);
    }
}
