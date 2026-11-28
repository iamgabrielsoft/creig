using CreigPlay.Core.Models;

namespace CreigPlay.Storage.Core.Settings;

public static class SettingsValidator
{
    public static SettingsValidationResult Validate(SettingsSnapshot settings)
    {
        var errors = new List<SettingsValidationError>();

        if (settings.FontSize < SettingsDefaults.MinFontSize || settings.FontSize > SettingsDefaults.MaxFontSize)
            errors.Add(new(nameof(settings.FontSize), "Font size is outside the supported range."));

        if (settings.OverlayWidth < OverlayDimensions.MinWidth || settings.OverlayWidth > OverlayDimensions.MaxWidth)
            errors.Add(new(nameof(settings.OverlayWidth), "Overlay width is outside the supported range."));

        if (settings.Opacity < SettingsDefaults.MinOpacity || settings.Opacity > SettingsDefaults.MaxOpacity)
            errors.Add(new(nameof(settings.Opacity), "Opacity must be between 0.2 and 1.0."));

        if (!ColorRgba.TryParseHex(settings.TextColor, out _))
            errors.Add(new(nameof(settings.TextColor), "Text color must be a valid hex value."));

        if (settings.LyricOffsetSeconds < LyricOffsetEntry.MinOffsetSeconds ||
            settings.LyricOffsetSeconds > LyricOffsetEntry.MaxOffsetSeconds)
        {
            errors.Add(new(nameof(settings.LyricOffsetSeconds), "Lyric offset must be within +-5 seconds."));
        }

        return new SettingsValidationResult(errors);
    }
}
