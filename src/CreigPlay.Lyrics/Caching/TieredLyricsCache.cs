using CreigPlay.Core.Abstractions;
using CreigPlay.Core.Models;

namespace CreigPlay.Lyrics.Caching;

public sealed class TieredLyricsCache : ILyricsCacheStore
{
    private readonly ILyricsCacheStore _primary;
    private readonly ILyricsCacheStore _secondary;

    public TieredLyricsCache(ILyricsCacheStore primary, ILyricsCacheStore secondary)
    {
        _primary = primary;
        _secondary = secondary;
    }

    public async Task<LyricDocument?> ReadAsync(string sourceId, TrackMetadata track, CancellationToken cancellationToken)
    {
        var hit = await _primary.ReadAsync(sourceId, track, cancellationToken);
        if (hit is not null)
            return hit;

        var secondaryHit = await _secondary.ReadAsync(sourceId, track, cancellationToken);
        if (secondaryHit is not null)
            await _primary.WriteAsync(sourceId, track, secondaryHit, cancellationToken);

        return secondaryHit;
    }

    public async Task WriteAsync(string sourceId, TrackMetadata track, LyricDocument document, CancellationToken cancellationToken)
    {
        await _primary.WriteAsync(sourceId, track, document, cancellationToken);
        await _secondary.WriteAsync(sourceId, track, document, cancellationToken);
    }
}
