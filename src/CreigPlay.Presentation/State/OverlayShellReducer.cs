using CreigPlay.Core.Enums;

namespace CreigPlay.Presentation.State;

public sealed class OverlayShellReducer
{
    public OverlayShellState ToggleLock(OverlayShellState state)
    {
        var nextVisibility = state.Visibility == OverlayVisibilityState.Locked
            ? OverlayVisibilityState.Visible
            : OverlayVisibilityState.Locked;

        return state with
        {
            Visibility = nextVisibility,
            IsControlsOpen = nextVisibility == OverlayVisibilityState.Locked ? false : state.IsControlsOpen
        };
    }

    public OverlayShellState Hide(OverlayShellState state) =>
        state with
        {
            Visibility = OverlayVisibilityState.Hidden,
            IsControlsOpen = false,
            IsSettingsOpen = false
        };

    public OverlayShellState Show(OverlayShellState state) =>
        state with
        {
            Visibility = OverlayVisibilityState.Visible
        };

    public OverlayShellState ToggleControls(OverlayShellState state) =>
        state with
        {
            IsControlsOpen = !state.IsControlsOpen,
            IsSettingsOpen = state.IsControlsOpen ? false : state.IsSettingsOpen
        };
}
