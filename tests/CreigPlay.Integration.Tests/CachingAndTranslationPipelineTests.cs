using CreigPlay.Core.Models;
using CreigPlay.Lyrics.Caching;
using CreigPlay.Lyrics.Parsers;
using CreigPlay.Lyrics.Translations;
using Xunit;

namespace CreigPlay.Integration.Tests;

public sealed class CachingAndTranslationPipelineTests
{
    [Fact]
    public async Task BilingualMerge_PersistsThroughTieredCache()
    {
        var parser = new CompositeLyricParser();
        var primary = parser.Parse("[00:02.00]<00:02.00>Sous <00:02.60>les <00:03.20>etoiles\n[00:06.00]<00:06.00>La <00:06.50>nuit");
        var donor = new LyricDocument(
            LyricFormat.Lrc,
            [
                new LyricLine(TimeSpan.FromSeconds(2.0), "Sous les etoiles") { Translation = "Under the stars" },
                new LyricLine(TimeSpan.FromSeconds(6.0), "La nuit") { Translation = "The night" }
            ]);

        var merged = new TranslationMerger().Merge(primary, donor);
        var track = new TrackMetadata(new TrackId("fr-1"), "Sous les etoiles", "Lumiere", TimeSpan.FromSeconds(190));

        var tiered = new TieredLyricsCache(new MemoryLyricsCache(), new MemoryLyricsCache());
        await tiered.WriteAsync("karalyr", track, merged, CancellationToken.None);
        var restored = await tiered.ReadAsync("karalyr", track, CancellationToken.None);

        Assert.NotNull(restored);
        Assert.True(restored!.HasTranslations);
        Assert.Equal(LyricQuality.WordSynced, restored.Quality);
    }
}
