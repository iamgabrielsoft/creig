namespace CreigPlay.Playback.Engine.Spotify.Auth;

public static class SpotifyEndpoints
{
    public const string AuthorizeUrl = "https://accounts.spotify.com/authorize";
    public const string TokenUrl = "https://accounts.spotify.com/api/token";
    public const string CurrentlyPlayingUrl = "https://api.spotify.com/v1/me/player/currently-playing";
    public const string PlayerBaseUrl = "https://api.spotify.com/v1/me/player";
    public const string DefaultRedirectUri = "http://127.0.0.1:8888/callback";
}
