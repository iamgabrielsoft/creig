using CreigPlay.Core.Models;

namespace CreigPlay.Presentation.Rendering;

public static class OverlayPositionCalculator
{
    public const double DefaultMargin = 28.0;

    public static OverlayCoordinates Compute(
        string placementName,
        OverlayAnchorRect workArea,
        OverlayDimensions windowSize,
        double margin = DefaultMargin)
    {
        var centerX = workArea.ScreenLeft + (workArea.ScreenWidth - windowSize.Width) / 2.0;
        var centerY = workArea.ScreenTop + (workArea.ScreenHeight - windowSize.Height) / 2.0;
        var leftX = workArea.ScreenLeft + margin;
        var rightX = workArea.ScreenLeft + workArea.ScreenWidth - windowSize.Width - margin;
        var topY = workArea.ScreenTop + margin;
        var bottomY = workArea.ScreenTop + workArea.ScreenHeight - windowSize.Height - margin;

        return placementName switch
        {
            "Top" => new(centerX, topY),
            "Center" => new(centerX, centerY),
            "Bottom" => new(centerX, bottomY),
            "TopLeft" => new(leftX, topY),
            "TopRight" => new(rightX, topY),
            "BottomLeft" => new(leftX, bottomY),
            "BottomRight" => new(rightX, bottomY),
            _ => new(centerX, bottomY)
        };
    }

    public static OverlayCoordinates ClampInside(
        OverlayCoordinates position,
        OverlayAnchorRect workArea,
        OverlayDimensions windowSize)
    {
        var maxLeft = workArea.ScreenLeft + Math.Max(0, workArea.ScreenWidth - windowSize.Width);
        var maxTop = workArea.ScreenTop + Math.Max(0, workArea.ScreenHeight - windowSize.Height);
        return new(
            Math.Clamp(position.Left, workArea.ScreenLeft, maxLeft),
            Math.Clamp(position.Top, workArea.ScreenTop, maxTop));
    }
}
