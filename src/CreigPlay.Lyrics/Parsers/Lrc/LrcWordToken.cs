namespace CreigPlay.Lyrics.Parsers.Lrc;

public sealed record LrcWordToken(TimeSpan Start, TimeSpan End, string Text);
