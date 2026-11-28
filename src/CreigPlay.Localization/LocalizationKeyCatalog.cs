namespace CreigPlay.Localization;

public static class LocalizationKeyCatalog
{
    public const string AppTitle = "App_Title";
    public const string AppAlreadyRunningMessage = "App_AlreadyRunning_Message";
    public const string TrayShowLyrics = "Tray_ShowLyrics";
    public const string TrayOpenSettings = "Tray_OpenSettings";
    public const string TrayUnlockLyrics = "Tray_UnlockLyrics";
    public const string TrayRefreshLyrics = "Tray_RefreshLyrics";
    public const string TrayReauthorizeSpotify = "Tray_ReauthorizeSpotify";
    public const string TrayExit = "Tray_Exit";
    public const string LanguageLabel = "Language_Label";
    public const string LanguageSystem = "Language_System";
    public const string ControlsTitle = "Controls_Title";
    public const string ControlsPrevious = "Controls_Previous";
    public const string ControlsPlayPause = "Controls_PlayPause";
    public const string ControlsNext = "Controls_Next";
    public const string ControlsRefreshLyrics = "Controls_RefreshLyrics";
    public const string ControlsSettings = "Controls_Settings";
    public const string ControlsLockToggle = "Controls_LockToggle";
    public const string ControlsHide = "Controls_Hide";
    public const string ControlsPlaybackSource = "Controls_PlaybackSource";
    public const string ControlsClientId = "Controls_ClientId";
    public const string ControlsFontSize = "Controls_FontSize";
    public const string ControlsLyricWidth = "Controls_LyricWidth";
    public const string ControlsScreenPosition = "Controls_ScreenPosition";
    public const string ControlsFont = "Controls_Font";
    public const string ControlsOpacity = "Controls_Opacity";
    public const string ControlsTextColor = "Controls_TextColor";
    public const string ControlsLyricOffset = "Controls_LyricOffset";
    public const string ControlsLyricSources = "Controls_LyricSources";
    public const string ControlsShowNextLine = "Controls_ShowNextLine";
    public const string ControlsShowTranslation = "Controls_ShowTranslation";
    public const string ControlsGlow = "Controls_Glow";
    public const string ControlsAlwaysOnTop = "Controls_AlwaysOnTop";
    public const string ControlsAuthorize = "Controls_Authorize";
    public const string PlacementCustom = "Placement_Custom";
    public const string PlacementTop = "Placement_Top";
    public const string PlacementCenter = "Placement_Center";
    public const string PlacementBottom = "Placement_Bottom";
    public const string PlacementTopLeft = "Placement_TopLeft";
    public const string PlacementTopRight = "Placement_TopRight";
    public const string PlacementBottomLeft = "Placement_BottomLeft";
    public const string PlacementBottomRight = "Placement_BottomRight";
    public const string OverlayConnecting = "Overlay_Connecting";
    public const string OverlayNoLyricsHint = "Overlay_NoLyrics_Hint";
    public const string OverlayUnsyncedScroll = "Overlay_UnsyncedScroll";
    public const string LyricsMatching = "Lyrics_Matching";
    public const string LyricsNotFoundRetrying = "Lyrics_NotFound_Retrying";
    public const string LyricsRefreshing = "Lyrics_Refreshing";
    public const string SpotifyNeedsAuth = "Spotify_NeedsAuth";
    public const string SpotifyConnecting = "Spotify_Connecting";
    public const string ThemeLabel = "Theme_Label";
    public const string HotkeysLabel = "Hotkeys_Label";
    public const string DiagnosticsLabel = "Diagnostics_Label";

    public static IReadOnlyList<string> RequiredKeys { get; } =
    [
        AppTitle,
        AppAlreadyRunningMessage,
        TrayShowLyrics,
        TrayOpenSettings,
        TrayUnlockLyrics,
        TrayRefreshLyrics,
        TrayReauthorizeSpotify,
        TrayExit,
        LanguageLabel,
        LanguageSystem,
        ControlsTitle,
        ControlsPrevious,
        ControlsPlayPause,
        ControlsNext,
        ControlsRefreshLyrics,
        ControlsSettings,
        ControlsLockToggle,
        ControlsHide,
        ControlsPlaybackSource,
        ControlsClientId,
        ControlsFontSize,
        ControlsLyricWidth,
        ControlsScreenPosition,
        ControlsFont,
        ControlsOpacity,
        ControlsTextColor,
        ControlsLyricOffset,
        ControlsLyricSources,
        ControlsShowNextLine,
        ControlsShowTranslation,
        ControlsGlow,
        ControlsAlwaysOnTop,
        ControlsAuthorize,
        PlacementCustom,
        PlacementTop,
        PlacementCenter,
        PlacementBottom,
        PlacementTopLeft,
        PlacementTopRight,
        PlacementBottomLeft,
        PlacementBottomRight,
        OverlayConnecting,
        OverlayNoLyricsHint,
        OverlayUnsyncedScroll,
        LyricsMatching,
        LyricsNotFoundRetrying,
        LyricsRefreshing,
        SpotifyNeedsAuth,
        SpotifyConnecting,
        ThemeLabel,
        HotkeysLabel,
        DiagnosticsLabel
    ];
}
