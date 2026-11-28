using CreigPlay.Core.Abstractions;
using CreigPlay.Core.Models;

namespace CreigPlay.Lyrics.Parsers.WebVtt;

public sealed class WebVttDocumentParser : ILyricParser
{
    public LyricFormat Format => LyricFormat.WebVtt;

    public bool CanParse(string content) =>
        !string.IsNullOrWhiteSpace(content) && content.TrimStart().StartsWith("WEBVTT", StringComparison.OrdinalIgnoreCase);

    public LyricDocument Parse(string content, bool stripCredits = false, TimeSpan? duration = null)
    {
        if (string.IsNullOrWhiteSpace(content))
            return LyricDocument.Empty;

        var blocks = content.Split(["\r\n\r\n", "\n\n"], StringSplitOptions.RemoveEmptyEntries);
        var lines = new List<LyricLine>();

        foreach (var block in blocks)
        {
            var rows = block.Split(["\r\n", "\n", "\r"], StringSplitOptions.RemoveEmptyEntries);
            for (var i = 0; i < rows.Length; i++)
            {
                if (!WebVttTimestampParser.TryParseRange(rows[i], out var start, out var end))
                    continue;

                var text = string.Join(" ", rows.Skip(i + 1).Select(r => r.Trim()).Where(r => r.Length > 0));
                if (text.Length > 0)
                    lines.Add(new LyricLine(start, text) { End = end });
                break;
            }
        }

        return new LyricDocument(LyricFormat.WebVtt, lines.OrderBy(l => l.Start).ToArray());
    }
}
