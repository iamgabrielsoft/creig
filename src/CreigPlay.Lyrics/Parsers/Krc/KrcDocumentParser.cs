using System.Text.RegularExpressions;
using CreigPlay.Core.Abstractions;
using CreigPlay.Core.Models;
using CreigPlay.Lyrics.Parsers.Lrc;

namespace CreigPlay.Lyrics.Parsers.Krc;

public sealed class KrcDocumentParser : ILyricParser
{
    private static readonly Regex ProbePattern = new(
        @"^\[\d+,\d+\]",
        RegexOptions.Compiled | RegexOptions.Multiline | RegexOptions.CultureInvariant);

    public LyricFormat Format => LyricFormat.Krc;

    public bool CanParse(string content) =>
        !string.IsNullOrWhiteSpace(content) && ProbePattern.IsMatch(content);

    public LyricDocument Parse(string content, bool stripCredits = false, TimeSpan? duration = null)
    {
        if (string.IsNullOrWhiteSpace(content))
            return LyricDocument.Empty;

        var rawLines = content.Split(["\r\n", "\n", "\r"], StringSplitOptions.None);
        var offset = LrcOffsetTag.Parse(rawLines);
        var translations = KrcLanguageTag.ExtractTranslations(rawLines);

        var lines = new List<LyricLine>();
        var timedIndex = 0;

        foreach (var rawLine in rawLines)
        {
            var translation = timedIndex < translations.Count ? translations[timedIndex] : null;
            if (!KrcLineParser.TryParse(rawLine, offset, translation, out var parsed))
                continue;

            timedIndex++;
            if (stripCredits && LrcCreditFilter.IsCreditLine(parsed.Text))
                continue;

            lines.Add(parsed);
        }

        var sorted = lines.OrderBy(l => l.Start).ToArray();
        for (var i = 0; i < sorted.Length; i++)
        {
            var boundary = i + 1 < sorted.Length ? sorted[i + 1].Start : duration;
            if (boundary is { } limit && sorted[i].Words.Any(w => w.End > limit))
                sorted[i] = sorted[i] with { Words = Array.Empty<LyricWord>() };
        }

        return new LyricDocument(LyricFormat.Krc, sorted, offset);
    }
}
