using System.Windows;

namespace CreigPlay.Rendering;

public sealed record WordSweepGeometry(
    Rect HighlightBounds,
    Rect BaseBounds,
    double ProgressRatio)
{
    public static WordSweepGeometry FromProgress(double width, double height, double progress)
    {
        var clamped = Math.Clamp(progress, 0.0, 1.0);
        var sweepWidth = Math.Max(0.0, width * clamped);
        return new WordSweepGeometry(
            new Rect(0, 0, sweepWidth, Math.Max(0.0, height)),
            new Rect(0, 0, Math.Max(0.0, width), Math.Max(0.0, height)),
            clamped);
    }
}
