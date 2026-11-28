using CreigPlay.Core.Abstractions;
using CreigPlay.Core.Models;

namespace CreigPlay.Lyrics.Parsers.Plain;

public sealed class PlainTextDocumentParser : ILyricParser
{
    public LyricFormat Format => LyricFormat.PlainText;

    public bool CanParse(string content) => !string.IsNullOrWhiteSpace(content);

    public LyricDocument Parse(string content, bool stripCredits = false, TimeSpan? duration = null)
    {
        var split = PlainLineSplitter.SplitNonEmpty(content);
        if (split.Length == 0)
            return LyricDocument.Empty;

        var lines = PlainTimingEstimator.DistributeAcrossDuration(split, duration ?? TimeSpan.Zero);
        return new LyricDocument(LyricFormat.PlainText, lines);
    }
}
