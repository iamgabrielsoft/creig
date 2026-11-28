using CreigPlay.Core.Models;

namespace CreigPlay.Core.Abstractions;

public interface ILyricsCacheStore
{
    Task<LyricDocument?> ReadAsync(
        string sourceId,
        TrackMetadata track,
        CancellationToken cancellationToken);

    Task WriteAsync(
        string sourceId,
        TrackMetadata track,
        LyricDocument document,
        CancellationToken cancellationToken);
}
