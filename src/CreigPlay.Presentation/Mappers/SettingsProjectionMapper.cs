using CreigPlay.Core.Models;
using CreigPlay.Storage.Core.Settings;

namespace CreigPlay.Presentation.Mappers;

public static class SettingsProjectionMapper
{
    public static OverlayDimensions ExtractDimensions(SettingsSnapshot snapshot) =>
        new OverlayDimensions(snapshot.OverlayWidth, 0).ClampWidth();

    public static OverlayCoordinates? ExtractCoordinates(SettingsSnapshot snapshot) =>
        snapshot.Left is { } left && snapshot.Top is { } top
            ? new OverlayCoordinates(left, top)
            : null;
}
