using System.Globalization;
using System.Text.RegularExpressions;
using CreigPlay.Core.Models;

namespace CreigPlay.Lyrics.Parsers.Krc;

public static class KrcLineParser
{
    private static readonly Regex LinePattern = new(
        @"^\[(?<start>\d+),(?<duration>\d+)\](?<body>.*)$",
        RegexOptions.Compiled | RegexOptions.CultureInvariant);

    private static readonly Regex WordPattern = new(
        @"<(?<offset>\d+),(?<duration>\d+),\d+>",
        RegexOptions.Compiled | RegexOptions.CultureInvariant);

    public static bool TryParse(
        string rawLine,
        TimeSpan offset,
        string? translation,
        out LyricLine line)
    {
        line = default!;
        var match = LinePattern.Match(rawLine);
        if (!match.Success)
            return false;

        if (!long.TryParse(match.Groups["start"].Value, NumberStyles.None, CultureInfo.InvariantCulture, out var startMs) ||
            !long.TryParse(match.Groups["duration"].Value, NumberStyles.None, CultureInfo.InvariantCulture, out var durationMs))
        {
            return false;
        }

        var body = match.Groups["body"].Value;
        var text = WordPattern.Replace(body, string.Empty).Trim();
        var lineStart = TimeSpan.FromMilliseconds(startMs) + offset;
        if (lineStart < TimeSpan.Zero)
            lineStart = TimeSpan.Zero;

        var words = ParseWords(body, text, lineStart);
        line = new LyricLine(lineStart, text)
        {
            End = lineStart + TimeSpan.FromMilliseconds(durationMs),
            Translation = string.IsNullOrWhiteSpace(translation) ? null : translation.Trim(),
            Words = words
        };
        return true;
    }

    private static IReadOnlyList<LyricWord> ParseWords(string body, string plainText, TimeSpan lineStart)
    {
        var matches = WordPattern.Matches(body);
        if (matches.Count == 0 || matches[0].Index > 0)
            return Array.Empty<LyricWord>();

        var words = new List<LyricWord>(matches.Count);
        var lastOffset = -1L;

        for (var i = 0; i < matches.Count; i++)
        {
            if (!long.TryParse(matches[i].Groups["offset"].Value, NumberStyles.None, CultureInfo.InvariantCulture, out var wordOffset) ||
                !long.TryParse(matches[i].Groups["duration"].Value, NumberStyles.None, CultureInfo.InvariantCulture, out var wordDuration))
            {
                return Array.Empty<LyricWord>();
            }

            if (wordOffset < lastOffset)
                return Array.Empty<LyricWord>();

            lastOffset = wordOffset;
            var endIndex = i + 1 < matches.Count ? matches[i + 1].Index : body.Length;
            var tokenText = body[(matches[i].Index + matches[i].Length)..endIndex];
            if (tokenText.Length == 0)
                continue;

            var start = lineStart + TimeSpan.FromMilliseconds(wordOffset);
            var end = start + TimeSpan.FromMilliseconds(wordDuration);
            words.Add(new LyricWord(start, end, tokenText));
        }

        return string.Concat(words.Select(w => w.Text)).Trim() == plainText
            ? words
            : Array.Empty<LyricWord>();
    }
}
