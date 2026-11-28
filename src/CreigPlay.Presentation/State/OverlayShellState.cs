using CreigPlay.Core.Enums;

namespace CreigPlay.Presentation.State;

public sealed record OverlayShellState(
    OverlayVisibilityState Visibility,
    bool IsControlsOpen,
    bool IsSettingsOpen,
    bool IsAlwaysOnTop,
    ThemePreset Theme);
