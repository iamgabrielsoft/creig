using CreigPlay.Presentation.Hotkeys;
using Xunit;

namespace CreigPlay.Presentation.Tests;

public sealed class HotkeyBindingCatalogTests
{
    [Fact]
    public void HasConflict_DetectsDuplicateGestureAcrossDifferentActions()
    {
        var defaults = HotkeyBindingCatalog.Defaults;
        Assert.NotEmpty(defaults);

        var first = defaults[0];
        var conflicting = new HotkeyBinding(HotkeyAction.RefreshLyrics, first.Gesture);

        Assert.True(HotkeyBindingCatalog.HasConflict(defaults, conflicting));
    }
}
