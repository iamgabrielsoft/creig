using CreigPlay.Core.Enums;

namespace CreigPlay.Presentation.Theming;

public sealed record ThemePalette(
    ThemePreset Preset,
    string Name,
    string SurfaceBackground,
    string SurfaceBorder,
    string PrimaryForeground,
    string SecondaryForeground,
    string AccentColor,
    string DangerColor,
    string HighlightColor,
    double UnsungOpacity);
