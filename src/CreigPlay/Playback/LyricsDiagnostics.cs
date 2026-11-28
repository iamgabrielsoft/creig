using System.Globalization;
using System.IO;
using System.Text;
using CreigPlay.Lyrics.Diagnostics;
using CreigPlay.Storage.Core.Paths;
using CreigPlay.Storage.Core.Serialization;

namespace CreigPlay.Playback;

internal static class LyricsDiagnostics
{
    internal const string EnvironmentVariable = "CREIGPLAY_LYRICS_DEBUG";

    private const string FileName = "lyrics-debug.log";
    private const string MarkerFileName = "lyrics-debug.on";
    private const long MaxBytes = 2 * 1024 * 1024;

    private const long CacheHitMilliseconds = 15;

    private static readonly object Gate = new();
    private static readonly DiagnosticLogRotator Rotator = new(PhysicalFileSystem.Instance, MaxBytes);
    private static string? _logPathOverride;

    internal static string? LogPathOverride
    {
        get => _logPathOverride;
        set => _logPathOverride = value;
    }

    private static string AppDataDirectory => new AppDataPaths().RootDirectory;

    internal static string LogPath => _logPathOverride ?? Path.Combine(AppDataDirectory, FileName);

    internal static string MarkerPath => _logPathOverride is null
        ? Path.Combine(AppDataDirectory, MarkerFileName)
        : Path.Combine(Path.GetDirectoryName(_logPathOverride) ?? ".", MarkerFileName);

    internal static bool IsEnabled => EnabledBy is not null;

    internal static string? EnabledBy
    {
        get
        {
            var value = Environment.GetEnvironmentVariable(EnvironmentVariable);
            if (value is not null &&
                (value.Equals("1", StringComparison.OrdinalIgnoreCase) ||
                 value.Equals("true", StringComparison.OrdinalIgnoreCase) ||
                 value.Equals("yes", StringComparison.OrdinalIgnoreCase) ||
                 value.Equals("on", StringComparison.OrdinalIgnoreCase)))
            {
                return $"env {EnvironmentVariable}={value}";
            }

            try
            {
                if (File.Exists(MarkerPath))
                    return $"marker file {MarkerPath}";
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.WriteLine($"Lyrics diagnostics marker check failed: {ex.GetType().Name}.");
            }

            return null;
        }
    }

    internal static void AnnounceStartup()
    {
        var reason = EnabledBy;
        if (reason is null)
            return;

        var version = typeof(LyricsDiagnostics).Assembly.GetName().Version?.ToString() ?? "?";
        WriteRaw(
            "# Startup " + DateTimeOffset.Now.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture) +
            "  v" + version +
            "  enabled by: " + reason + Environment.NewLine +
            "# No fetch entries will appear until a track plays — that is normal." + Environment.NewLine +
            Environment.NewLine);
    }

    internal static void Write(LyricsFetchReport report)
    {
        if (!IsEnabled)
            return;

        WriteRaw(Format(report));
    }

    private static void WriteRaw(string text)
    {
        try
        {
            lock (Gate)
            {
                var path = LogPath;
                var directory = Path.GetDirectoryName(path);
                if (!string.IsNullOrEmpty(directory))
                    Directory.CreateDirectory(directory);

                var rotated = Rotator.RotateIfNeeded(path);
                var isNew = rotated || !File.Exists(path);

                var encoding = new UTF8Encoding(encoderShouldEmitUTF8Identifier: isNew);
                if (isNew)
                    File.AppendAllText(path, Header(), encoding);
                File.AppendAllText(path, text, encoding);
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Trace.WriteLine($"Lyrics diagnostics failed: {ex.GetType().Name}.");
        }
    }

    private static string Format(LyricsFetchReport report)
    {
        var builder = new StringBuilder();
        var stamp = DateTimeOffset.Now.ToString("HH:mm:ss.fff", CultureInfo.InvariantCulture);

        builder.Append('[').Append(stamp).Append("] ")
               .Append(report.Track).Append(" / ").Append(report.Artist)
               .Append(" (").Append(report.DurationSeconds.ToString("0", CultureInfo.InvariantCulture)).Append("s)")
               .Append("  ->  ");

        if (report.Winner is { } winner)
        {
            builder.Append(winner).Append(' ').Append(QualityName(report.WinnerQuality))
                   .Append(' ').Append(report.WinnerMilliseconds.ToString(CultureInfo.InvariantCulture)).Append("ms");
        }
        else
        {
            builder.Append("NO LYRICS");
        }

        if (report.TotalMilliseconds > report.WinnerMilliseconds + 50)
        {
            builder.Append("  (total ")
                   .Append(report.TotalMilliseconds.ToString(CultureInfo.InvariantCulture))
                   .Append("ms)");
        }

        builder.AppendLine();

        foreach (var attempt in report.Attempts)
        {
            builder.Append("            ")
                   .Append(attempt.Source.ToString().PadRight(13))
                   .Append(attempt.Outcome.PadRight(15));

            builder.Append(MadeRequest(attempt.Outcome)
                ? attempt.Milliseconds.ToString(CultureInfo.InvariantCulture).PadLeft(6) + "ms"
                : "      --");

            if (attempt.Lines > 0)
            {
                builder.Append("  ").Append(attempt.Lines).Append(" lines");
                if (attempt.WordLines > 0)
                    builder.Append(" / ").Append(attempt.WordLines).Append(" worded");
            }

            if (attempt.Outcome == LyricsOutcome.Hit && attempt.Milliseconds <= CacheHitMilliseconds)
                builder.Append("   (cache?)");

            if (attempt.Source == report.Winner)
                builder.Append("   <- WINNER");

            builder.AppendLine();
        }

        return builder.ToString();
    }

    private static string Header() =>
        "# CreigPlay lyrics fetch diagnostics log" + Environment.NewLine +
        "# Enable via env " + EnvironmentVariable + "=1 or by creating " + MarkerFileName + " in this directory." + Environment.NewLine +
        "# Deleting this file does not affect the application." + Environment.NewLine +
        "# One block per song: first line is the result (winning source), followed by each source attempt." + Environment.NewLine +
        "# Tail live: Get-Content -Wait -Tail 40 \"$env:LocalAppData\\CreigPlay\\" + FileName + "\"" + Environment.NewLine +
        Environment.NewLine;

    private static string QualityName(int quality) => quality switch
    {
        >= 3 => "word",
        2 => "line",
        1 => "estimated-line",
        _ => "plain"
    };

    private static bool MadeRequest(string outcome) =>
        outcome is LyricsOutcome.Hit or LyricsOutcome.NotFound or LyricsOutcome.Timeout
            or LyricsOutcome.WrongLanguage ||
        outcome.StartsWith("error:", StringComparison.Ordinal);
}

internal sealed record LyricsAttempt(
    LyricsSource Source,
    string Outcome,
    long Milliseconds,
    int Lines,
    int WordLines);

internal sealed record LyricsFetchReport(
    string Track,
    string Artist,
    double DurationSeconds,
    LyricsSource? Winner,
    int WinnerQuality,
    long WinnerMilliseconds,
    long TotalMilliseconds,
    IReadOnlyList<LyricsAttempt> Attempts);

internal static class LyricsOutcome
{
    internal const string Hit = "hit";

    internal const string NotFound = "not-found";

    internal const string Timeout = "timeout";

    internal const string WrongLanguage = "wrong-language";

    internal const string Cancelled = "cancelled";

    internal const string Cooling = "cooling";

    internal const string Remembered = "remembered-miss";

    internal const string Abandoned = "abandoned";

    internal static string Error(string typeName) => "error:" + typeName;
}
