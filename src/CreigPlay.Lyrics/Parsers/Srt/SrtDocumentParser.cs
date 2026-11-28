using CreigPlay.Core.Abstractions;
using CreigPlay.Core.Models;

namespace CreigPlay.Lyrics.Parsers.Srt;

public sealed class SrtDocumentParser : ILyricParser
{
    public LyricFormat Format => LyricFormat.Srt;

    public bool CanParse(string content) =>
        !string.IsNullOrWhiteSpace(content) && content.Contains("-->", StringComparison.Ordinal) && content.Contains(',', StringComparison.Ordinal);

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
                if (!SrtTimestampParser.TryParseRange(rows[i], out var start, out var end))
                    continue;

                var text = string.Join(" ", rows.Skip(i + 1).Select(r => r.Trim()).Where(r => r.Length > 0));
                if (text.Length > 0)
                    lines.Add(new LyricLine(start, text) { End = end });
                break;
            }
        }

        return new LyricDocument(LyricFormat.Srt, lines.OrderBy(l => l.Start).ToArray());
    }
}
