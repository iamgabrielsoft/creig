namespace CreigPlay.Core.Models;

public sealed record LyricWord(TimeSpan Start, TimeSpan End, string Text)
{
    public TimeSpan Duration => End > Start ? End - Start : TimeSpan.Zero;

    public double ProgressAt(TimeSpan position)
    {
        if (End <= Start)
            return position >= Start ? 1.0 : 0.0;

        return Math.Clamp((position - Start).TotalSeconds / (End - Start).TotalSeconds, 0.0, 1.0);
    }
}
