using CreigPlay.Presentation.Hotkeys;
using Xunit;

namespace CreigPlay.Presentation.Tests;

public sealed class HotkeyGestureTests
{
    [Fact]
    public void FormatDisplay_JoinsModifiersAndKeyLabel()
    {
        var gesture = new HotkeyGesture(HotkeyModifiers.Control | HotkeyModifiers.Alt, 0x4C, "L");
        var text = gesture.FormatDisplay();

        Assert.Contains("Ctrl", text, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("Alt", text, StringComparison.OrdinalIgnoreCase);
        Assert.EndsWith("L", text, StringComparison.Ordinal);
    }
}
