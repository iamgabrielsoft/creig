namespace CreigPlay.Core.Exceptions;

public sealed class StorageCorruptionException : CreigPlayException
{
    public StorageCorruptionException(string filePath, string message, Exception? innerException = null)
        : base(message, innerException!)
    {
        FilePath = filePath;
    }

    public string FilePath { get; }
}
