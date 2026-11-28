using CreigPlay.Core.Models;
using CreigPlay.Lyrics.Diagnostics;
using CreigPlay.Storage.Core.Serialization;
using Xunit;

namespace CreigPlay.Lyrics.UnitTests;

public sealed class DiagnosticFormatterAndRotatorTests
{
    [Fact]
    public void FormatReport_IncludesTrackAndWinnerSource()
    {
        var report = new DiagnosticReport(
            "Midnight Drive",
            "Neon Horizon",
            214,
            "lrclib",
            LyricQuality.LineSynced,
            95,
            100,
            [new ProviderAttemptResult("lrclib", "hit", 95, 30, 0)]);

        var formatted = DiagnosticFormatter.FormatReport(report, DateTimeOffset.UtcNow);
        Assert.Contains("Midnight Drive", formatted, StringComparison.Ordinal);
        Assert.Contains("lrclib", formatted, StringComparison.Ordinal);
    }

    [Fact]
    public void Rotator_RotatesWhenFileExceedsLimit()
    {
        var fs = new InMemoryFileSystem();
        fs.WriteAllText("/logs/diag.log", new string('a', 256));
        var rotator = new DiagnosticLogRotator(fs, maxBytes: 128);

        Assert.True(rotator.RotateIfNeeded("/logs/diag.log"));
        Assert.False(fs.FileExists("/logs/diag.log"));
    }
}
