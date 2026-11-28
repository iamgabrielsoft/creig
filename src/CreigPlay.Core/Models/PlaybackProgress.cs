namespace CreigPlay.Core.Models;

public sealed record PlaybackProgress(
    TimeSpan Position,
    TimeSpan Duration,
    bool IsPlaying,
    DateTimeOffset SampledAt)
{
    public double Ratio => Duration > TimeSpan.Zero
        ? Math.Clamp(Position.TotalSeconds / Duration.TotalSeconds, 0.0, 1.0)
        : 0.0;
}
