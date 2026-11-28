using CreigPlay.Lyrics.Parsers.Lrc;

namespace CreigPlay.Playback;

internal static class LrcParser
{
    private static readonly LrcDocumentParser Parser = new();

    public static bool IsCreditLine(string? text) =>
        LrcCreditFilter.IsCreditLine(text);

    public static IReadOnlyList<TimedLyric> Parse(string? lrc, bool stripCredits = false, TimeSpan? duration = null)
    {
        if (string.IsNullOrWhiteSpace(lrc))
            return Array.Empty<TimedLyric>();

        return LyricDocumentMapper.ToTimedLyrics(Parser.Parse(lrc, stripCredits, duration));
    }
}
