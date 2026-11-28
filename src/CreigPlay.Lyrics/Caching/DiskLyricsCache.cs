using System.Text.Json;
using CreigPlay.Core.Abstractions;
using CreigPlay.Core.Models;
using CreigPlay.Core.Time;

namespace CreigPlay.Lyrics.Caching;

public sealed class DiskLyricsCache : ILyricsCacheStore
{
    private readonly string _directory;
    private readonly CacheLifetimePolicy _lifetimePolicy;
    private readonly CacheEntryValidator _validator;
    private readonly IClock _clock;

    public DiskLyricsCache(
        string directory,
        CacheLifetimePolicy? lifetimePolicy = null,
        CacheEntryValidator? validator = null,
        IClock? clock = null)
    {
        _directory = directory;
        _lifetimePolicy = lifetimePolicy ?? new CacheLifetimePolicy();
        _validator = validator ?? new CacheEntryValidator();
        _clock = clock ?? SystemClock.Instance;
    }

    public async Task<LyricDocument?> ReadAsync(string sourceId, TrackMetadata track, CancellationToken cancellationToken)
    {
        var path = Path.Combine(_directory, CacheKeyBuilder.Build(sourceId, track) + ".json");
        if (!File.Exists(path))
            return null;

        try
        {
            await using var stream = File.OpenRead(path);
            var document = await JsonSerializer.DeserializeAsync<LyricDocument>(stream, cancellationToken: cancellationToken);
            if (!_validator.IsValid(track, document))
                return null;

            var age = _clock.UtcNow.UtcDateTime - File.GetLastWriteTimeUtc(path);
            if (age > _lifetimePolicy.GetLifetime(document!))
                return null;

            return document;
        }
        catch (JsonException)
        {
            return null;
        }
        catch (IOException)
        {
            return null;
        }
    }

    public async Task WriteAsync(string sourceId, TrackMetadata track, LyricDocument document, CancellationToken cancellationToken)
    {
        if (!_validator.IsValid(track, document))
            return;

        var path = Path.Combine(_directory, CacheKeyBuilder.Build(sourceId, track) + ".json");
        var tempPath = path + $".{Guid.NewGuid():N}.tmp";

        try
        {
            Directory.CreateDirectory(_directory);
            await using (var stream = File.Create(tempPath))
            {
                await JsonSerializer.SerializeAsync(stream, document, cancellationToken: cancellationToken);
            }

            File.Move(tempPath, path, overwrite: true);
        }
        catch (IOException)
        {
        }
        finally
        {
            if (File.Exists(tempPath))
            {
                try { File.Delete(tempPath); }
                catch (IOException) { }
            }
        }
    }
}
