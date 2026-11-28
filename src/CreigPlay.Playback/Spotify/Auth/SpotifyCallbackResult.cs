namespace CreigPlay.Playback.Engine.Spotify.Auth;

public sealed record SpotifyCallbackResult(
    bool Succeeded,
    string? Code,
    string? State,
    string? Error,
    bool StateMatches);
