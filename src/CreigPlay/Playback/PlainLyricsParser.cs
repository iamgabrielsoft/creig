using CreigPlay.Lyrics.Parsers.Plain;

namespace CreigPlay.Playback;

internal static class PlainLyricsParser
{
    private static readonly PlainTextDocumentParser Parser = new();

    public static IReadOnlyList<TimedLyric> Parse(string? text, TimeSpan duration)
    {
        if (string.IsNullOrWhiteSpace(text))
            return Array.Empty<TimedLyric>();

        return LyricDocumentMapper.ToTimedLyrics(Parser.Parse(text, stripCredits: false, duration: duration));
    }
}
