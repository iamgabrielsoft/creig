using CreigPlay.Core.Models;
using Xunit;

namespace CreigPlay.Core.Tests;

public sealed class DiagnosticModelTests
{
    [Fact]
    public void DiagnosticReport_HoldsProviderAttempts()
    {
        var now = DateTimeOffset.UtcNow;
        var attempts = new[]
        {
            new ProviderAttemptResult("lrclib", "hit", 120, 40, 0)
        };
        var report = new DiagnosticReport("Song", "Artist", 200, "lrclib", LyricQuality.LineSynced, 120, 125, attempts);
        var entry = new DiagnosticEntry(now, DiagnosticSeverity.Information, "Lyrics", "Resolved");

        Assert.Single(report.Attempts);
        Assert.Equal("lrclib", report.WinnerSource);
        Assert.Equal(DiagnosticSeverity.Information, entry.Severity);
    }
}
