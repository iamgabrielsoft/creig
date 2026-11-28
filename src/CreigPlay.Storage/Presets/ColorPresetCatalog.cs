namespace CreigPlay.Storage.Core.Presets;

public static class ColorPresetCatalog
{
    public static IReadOnlyList<ColorPreset> DefaultPresets { get; } =
    [
        new("White", "#FFFFFFFF"),
        new("Spotify Green", "#FF1ED760"),
        new("Cyan", "#FF5CE1E6"),
        new("Gold", "#FFFFD166"),
        new("Rose", "#FFFF6B9D")
    ];
}
