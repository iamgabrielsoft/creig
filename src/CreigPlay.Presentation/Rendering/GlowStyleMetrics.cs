namespace CreigPlay.Presentation.Rendering;

public sealed record GlowStyleMetrics(
    bool Enabled,
    double BlurRadius,
    double Opacity,
    double ShadowDepth)
{
    public static GlowStyleMetrics Default { get; } = new(true, 10.0, 0.85, 0.0);
    public static GlowStyleMetrics Disabled { get; } = new(false, 0.0, 0.0, 0.0);
}
