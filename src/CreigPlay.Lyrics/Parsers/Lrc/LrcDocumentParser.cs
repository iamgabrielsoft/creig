using CreigPlay.Core.Abstractions;
using CreigPlay.Core.Models;

namespace CreigPlay.Lyrics.Parsers.Lrc;

public sealed class LrcDocumentParser : ILyricParser
{
    public LyricFormat Format => LyricFormat.Lrc;

    public bool CanParse(string content) =>
        !string.IsNullOrWhiteSpace(content) && LrcTimestamp.MatchLineTimestamps(content).Count > 0;

    public LyricDocument Parse(string content, bool stripCredits = false, TimeSpan? duration = null)
    {
        if (string.IsNullOrWhiteSpace(content))
            return LyricDocument.Empty;

        var rawLines = content.Split(["\r\n", "\n", "\r"], StringSplitOptions.None);
        var offset = LrcOffsetTag.Parse(rawLines);
        var parsed = new List<LyricLine>();

        foreach (var rawLine in rawLines)
            parsed.AddRange(LrcLineParser.ParseLine(rawLine, offset, stripCredits));

        var sorted = parsed
            .DistinctBy(line => (line.Start, line.Text))
            .OrderBy(line => line.Start)
            .ToArray();

        for (var i = 0; i < sorted.Length; i++)
        {
            var line = sorted[i];
            var boundary = i + 1 < sorted.Length ? sorted[i + 1].Start : duration;
            var words = line.Words.ToArray();

            if (words.Length > 0 && words[^1].End == words[^1].Start)
            {
                if (boundary is not { } end || end <= words[^1].Start)
                    words = Array.Empty<LyricWord>();
                else
                    words[^1] = words[^1] with { End = end };
            }

            if (boundary is { } limit && words.Any(w => w.End > limit))
                words = Array.Empty<LyricWord>();

            sorted[i] = line with { End = boundary, Words = words };
        }

        var format = sorted.Any(line => line.HasWords) ? LyricFormat.EnhancedLrc : LyricFormat.Lrc;
        return new LyricDocument(format, sorted, offset);
    }
}
