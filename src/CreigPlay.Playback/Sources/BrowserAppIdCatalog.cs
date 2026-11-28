namespace CreigPlay.Playback.Engine.Sources;

public static class BrowserAppIdCatalog
{
    public static IReadOnlyList<string> SupportedPrefixes { get; } =
    [
        "chrome",
        "msedge",
        "firefox",
        "brave",
        "opera",
        "vivaldi",
        "youtubemusic",
        "music.youtube.com"
    ];

    public static bool IsSupportedBrowser(string? appUserModelId)
    {
        if (string.IsNullOrWhiteSpace(appUserModelId))
            return false;

        foreach (var prefix in SupportedPrefixes)
        {
            if (appUserModelId.Contains(prefix, StringComparison.OrdinalIgnoreCase))
                return true;
        }

        return false;
    }
}
