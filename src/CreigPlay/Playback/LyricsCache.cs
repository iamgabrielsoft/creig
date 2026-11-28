using System.IO;
using System.Text.Json;
using CreigPlay.Core.Time;
using CreigPlay.Lyrics.Caching;
using CreigPlay.Storage.Core.Paths;
using CreigPlay.Storage.Core.Serialization;

namespace CreigPlay.Playback;

internal sealed class LyricsCache
{
    private readonly string _cacheDirectory;
    private readonly CacheLifetimePolicy _lifetimePolicy = new();
    private readonly AtomicFileWriter _writer = new(PhysicalFileSystem.Instance);

    public LyricsCache(string? cacheDirectory = null)
    {
        _cacheDirectory = cacheDirectory ?? new AppDataPaths().LyricsCacheDirectory;
    }

    public async Task<IReadOnlyList<TimedLyric>?> TryReadAsync(
        LyricsSource source,
        string track,
        string artist,
        CancellationToken cancellationToken,
        TimeSpan duration = default)
    {
        try
        {
            var path = PathFor(source, track, artist, duration);
            if (!File.Exists(path))
                return null;

            await using var stream = File.OpenRead(path);
            var entries = await JsonSerializer.DeserializeAsync<TimedLyric[]>(
                stream,
                cancellationToken: cancellationToken);

            if (entries is null || entries.Any(line => line is null || line.Text is null ||
                line.Words is null || line.Words.Any(w => w is null || w.Text is null || w.End < w.Start)))
            {
                return null;
            }

            if (!LyricVersionMatch.TextMatches(track, entries))
                return null;

            var document = LyricDocumentMapper.ToDocument(entries);
            var lifetime = _lifetimePolicy.GetLifetime(document);
            if (SystemClock.Instance.UtcNow.UtcDateTime - File.GetLastWriteTimeUtc(path) > lifetime)
                return null;

            return entries;
        }
        catch (Exception ex) when (ex is JsonException or IOException or UnauthorizedAccessException)
        {
            return null;
        }
    }

    public Task WriteAsync(
        LyricsSource source,
        string track,
        string artist,
        IReadOnlyList<TimedLyric> lyrics,
        CancellationToken cancellationToken,
        TimeSpan duration = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        if (!LyricVersionMatch.TextMatches(track, lyrics))
            return Task.CompletedTask;

        try
        {
            var path = PathFor(source, track, artist, duration);
            _writer.WriteAllText(path, JsonSerializer.Serialize(lyrics));
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
        }

        return Task.CompletedTask;
    }

    private string PathFor(LyricsSource source, string track, string artist, TimeSpan duration)
    {
        var metadata = LyricDocumentMapper.ToTrackMetadata(track, artist, duration);
        var key = CacheKeyBuilder.Build(source.ToString(), metadata);
        return Path.Combine(_cacheDirectory, $"{key}.json");
    }
}
