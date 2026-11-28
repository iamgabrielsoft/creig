using CreigPlay.Storage.Core.Settings;

namespace CreigPlay.Presentation.Events;

public sealed record SettingsChangedEvent(SettingsSnapshot Settings);
