using CreigPlay.Core.Models;
using CreigPlay.Lyrics.Caching;
using Xunit;

namespace CreigPlay.Lyrics.UnitTests;

public sealed class CacheLifetimePolicyTests
{
    [Fact]
    public void GetLifetime_GivesWordSyncedLongerOrEqualLifetime()
    {
        var policy = new CacheLifetimePolicy();
        var wordDoc = new LyricDocument(
            LyricFormat.EnhancedLrc,
            [
                new LyricLine(TimeSpan.FromSeconds(1), "Hi")
                {
                    Words = [new LyricWord(TimeSpan.FromSeconds(1), TimeSpan.FromSeconds(2), "Hi")]
                }
            ]);
        var lineDoc = new LyricDocument(LyricFormat.Lrc, [new LyricLine(TimeSpan.FromSeconds(1), "Hi")]);

        Assert.True(policy.GetLifetime(wordDoc) >= policy.GetLifetime(lineDoc));
    }
}
