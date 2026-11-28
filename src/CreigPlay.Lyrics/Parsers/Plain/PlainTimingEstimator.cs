using CreigPlay.Core.Models;

namespace CreigPlay.Lyrics.Parsers.Plain;

public static class PlainTimingEstimator
{
    public static IReadOnlyList<LyricLine> DistributeAcrossDuration(IReadOnlyList<string> lines, TimeSpan duration)
    {
        if (lines.Count == 0)
            return Array.Empty<LyricLine>();

        if (lines.Count < 2 || duration <= TimeSpan.Zero)
            return [new LyricLine(TimeSpan.Zero, string.Join(Environment.NewLine, lines)) { IsPlainText = true }];

        var result = new LyricLine[lines.Count];
        for (var i = 0; i < lines.Count; i++)
        {
            var start = TimeSpan.FromTicks(duration.Ticks * i / lines.Count);
            var end = TimeSpan.FromTicks(duration.Ticks * (i + 1) / lines.Count);
            result[i] = new LyricLine(start, lines[i])
            {
                End = end,
                IsEstimatedTiming = true
            };
        }

        return result;
    }
}
