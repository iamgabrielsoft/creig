namespace CreigPlay.Playback.Engine.Spotify.Auth;

public static class SpotifyScopes
{
    public const string ReadCurrentlyPlaying = "user-read-currently-playing";
    public const string ReadPlaybackState = "user-read-playback-state";
    public const string ModifyPlaybackState = "user-modify-playback-state";

    public static string DefaultScopeString { get; } =
        string.Join(' ', ReadCurrentlyPlaying, ReadPlaybackState, ModifyPlaybackState);
}
