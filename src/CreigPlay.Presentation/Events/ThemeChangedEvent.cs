using CreigPlay.Core.Enums;

namespace CreigPlay.Presentation.Events;

public sealed record ThemeChangedEvent(ThemePreset Previous, ThemePreset Current);
