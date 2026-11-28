using System.Text.RegularExpressions;
using CreigPlay.Core.Models;

namespace CreigPlay.Lyrics.Parsers.Lrc;

public static class LrcLineParser
{
    public static IEnumerable<LyricLine> ParseLine(string sourceLine, TimeSpan offset, bool stripCredits)
    {
        var matches = LrcTimestamp.MatchLineTimestamps(sourceLine);
        if (matches.Count == 0)
            yield break;

        var lastMatch = matches[^1];
        var rawText = sourceLine[(lastMatch.Index + lastMatch.Length)..].Trim();
        var text = LrcTimestamp.StripWordTimestamps(rawText);
        if (stripCredits && LrcCreditFilter.IsCreditLine(text))
            yield break;

        if (!LrcTimestamp.TryRead(matches[0], out var firstTime))
            yield break;

        foreach (Match match in matches)
        {
            if (!LrcTimestamp.TryRead(match, out var baseTime))
                continue;

            var start = baseTime + offset;
            var words = EnhancedLrcParser.ExtractWords(rawText, text, start, start - firstTime);
            yield return new LyricLine(start < TimeSpan.Zero ? TimeSpan.Zero : start, text)
            {
                Words = words
            };
        }
    }
}
