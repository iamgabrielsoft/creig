namespace CreigPlay.Core.Models;

public sealed record LyricLine(TimeSpan Start, string Text)
{
    public TimeSpan? End { get; init; }
    public bool IsPlainText { get; init; }
    public bool IsEstimatedTiming { get; init; }
    public string? Translation { get; init; }
    public IReadOnlyList<LyricWord> Words { get; init; } = Array.Empty<LyricWord>();

    public bool HasWords => Words.Count > 0;
    public bool HasTranslation => !string.IsNullOrWhiteSpace(Translation);
}
