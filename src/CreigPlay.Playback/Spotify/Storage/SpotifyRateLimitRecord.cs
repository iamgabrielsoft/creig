namespace CreigPlay.Playback.Engine.Spotify.Storage;

public sealed record SpotifyRateLimitRecord(DateTimeOffset RetryAfterUtc, string? Reason);
