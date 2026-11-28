namespace CreigPlay.Rendering;

public sealed record LyricLayoutMetrics(
    double MaxWidth,
    double FontSize,
    double LineHeight,
    double HorizontalPadding,
    double VerticalPadding)
{
    public double ContentWidth => Math.Max(0.0, MaxWidth - HorizontalPadding * 2.0);
}
