using CreigPlay.Core.Enums;

namespace CreigPlay.Presentation.Theming;

public sealed class ThemeResourceResolver
{
    public string ResolveDictionaryUri(ThemePreset preset) => preset switch
    {
        ThemePreset.Light => "Themes/LightTheme.xaml",
        ThemePreset.Spotify => "Themes/SpotifyTheme.xaml",
        ThemePreset.Glass => "Themes/GlassTheme.xaml",
        ThemePreset.HighContrast => "Themes/HighContrastTheme.xaml",
        ThemePreset.Minimal => "Themes/MinimalTheme.xaml",
        _ => "Themes/DarkTheme.xaml"
    };
}
