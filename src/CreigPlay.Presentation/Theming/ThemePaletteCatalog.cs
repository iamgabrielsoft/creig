using CreigPlay.Core.Enums;

namespace CreigPlay.Presentation.Theming;

public static class ThemePaletteCatalog
{
    public static IReadOnlyList<ThemePalette> All { get; } =
    [
        new(ThemePreset.Dark, "Dark", "#E616181F", "#30FFFFFF", "#FFFFFFFF", "#FFA8B0BC", "#FF1ED760", "#FFE5484D", "#FFFFFFFF", 0.34),
        new(ThemePreset.Light, "Light", "#EBF5F7FA", "#26000000", "#FF181A20", "#FF525A66", "#FF16A34A", "#FFDC2626", "#FF111318", 0.38),
        new(ThemePreset.Spotify, "Spotify", "#EB121212", "#331ED760", "#FFFFFFFF", "#FFB3B3B3", "#FF1ED760", "#FFE5484D", "#FF1ED760", 0.32),
        new(ThemePreset.Glass, "Glass", "#B8121620", "#40FFFFFF", "#FFFFFFFF", "#FFC8D2E0", "#FF5CE1E6", "#FFFF6B6B", "#FF5CE1E6", 0.36),
        new(ThemePreset.HighContrast, "High Contrast", "#FF000000", "#FFFFFFFF", "#FFFFFFFF", "#FFE5E5E5", "#FFFFFF00", "#FFFF3333", "#FFFFFF00", 0.50),
        new(ThemePreset.Minimal, "Minimal", "#CC0F1116", "#1FFFFFFF", "#FFF5F7FA", "#FF8D96A5", "#FF93C5FD", "#FFF87171", "#FFFFFFFF", 0.30)
    ];

    public static ThemePalette Get(ThemePreset preset) =>
        All.FirstOrDefault(p => p.Preset == preset) ?? All[0];
}
