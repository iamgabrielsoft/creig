using CreigPlay.Core.Models;

namespace CreigPlay.Lyrics.Caching;

public sealed class CacheLifetimePolicy
{
    public TimeSpan WordSyncedLifetime { get; init; } = TimeSpan.FromDays(7);
    public TimeSpan LineSyncedLifetime { get; init; } = TimeSpan.FromDays(1);

    public TimeSpan GetLifetime(LyricDocument document) =>
        document.Quality == LyricQuality.WordSynced ? WordSyncedLifetime : LineSyncedLifetime;
}
