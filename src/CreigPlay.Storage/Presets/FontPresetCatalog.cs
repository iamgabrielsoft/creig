namespace CreigPlay.Storage.Core.Presets;

public static class FontPresetCatalog
{
    public static IReadOnlyList<FontPreset> DefaultPresets { get; } =
    [
        new("Segoe UI Variable", "Segoe UI Variable Display"),
        new("Microsoft YaHei", "Microsoft YaHei UI"),
        new("Yu Gothic", "Yu Gothic UI"),
        new("Malgun Gothic", "Malgun Gothic"),
        new("Cascadia Mono", "Cascadia Mono")
    ];
}
