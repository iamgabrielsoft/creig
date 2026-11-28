using System.Collections.Concurrent;
using CreigPlay.Core.Abstractions;
using CreigPlay.Core.Models;
using CreigPlay.Core.Time;

namespace CreigPlay.Lyrics.Caching;

public sealed class MemoryLyricsCache : ILyricsCacheStore
{
    private readonly ConcurrentDictionary<string, (LyricDocument Document, DateTimeOffset ExpiresAtUtc)> _entries = new();
    private readonly CacheLifetimePolicy _lifetimePolicy;
    private readonly IClock _clock;

    public MemoryLyricsCache(CacheLifetimePolicy? lifetimePolicy = null, IClock? clock = null)
    {
        _lifetimePolicy = lifetimePolicy ?? new CacheLifetimePolicy();
        _clock = clock ?? SystemClock.Instance;
    }

    public Task<LyricDocument?> ReadAsync(string sourceId, TrackMetadata track, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var key = CacheKeyBuilder.Build(sourceId, track);
        if (_entries.TryGetValue(key, out var entry) && entry.ExpiresAtUtc > _clock.UtcNow)
            return Task.FromResult<LyricDocument?>(entry.Document);

        _entries.TryRemove(key, out _);
        return Task.FromResult<LyricDocument?>(null);
    }

    public Task WriteAsync(string sourceId, TrackMetadata track, LyricDocument document, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var key = CacheKeyBuilder.Build(sourceId, track);
        var expiresAt = _clock.UtcNow + _lifetimePolicy.GetLifetime(document);
        _entries[key] = (document, expiresAt);
        return Task.CompletedTask;
    }
}
