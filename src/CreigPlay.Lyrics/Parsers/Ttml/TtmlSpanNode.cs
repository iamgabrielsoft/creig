namespace CreigPlay.Lyrics.Parsers.Ttml;

public sealed record TtmlSpanNode(TimeSpan Begin, TimeSpan End, string Text, string? Role = null);
