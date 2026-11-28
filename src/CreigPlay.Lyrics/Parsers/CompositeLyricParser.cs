using CreigPlay.Core.Abstractions;
using CreigPlay.Core.Models;
using CreigPlay.Lyrics.Parsers.Krc;
using CreigPlay.Lyrics.Parsers.Lrc;
using CreigPlay.Lyrics.Parsers.Plain;
using CreigPlay.Lyrics.Parsers.Srt;
using CreigPlay.Lyrics.Parsers.Ttml;
using CreigPlay.Lyrics.Parsers.WebVtt;

namespace CreigPlay.Lyrics.Parsers;

public sealed class CompositeLyricParser
{
    private readonly IReadOnlyList<ILyricParser> _parsers;

    public CompositeLyricParser(IEnumerable<ILyricParser>? parsers = null)
    {
        _parsers = parsers?.ToArray() ??
        [
            new TtmlDocumentParser(),
            new WebVttDocumentParser(),
            new SrtDocumentParser(),
            new KrcDocumentParser(),
            new LrcDocumentParser(),
            new PlainTextDocumentParser()
        ];
    }

    public LyricDocument Parse(string? content, bool stripCredits = false, TimeSpan? duration = null)
    {
        if (string.IsNullOrWhiteSpace(content))
            return LyricDocument.Empty;

        foreach (var parser in _parsers)
        {
            if (parser.CanParse(content))
                return parser.Parse(content, stripCredits, duration);
        }

        return LyricDocument.Empty;
    }
}
