namespace CreigPlay.Core.Models;

public sealed record LyricOffsetEntry(string TrackKey, double OffsetSeconds)
{
    public const double MinOffsetSeconds = -5.0;
    public const double MaxOffsetSeconds = 5.0;

    public LyricOffsetEntry Clamp() =>
        this with { OffsetSeconds = Math.Clamp(OffsetSeconds, MinOffsetSeconds, MaxOffsetSeconds) };
}
