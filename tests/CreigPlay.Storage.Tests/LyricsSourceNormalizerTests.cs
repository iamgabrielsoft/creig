using CreigPlay.Core.Models;
using CreigPlay.Storage.Core.Settings;
using Xunit;

namespace CreigPlay.Storage.Tests;

public sealed class LyricsSourceNormalizerTests
{
    [Fact]
    public void Normalize_DeduplicatesAndBackfillsDefaultSources()
    {
        var normalized = LyricsSourceNormalizer.Normalize([
            new SourcePriorityEntry("lrclib", true, 0),
            new SourcePriorityEntry("lrclib", false, 1)
        ]);

        Assert.True(normalized.Count >= 2);
        Assert.Single(normalized, item => item.SourceId == "lrclib");
    }
}
