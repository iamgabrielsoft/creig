using System.Collections.Concurrent;
using System.Text;
using CreigPlay.Core.Abstractions;

namespace CreigPlay.Storage.Core.Serialization;

public sealed class InMemoryFileSystem : IFileSystem
{
    private readonly ConcurrentDictionary<string, (string Content, DateTime LastWriteUtc)> _files = new(StringComparer.OrdinalIgnoreCase);

    public bool FileExists(string path) => _files.ContainsKey(path);

    public string ReadAllText(string path)
    {
        if (!_files.TryGetValue(path, out var entry))
            throw new FileNotFoundException("File not found.", path);
        return entry.Content;
    }

    public void WriteAllText(string path, string contents) =>
        _files[path] = (contents, DateTime.UtcNow);

    public void MoveFile(string sourcePath, string destinationPath, bool overwrite)
    {
        if (!_files.TryRemove(sourcePath, out var entry))
            throw new FileNotFoundException("File not found.", sourcePath);

        if (!overwrite && _files.ContainsKey(destinationPath))
            throw new IOException($"Destination already exists: {destinationPath}");

        _files[destinationPath] = entry;
    }

    public void DeleteFile(string path) => _files.TryRemove(path, out _);

    public void CreateDirectory(string path)
    {
    }

    public long GetFileLength(string path) =>
        _files.TryGetValue(path, out var entry) ? Encoding.UTF8.GetByteCount(entry.Content) : 0;

    public DateTime GetLastWriteTimeUtc(string path) =>
        _files.TryGetValue(path, out var entry) ? entry.LastWriteUtc : DateTime.MinValue;
}
