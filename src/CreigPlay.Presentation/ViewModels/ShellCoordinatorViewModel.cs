using CreigPlay.Presentation.Base;

namespace CreigPlay.Presentation.ViewModels;

public sealed class ShellCoordinatorViewModel : ViewModelBase
{
    public ShellCoordinatorViewModel(
        TransportBarViewModel transport,
        PlaybackSourceSwitcherViewModel playbackSource,
        SpotifyCredentialsViewModel spotifyCredentials,
        AppearancePanelViewModel appearance,
        LyricOffsetViewModel lyricOffset,
        LyricSourcesListViewModel lyricSources,
        OverlayBehaviorViewModel overlayBehavior,
        HotkeySettingsViewModel hotkeys,
        DiagnosticsViewerViewModel diagnostics,
        TrackBannerViewModel trackBanner,
        TrayMenuViewModel trayMenu)
    {
        Transport = transport;
        PlaybackSource = playbackSource;
        SpotifyCredentials = spotifyCredentials;
        Appearance = appearance;
        LyricOffset = lyricOffset;
        LyricSources = lyricSources;
        OverlayBehavior = overlayBehavior;
        Hotkeys = hotkeys;
        Diagnostics = diagnostics;
        TrackBanner = trackBanner;
        TrayMenu = trayMenu;
    }

    public TransportBarViewModel Transport { get; }
    public PlaybackSourceSwitcherViewModel PlaybackSource { get; }
    public SpotifyCredentialsViewModel SpotifyCredentials { get; }
    public AppearancePanelViewModel Appearance { get; }
    public LyricOffsetViewModel LyricOffset { get; }
    public LyricSourcesListViewModel LyricSources { get; }
    public OverlayBehaviorViewModel OverlayBehavior { get; }
    public HotkeySettingsViewModel Hotkeys { get; }
    public DiagnosticsViewerViewModel Diagnostics { get; }
    public TrackBannerViewModel TrackBanner { get; }
    public TrayMenuViewModel TrayMenu { get; }
}
