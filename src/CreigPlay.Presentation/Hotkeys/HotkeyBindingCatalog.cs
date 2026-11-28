namespace CreigPlay.Presentation.Hotkeys;

public sealed class HotkeyBindingCatalog
{
    public static IReadOnlyList<HotkeyBinding> Defaults { get; } =
    [
        new(HotkeyAction.ToggleOverlayVisibility, new(HotkeyModifiers.Control | HotkeyModifiers.Alt, 0x4C, "L")),
        new(HotkeyAction.ToggleLock, new(HotkeyModifiers.Control | HotkeyModifiers.Alt, 0x4B, "K")),
        new(HotkeyAction.ToggleControls, new(HotkeyModifiers.Control | HotkeyModifiers.Alt, 0x43, "C")),
        new(HotkeyAction.TogglePlayPause, new(HotkeyModifiers.Control | HotkeyModifiers.Alt, 0x50, "P")),
        new(HotkeyAction.RefreshLyrics, new(HotkeyModifiers.Control | HotkeyModifiers.Alt, 0x52, "R")),
        new(HotkeyAction.ToggleTranslation, new(HotkeyModifiers.Control | HotkeyModifiers.Alt, 0x54, "T"))
    ];

    public static bool HasConflict(IEnumerable<HotkeyBinding> bindings, HotkeyBinding candidate) =>
        bindings.Any(existing =>
            existing.Enabled &&
            existing.Action != candidate.Action &&
            existing.Gesture.Modifiers == candidate.Gesture.Modifiers &&
            existing.Gesture.VirtualKeyCode == candidate.Gesture.VirtualKeyCode);
}
