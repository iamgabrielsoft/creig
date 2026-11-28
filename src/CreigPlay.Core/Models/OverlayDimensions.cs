namespace CreigPlay.Core.Models;

public readonly record struct OverlayDimensions(double Width, double Height)
{
    public const double MinWidth = 160;
    public const double MaxWidth = 1600;

    public OverlayDimensions ClampWidth() =>
        new(Math.Clamp(Width, MinWidth, MaxWidth), Math.Max(0, Height));
}
