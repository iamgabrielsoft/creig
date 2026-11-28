using CreigPlay.Presentation.Base;

namespace CreigPlay.Presentation.Navigation;

public sealed class SettingsNavigationState : ViewModelBase
{
    private SettingsSection _activeSection = SettingsSection.Playback;

    public IReadOnlyList<SettingsSectionItem> Sections { get; } =
    [
        new(SettingsSection.Playback, "Playback", "P"),
        new(SettingsSection.Appearance, "Appearance", "A"),
        new(SettingsSection.Lyrics, "Lyrics", "L"),
        new(SettingsSection.Hotkeys, "Hotkeys", "H"),
        new(SettingsSection.Diagnostics, "Diagnostics", "D"),
        new(SettingsSection.About, "About", "I")
    ];

    public SettingsSection ActiveSection
    {
        get => _activeSection;
        set => SetProperty(ref _activeSection, value);
    }
}
