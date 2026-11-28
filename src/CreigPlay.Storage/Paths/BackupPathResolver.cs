namespace CreigPlay.Storage.Core.Paths;

public static class BackupPathResolver
{
    public static string CreateBackupPath(string sourcePath, DateTimeOffset timestampUtc)
    {
        var directory = Path.GetDirectoryName(sourcePath) ?? ".";
        var name = Path.GetFileNameWithoutExtension(sourcePath);
        var ext = Path.GetExtension(sourcePath);
        return Path.Combine(directory, $"{name}.{timestampUtc:yyyyMMddHHmmss}.bak{ext}");
    }
}
