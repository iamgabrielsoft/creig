using CreigPlay.Core.Enums;
using CreigPlay.Core.Models;

namespace CreigPlay.Storage.Core.Settings;

public sealed record SettingsSnapshot
{
    public string PlaybackSource { get; init; } = "Spotify";
    public string? Language { get; init; }
    public double FontSize { get; init; } = 46;
    public string FontFamilyName { get; init; } = "Segoe UI Variable Display";
    public double OverlayWidth { get; init; } = 800;
    public string OverlayPlacement { get; init; } = "Custom";
    public double Opacity { get; init; } = 0.96;
    public string TextColor { get; init; } = "#FFFFFFFF";
    public bool GlowEnabled { get; init; } = true;
    public bool ShowNextLine { get; init; } = true;
    public bool ShowTranslation { get; init; } = true;
    public bool AlwaysOnTop { get; init; } = true;
    public bool IsLocked { get; init; }
    public double LyricOffsetSeconds { get; init; }
    public ThemePreset Theme { get; init; } = ThemePreset.Dark;
    public double? Left { get; init; }
    public double? Top { get; init; }
    public Dictionary<string, double> TrackLyricOffsets { get; init; } = new();
    public List<SourcePriorityEntry> LyricsSources { get; init; } = SettingsDefaults.CreateDefaultSources();
}
