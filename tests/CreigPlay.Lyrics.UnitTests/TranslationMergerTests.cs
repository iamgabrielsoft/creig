using CreigPlay.Core.Models;
using CreigPlay.Lyrics.Translations;
using Xunit;

namespace CreigPlay.Lyrics.UnitTests;

public sealed class TranslationMergerTests
{
    [Fact]
    public void Merge_AlignsDonorTranslationsOntoPrimaryLines()
    {
        var primary = new LyricDocument(
            LyricFormat.EnhancedLrc,
            [
                new LyricLine(TimeSpan.FromSeconds(2), "Sous les etoiles"),
                new LyricLine(TimeSpan.FromSeconds(6), "La nuit commence")
            ]);

        var donor = new LyricDocument(
            LyricFormat.Lrc,
            [
                new LyricLine(TimeSpan.FromSeconds(2.1), "Sous les etoiles") { Translation = "Under the stars" },
                new LyricLine(TimeSpan.FromSeconds(6.1), "La nuit commence") { Translation = "The night begins" }
            ]);

        var merger = new TranslationMerger();
        var merged = merger.Merge(primary, donor);

        Assert.True(merged.HasTranslations);
        Assert.Equal("Under the stars", merged.Lines[0].Translation);
        Assert.Equal("The night begins", merged.Lines[1].Translation);
    }
}
