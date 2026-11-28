using CreigPlay.Core.Enums;
using CreigPlay.Presentation.State;
using Xunit;

namespace CreigPlay.Presentation.Tests;

public sealed class OverlayShellReducerTests
{
    [Fact]
    public void ToggleLockHideShowAndControls_TransitionsOverlayState()
    {
        var reducer = new OverlayShellReducer();
        var initial = new OverlayShellState(OverlayVisibilityState.Visible, false, false, true, ThemePreset.Dark);

        var locked = reducer.ToggleLock(initial);
        Assert.Equal(OverlayVisibilityState.Locked, locked.Visibility);

        var hidden = reducer.Hide(locked);
        Assert.Equal(OverlayVisibilityState.Hidden, hidden.Visibility);

        var shown = reducer.Show(hidden);
        Assert.Equal(OverlayVisibilityState.Visible, shown.Visibility);

        var opened = reducer.ToggleControls(shown);
        Assert.True(opened.IsControlsOpen);
    }
}
