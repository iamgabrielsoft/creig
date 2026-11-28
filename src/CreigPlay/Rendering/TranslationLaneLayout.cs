namespace CreigPlay.Rendering;

public sealed record TranslationLaneLayout(
    bool Visible,
    double TopOffset,
    double FontSize,
    double Opacity)
{
    public static TranslationLaneLayout Create(double primaryFontSize, bool visible)
    {
        var secondarySize = Math.Max(11.0, Math.Round(primaryFontSize * 0.62, 1));
        return new TranslationLaneLayout(visible, visible ? primaryFontSize * 0.22 : 0.0, secondarySize, visible ? 0.85 : 0.0);
    }
}
