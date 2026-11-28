namespace CreigPlay.Playback.Engine.Spotify.Polling;

public sealed class ExponentialBackoffPolicy
{
    public TimeSpan InitialDelay { get; init; } = TimeSpan.FromSeconds(5);
    public TimeSpan MaxDelay { get; init; } = TimeSpan.FromSeconds(30);

    public TimeSpan ComputeDelay(int consecutiveFailures)
    {
        if (consecutiveFailures <= 1)
            return InitialDelay;

        var multiplier = Math.Pow(2, Math.Min(consecutiveFailures - 1, 10));
        var seconds = Math.Min(InitialDelay.TotalSeconds * multiplier, MaxDelay.TotalSeconds);
        return TimeSpan.FromSeconds(seconds);
    }
}
