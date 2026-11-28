namespace CreigPlay.Playback.Engine.Spotify.Storage;

public sealed record SpotifySessionRecord(
    string AccessToken,
    string? RefreshToken,
    DateTimeOffset ExpiresAtUtc,
    string Scope);
