namespace CreigPlay.Playback.Engine.Spotify.Polling;

public sealed class StaleSnapshotPolicy
{
    public TimeSpan MaxStaleAge { get; init; } = TimeSpan.FromSeconds(15);

    public bool IsStale(DateTimeOffset lastSuccessUtc, DateTimeOffset nowUtc) =>
        nowUtc - lastSuccessUtc > MaxStaleAge;
}
