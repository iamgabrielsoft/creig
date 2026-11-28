using CreigPlay.Storage.Core.Paths;
using Xunit;

namespace CreigPlay.Storage.Tests;

public sealed class BackupPathResolverTests
{
    [Fact]
    public void CreateBackupPath_AppendsTimestampAndBackupExtension()
    {
        var ts = new DateTimeOffset(2026, 6, 1, 14, 30, 0, TimeSpan.Zero);
        var backup = BackupPathResolver.CreateBackupPath("/data/settings.json", ts);

        Assert.StartsWith("/data/settings.", backup, StringComparison.Ordinal);
        Assert.Contains("20260601143000", backup, StringComparison.Ordinal);
        Assert.EndsWith(".bak.json", backup, StringComparison.Ordinal);
    }
}
