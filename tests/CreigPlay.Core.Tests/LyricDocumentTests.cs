using CreigPlay.Core.Models;
using Xunit;

namespace CreigPlay.Core.Tests;

public sealed class LyricDocumentTests
{
    [Fact]
    public void EmptyDocument_ReportsNoneQuality()
    {
        Assert.True(LyricDocument.Empty.IsEmpty);
        Assert.False(LyricDocument.Empty.HasTranslations);
        Assert.Equal(LyricQuality.None, LyricDocument.Empty.Quality);
    }

    [Fact]
    public void WordSyncedDocument_ReportsWordSyncedQuality()
    {
        var doc = new LyricDocument(
            LyricFormat.EnhancedLrc,
            [
                new LyricLine(TimeSpan.FromSeconds(1), "Hello")
                {
                    Words = [new LyricWord(TimeSpan.FromSeconds(1), TimeSpan.FromSeconds(2), "Hello")]
                }
            ]);

        Assert.False(doc.IsEmpty);
        Assert.Equal(LyricQuality.WordSynced, doc.Quality);
    }

    [Fact]
    public void PlainTextDocument_ReportsPlainTextQuality()
    {
        var doc = new LyricDocument(
            LyricFormat.PlainText,
            [new LyricLine(TimeSpan.Zero, "Unsynced line") { IsPlainText = true }]);

        Assert.Equal(LyricQuality.PlainText, doc.Quality);
    }
}
