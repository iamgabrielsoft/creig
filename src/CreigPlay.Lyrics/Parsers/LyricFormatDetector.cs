using CreigPlay.Core.Models;
using CreigPlay.Lyrics.Parsers.Krc;
using CreigPlay.Lyrics.Parsers.Lrc;
using CreigPlay.Lyrics.Parsers.Srt;
using CreigPlay.Lyrics.Parsers.Ttml;
using CreigPlay.Lyrics.Parsers.WebVtt;

namespace CreigPlay.Lyrics.Parsers;

public static class LyricFormatDetector
{
    private static readonly TtmlDocumentParser Ttml = new();
    private static readonly WebVttDocumentParser WebVtt = new();
    private static readonly SrtDocumentParser Srt = new();
    private static readonly KrcDocumentParser Krc = new();
    private static readonly LrcDocumentParser Lrc = new();

    public static LyricFormat Detect(string? content)
    {
        if (string.IsNullOrWhiteSpace(content))
            return LyricFormat.Unknown;
        if (Ttml.CanParse(content))
            return LyricFormat.Ttml;
        if (WebVtt.CanParse(content))
            return LyricFormat.WebVtt;
        if (Srt.CanParse(content))
            return LyricFormat.Srt;
        if (Krc.CanParse(content))
            return LyricFormat.Krc;
        if (Lrc.CanParse(content))
            return LrcTimestamp.MatchWordTimestamps(content).Count > 0 ? LyricFormat.EnhancedLrc : LyricFormat.Lrc;
        return LyricFormat.PlainText;
    }
}
