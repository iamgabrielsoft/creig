using CreigPlay.Core.Abstractions;

namespace CreigPlay.Lyrics.Diagnostics;

public sealed class DiagnosticLogRotator
{
    private readonly IFileSystem _fileSystem;
    private readonly long _maxBytes;

    public DiagnosticLogRotator(IFileSystem fileSystem, long maxBytes = 2 * 1024 * 1024)
    {
        _fileSystem = fileSystem;
        _maxBytes = maxBytes;
    }

    public bool RotateIfNeeded(string logPath)
    {
        if (!_fileSystem.FileExists(logPath))
            return false;

        if (_fileSystem.GetFileLength(logPath) <= _maxBytes)
            return false;

        _fileSystem.MoveFile(logPath, logPath + ".1", overwrite: true);
        return true;
    }
}
