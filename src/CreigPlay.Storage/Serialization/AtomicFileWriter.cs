using CreigPlay.Core.Abstractions;

namespace CreigPlay.Storage.Core.Serialization;

public sealed class AtomicFileWriter
{
    private readonly IFileSystem _fileSystem;

    public AtomicFileWriter(IFileSystem fileSystem)
    {
        _fileSystem = fileSystem;
    }

    public void WriteAllText(string destinationPath, string contents)
    {
        var directory = Path.GetDirectoryName(destinationPath);
        if (!string.IsNullOrEmpty(directory))
            _fileSystem.CreateDirectory(directory);

        var tempPath = $"{destinationPath}.{Guid.NewGuid():N}.tmp";
        try
        {
            _fileSystem.WriteAllText(tempPath, contents);
            _fileSystem.MoveFile(tempPath, destinationPath, overwrite: true);
        }
        finally
        {
            if (_fileSystem.FileExists(tempPath))
            {
                try { _fileSystem.DeleteFile(tempPath); }
                catch (IOException) { }
            }
        }
    }
}
