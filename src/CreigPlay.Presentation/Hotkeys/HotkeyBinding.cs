namespace CreigPlay.Presentation.Hotkeys;

public sealed record HotkeyBinding(HotkeyAction Action, HotkeyGesture Gesture, bool Enabled = true);
