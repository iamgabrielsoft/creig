using CreigPlay.Core.Models;

namespace CreigPlay.Storage.Core.Settings;

public static class SettingsClamper
{
    public static SettingsSnapshot Clamp(SettingsSnapshot settings) => settings with
    {
        FontSize = Math.Clamp(settings.FontSize, SettingsDefaults.MinFontSize, SettingsDefaults.MaxFontSize),
        OverlayWidth = Math.Clamp(settings.OverlayWidth, OverlayDimensions.MinWidth, OverlayDimensions.MaxWidth),
        Opacity = Math.Clamp(settings.Opacity, SettingsDefaults.MinOpacity, SettingsDefaults.MaxOpacity),
        LyricOffsetSeconds = Math.Clamp(settings.LyricOffsetSeconds, LyricOffsetEntry.MinOffsetSeconds, LyricOffsetEntry.MaxOffsetSeconds),
        TextColor = ColorRgba.TryParseHex(settings.TextColor, out var color) ? color.ToHex() : "#FFFFFFFF",
        LyricsSources = LyricsSourceNormalizer.Normalize(settings.LyricsSources),
        TrackLyricOffsets = settings.TrackLyricOffsets ?? new Dictionary<string, double>()
    };
}
