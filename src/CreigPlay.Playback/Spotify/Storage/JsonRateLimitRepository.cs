using System.Text.Json;
using CreigPlay.Core.Abstractions;
using CreigPlay.Core.Models;

namespace CreigPlay.Playback.Engine.Spotify.Storage;

public sealed class JsonRateLimitRepository : IRateLimitRepository
{
    private readonly string _path;
    private readonly IFileSystem _fileSystem;

    public JsonRateLimitRepository(string path, IFileSystem fileSystem)
    {
        _path = path;
        _fileSystem = fileSystem;
    }

    public RateLimitWindow? Load()
    {
        if (!_fileSystem.FileExists(_path))
            return null;

        try
        {
            var record = JsonSerializer.Deserialize<SpotifyRateLimitRecord>(_fileSystem.ReadAllText(_path));
            return record is null ? null : new RateLimitWindow(record.RetryAfterUtc, record.Reason);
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

    public void Save(RateLimitWindow window)
    {
        var directory = Path.GetDirectoryName(_path);
        if (!string.IsNullOrEmpty(directory))
            _fileSystem.CreateDirectory(directory);

        var record = new SpotifyRateLimitRecord(window.RetryAfterUtc, window.Reason);
        var tempPath = _path + ".tmp";
        _fileSystem.WriteAllText(tempPath, JsonSerializer.Serialize(record));
        _fileSystem.MoveFile(tempPath, _path, overwrite: true);
    }

    public void Clear()
    {
        if (_fileSystem.FileExists(_path))
            _fileSystem.DeleteFile(_path);
    }
}
