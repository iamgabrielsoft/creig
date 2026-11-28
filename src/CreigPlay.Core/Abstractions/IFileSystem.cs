namespace CreigPlay.Core.Abstractions;

public interface IFileSystem
{
    bool FileExists(string path);
    string ReadAllText(string path);
    void WriteAllText(string path, string contents);
    void MoveFile(string sourcePath, string destinationPath, bool overwrite);
    void DeleteFile(string path);
    void CreateDirectory(string path);
    long GetFileLength(string path);
    DateTime GetLastWriteTimeUtc(string path);
}
