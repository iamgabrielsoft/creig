using CreigPlay.Core.Models;
using Xunit;

namespace CreigPlay.Core.Tests;

public sealed class CacheEntryMetadataTests
{
    [Fact]
    public void IsExpired_ComparesTimestampAgainstLifetime()
    {
        var now = new DateTimeOffset(2026, 6, 1, 12, 0, 0, TimeSpan.Zero);
        var fresh = new CacheEntryMetadata("key-1", "lrclib", now.AddHours(-1), TimeSpan.FromHours(2), LyricQuality.LineSynced);
        var stale = new CacheEntryMetadata("key-2", "lrclib", now.AddHours(-3), TimeSpan.FromHours(2), LyricQuality.LineSynced);

        Assert.False(fresh.IsExpired(now));
        Assert.True(stale.IsExpired(now));
    }
}
