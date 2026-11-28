namespace CreigPlay.Core.Models;

public sealed record DiagnosticReport(
    string Track,
    string Artist,
    double DurationSeconds,
    string? WinnerSource,
    LyricQuality WinnerQuality,
    long WinnerMilliseconds,
    long TotalMilliseconds,
    IReadOnlyList<ProviderAttemptResult> Attempts);
