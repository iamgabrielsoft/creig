namespace CreigPlay.Lyrics.Parsers.Krc;

public sealed record KrcHeader(TimeSpan Offset, IReadOnlyList<string?> Translations);
