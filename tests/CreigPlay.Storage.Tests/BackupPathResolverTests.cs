using CreigPlay.Storage.Core.Paths;
using Xunit;

namespace CreigPlay.Storage.Tests;

public sealed class BackupPathResolverTests
{
    [Fact]
    public void CreateBackupPath_AppendsTimestampAndBackupExtension()
    {
        var ts = new DateTimeOffset(2026, 6, 1, 14, 30, 0, TimeSpan.Zero);
        var sourcePath = Path.Combine("data", "settings.json");
        var backup = BackupPathResolver.CreateBackupPath(sourcePath, ts);

        Assert.StartsWith(Path.Combine("data", "settings."), backup, StringComparison.Ordinal);
        Assert.Contains("20260601143000", backup, StringComparison.Ordinal);
        Assert.EndsWith(".bak.json", backup, StringComparison.Ordinal);
    }
}
