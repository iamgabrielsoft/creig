namespace CreigPlay.Playback.Engine.Spotify.Polling;

public sealed class PollingIntervalCalculator
{
    private readonly ExponentialBackoffPolicy _backoff;

    public PollingIntervalCalculator(ExponentialBackoffPolicy? backoff = null)
    {
        _backoff = backoff ?? new ExponentialBackoffPolicy();
    }

    public TimeSpan ActiveInterval { get; init; } = TimeSpan.FromSeconds(5);
    public TimeSpan IdleInterval { get; init; } = TimeSpan.FromSeconds(8);

    public TimeSpan NextDelay(bool isPlaying, int consecutiveFailures, TimeSpan? rateLimitRemaining = null)
    {
        if (rateLimitRemaining is { } remaining && remaining > TimeSpan.Zero)
            return remaining;

        if (consecutiveFailures > 0)
            return _backoff.ComputeDelay(consecutiveFailures);

        return isPlaying ? ActiveInterval : IdleInterval;
    }
}
