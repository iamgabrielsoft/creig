using CreigPlay.Core.Models;

namespace CreigPlay.Storage.Core.Settings;

public static class SettingsDefaults
{
    public const double MinFontSize = 18;
    public const double MaxFontSize = 96;
    public const double MinOpacity = 0.2;
    public const double MaxOpacity = 1.0;

    public static List<SourcePriorityEntry> CreateDefaultSources() =>
    [
        new("Lrclib", true, 0),
        new("NetEase", false, 1),
        new("Kugou", false, 2),
        new("Karalyr", true, 3),
        new("BetterLyrics", true, 4)
    ];

    public static SettingsSnapshot Create() => new();
}
