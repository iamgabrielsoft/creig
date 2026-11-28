using CreigPlay.Presentation.Hotkeys;

namespace CreigPlay.Presentation.Events;

public sealed record HotkeyTriggeredEvent(HotkeyAction Action, DateTimeOffset TriggeredAtUtc);
