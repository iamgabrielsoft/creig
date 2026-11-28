namespace CreigPlay.Playback.Engine.Spotify.Polling;

public sealed record SpotifyPollState(
    int ConsecutiveFailures,
    DateTimeOffset? LastSuccessUtc,
    DateTimeOffset? LastAttemptUtc,
    bool IsOffline);
