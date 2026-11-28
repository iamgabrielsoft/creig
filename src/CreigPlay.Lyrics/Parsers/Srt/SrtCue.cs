namespace CreigPlay.Lyrics.Parsers.Srt;

public sealed record SrtCue(int Sequence, TimeSpan Start, TimeSpan End, string Text);
