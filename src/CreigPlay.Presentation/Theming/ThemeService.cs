using CreigPlay.Core.Enums;

namespace CreigPlay.Presentation.Theming;

public sealed class ThemeService
{
    private ThemePreset _current = ThemePreset.Dark;

    public event Action<ThemePalette>? ThemeChanged;

    public ThemePreset CurrentPreset => _current;

    public ThemePalette CurrentPalette => ThemePaletteCatalog.Get(_current);

    public void Apply(ThemePreset preset)
    {
        if (_current == preset)
            return;

        _current = preset;
        ThemeChanged?.Invoke(CurrentPalette);
    }
}
