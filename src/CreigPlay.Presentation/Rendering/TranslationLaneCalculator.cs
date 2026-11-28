namespace CreigPlay.Presentation.Rendering;

public static class TranslationLaneCalculator
{
    public const double ScaleRatio = 0.56;
    public const double MinFontSize = 13.0;

    public static TranslationLaneState Compute(
        string? translation,
        bool showTranslation,
        double primaryFontSize,
        double sweepProgress)
    {
        if (!showTranslation || string.IsNullOrWhiteSpace(translation))
            return new TranslationLaneState(false, string.Empty, 0.0, MinFontSize);

        var fontSize = Math.Max(MinFontSize, Math.Round(primaryFontSize * ScaleRatio, 1));
        return new TranslationLaneState(true, translation.Trim(), Math.Clamp(sweepProgress, 0.0, 1.0), fontSize);
    }
}
