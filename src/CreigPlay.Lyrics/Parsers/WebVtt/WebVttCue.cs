namespace CreigPlay.Lyrics.Parsers.WebVtt;

public sealed record WebVttCue(TimeSpan Start, TimeSpan End, string Text, string? Identifier = null);
