using System.Text.Json;
using CreigPlay.Core.Abstractions;
using CreigPlay.Core.Models;

namespace CreigPlay.Playback.Engine.Spotify.Storage;

public sealed class JsonSessionRepository : ISessionRepository
{
    private readonly string _path;
    private readonly IFileSystem _fileSystem;

    public JsonSessionRepository(string path, IFileSystem fileSystem)
    {
        _path = path;
        _fileSystem = fileSystem;
    }

    public AuthTokenSnapshot? Load()
    {
        if (!_fileSystem.FileExists(_path))
            return null;

        try
        {
            var record = JsonSerializer.Deserialize<SpotifySessionRecord>(_fileSystem.ReadAllText(_path));
            if (record is null || string.IsNullOrWhiteSpace(record.AccessToken))
                return null;

            return new AuthTokenSnapshot(record.AccessToken, record.RefreshToken, record.ExpiresAtUtc, record.Scope);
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

    public void Save(AuthTokenSnapshot token)
    {
        var directory = Path.GetDirectoryName(_path);
        if (!string.IsNullOrEmpty(directory))
            _fileSystem.CreateDirectory(directory);

        var record = new SpotifySessionRecord(token.AccessToken, token.RefreshToken, token.ExpiresAtUtc, token.Scope);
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
