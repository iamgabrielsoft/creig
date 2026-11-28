using CreigPlay.Core.Models;

namespace CreigPlay.Lyrics.Parsers.Lrc;

public static class EnhancedLrcParser
{
    public static IReadOnlyList<LyricWord> ExtractWords(string rawText, string plainText, TimeSpan lineStart, TimeSpan shift)
    {
        var matches = LrcTimestamp.MatchWordTimestamps(rawText);
        if (matches.Count == 0 || matches[0].Index > 0)
            return Array.Empty<LyricWord>();

        var words = new List<LyricWord>(matches.Count);
        for (var i = 0; i < matches.Count; i++)
        {
            if (!LrcTimestamp.TryRead(matches[i], out var rawStart))
                return Array.Empty<LyricWord>();

            var start = rawStart + shift;
            var end = start;
            if (i + 1 < matches.Count)
            {
                if (!LrcTimestamp.TryRead(matches[i + 1], out var rawNext))
                    return Array.Empty<LyricWord>();
                end = rawNext + shift;
            }

            var endIndex = i + 1 < matches.Count ? matches[i + 1].Index : rawText.Length;
            var tokenText = rawText[(matches[i].Index + matches[i].Length)..endIndex];
            if (tokenText.Length > 0)
                words.Add(new LyricWord(start, end, tokenText));
        }

        if (words.Any(w => w.Start < lineStart || w.End < w.Start))
            return Array.Empty<LyricWord>();

        if (string.Concat(words.Select(w => w.Text)) != plainText)
            return Array.Empty<LyricWord>();

        for (var i = 1; i < words.Count; i++)
        {
            if (words[i - 1].Start >= words[i].Start)
                return Array.Empty<LyricWord>();
        }

        return words;
    }
}
