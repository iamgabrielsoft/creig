namespace CreigPlay.Presentation.Hotkeys;

public sealed record HotkeyGesture(HotkeyModifiers Modifiers, int VirtualKeyCode, string KeyLabel)
{
    public string FormatDisplay()
    {
        var parts = new List<string>();
        if (Modifiers.HasFlag(HotkeyModifiers.Control))
            parts.Add("Ctrl");
        if (Modifiers.HasFlag(HotkeyModifiers.Alt))
            parts.Add("Alt");
        if (Modifiers.HasFlag(HotkeyModifiers.Shift))
            parts.Add("Shift");
        if (Modifiers.HasFlag(HotkeyModifiers.Win))
            parts.Add("Win");
        if (!string.IsNullOrWhiteSpace(KeyLabel))
            parts.Add(KeyLabel);
        return string.Join("+", parts);
    }
}
