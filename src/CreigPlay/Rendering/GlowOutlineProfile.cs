namespace CreigPlay.Rendering;

public sealed record GlowOutlineProfile(
    double StrokeThickness,
    double BlurRadius,
    double Opacity,
    bool Enabled)
{
    public static GlowOutlineProfile Standard => new(1.2, 8.0, 0.72, true);
    public static GlowOutlineProfile HighContrast => new(1.8, 4.0, 0.92, true);
    public static GlowOutlineProfile Disabled => new(0.0, 0.0, 0.0, false);
}
