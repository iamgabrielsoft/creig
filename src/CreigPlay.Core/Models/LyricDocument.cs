namespace CreigPlay.Core.Models;

public sealed record LyricDocument(
    LyricFormat Format,
    IReadOnlyList<LyricLine> Lines,
    TimeSpan Offset = default)
{
    public static LyricDocument Empty { get; } = new(LyricFormat.Unknown, Array.Empty<LyricLine>());

    public bool IsEmpty => Lines.Count == 0;

    public bool HasTranslations => Lines.Any(line => line.HasTranslation);

    public LyricQuality Quality
    {
        get
        {
            if (Lines.Count == 0)
                return LyricQuality.None;
            if (Lines.Any(line => line.HasWords))
                return LyricQuality.WordSynced;
            if (Lines.All(line => line.IsPlainText))
                return LyricQuality.PlainText;
            if (Lines.All(line => line.IsEstimatedTiming))
                return LyricQuality.EstimatedLine;
            return LyricQuality.LineSynced;
        }
    }
}
