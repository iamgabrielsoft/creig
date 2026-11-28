namespace CreigPlay.Playback.Engine.Spotify.Auth;

public enum SpotifyAuthState
{
    Unauthenticated = 0,
    Authorizing = 1,
    Authenticated = 2,
    Refreshing = 3,
    Expired = 4
}
