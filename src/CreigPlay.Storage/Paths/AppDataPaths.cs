namespace CreigPlay.Storage.Core.Paths;

public sealed class AppDataPaths
{
    public const string DefaultFolderName = "CreigPlay";

    public AppDataPaths(string? rootDirectory = null)
    {
        RootDirectory = rootDirectory ?? Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            DefaultFolderName);
    }

    public string RootDirectory { get; }
    public string SettingsFile => Path.Combine(RootDirectory, "settings.json");
    public string SpotifySessionFile => Path.Combine(RootDirectory, "spotify-session.json");
    public string SpotifyRateLimitFile => Path.Combine(RootDirectory, "spotify-rate-limit.json");
    public string LyricsCacheDirectory => Path.Combine(RootDirectory, "lyrics");
    public string DiagnosticsLogFile => Path.Combine(RootDirectory, "lyrics-debug.log");
}
