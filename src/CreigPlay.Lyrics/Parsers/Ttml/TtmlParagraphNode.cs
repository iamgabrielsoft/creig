namespace CreigPlay.Lyrics.Parsers.Ttml;

public sealed record TtmlParagraphNode(
    TimeSpan Begin,
    TimeSpan End,
    string Text,
    IReadOnlyList<TtmlSpanNode> Spans,
    string? Translation = null);
