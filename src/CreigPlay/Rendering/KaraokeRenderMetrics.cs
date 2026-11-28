namespace CreigPlay.Rendering;

public static class KaraokeRenderMetrics
{
    public static double ClampSweepRatio(double value) =>
        double.IsNaN(value) || double.IsInfinity(value) ? 0.0 : Math.Clamp(value, 0.0, 1.0);

    public static double ComputeLineHeight(double fontSize) =>
        Math.Max(14.0, Math.Round(fontSize * 1.28, 1));

    public static double EstimateTextWidth(string text, double fontSize)
    {
        if (string.IsNullOrEmpty(text))
            return 0.0;

        return text.Length * fontSize * 0.56;
    }
}
