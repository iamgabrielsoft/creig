using System.Text.Json;
using CreigPlay.Core.Abstractions;

namespace CreigPlay.Storage.Core.Serialization;

public sealed class SafeFileReader
{
    private readonly IFileSystem _fileSystem;

    public SafeFileReader(IFileSystem fileSystem)
    {
        _fileSystem = fileSystem;
    }

    public T? ReadJson<T>(string path) where T : class
    {
        if (!_fileSystem.FileExists(path))
            return null;

        try
        {
            var json = _fileSystem.ReadAllText(path);
            return JsonSerializer.Deserialize<T>(json, StorageJsonOptions.Default);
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
}
