using System.Globalization;
using System.Text;
using CreigPlay.Core.Models;

namespace CreigPlay.Lyrics.Diagnostics;

public static class DiagnosticFormatter
{
    public static string FormatReport(DiagnosticReport report, DateTimeOffset timestamp)
    {
        var builder = new StringBuilder();
        builder.Append('[').Append(timestamp.ToString("HH:mm:ss.fff", CultureInfo.InvariantCulture)).Append("] ")
            .Append(report.Track).Append(" / ").Append(report.Artist)
            .Append(" (").Append(report.DurationSeconds.ToString("0", CultureInfo.InvariantCulture)).Append("s)  ->  ");

        if (report.WinnerSource is not null)
        {
            builder.Append(report.WinnerSource).Append(' ')
                .Append(report.WinnerQuality).Append(' ')
                .Append(report.WinnerMilliseconds.ToString(CultureInfo.InvariantCulture)).Append("ms");
        }
        else
        {
            builder.Append("NO LYRICS");
        }

        builder.AppendLine();
        foreach (var attempt in report.Attempts)
        {
            builder.Append("            ")
                .Append(attempt.SourceId.PadRight(14))
                .Append(attempt.Outcome.PadRight(16))
                .Append(attempt.ElapsedMilliseconds.ToString(CultureInfo.InvariantCulture).PadLeft(6))
                .Append("ms");
            if (attempt.LineCount > 0)
            {
                builder.Append("  ").Append(attempt.LineCount).Append(" lines");
                if (attempt.WordLineCount > 0)
                    builder.Append(" / ").Append(attempt.WordLineCount).Append(" worded");
            }

            if (attempt.SourceId == report.WinnerSource)
                builder.Append("   <- WINNER");

            builder.AppendLine();
        }

        return builder.ToString();
    }
}
