namespace CreigPlay.Lyrics.Translations;

public sealed record TranslationCoverageRule(TimeSpan Tolerance, double MinimumCoverage)
{
    public static TranslationCoverageRule Default { get; } = new(TimeSpan.FromSeconds(1), 0.6);

    public bool IsSatisfied(int alignedLines, int sungLines, int translatedLines) =>
        translatedLines > 0 && sungLines > 0 && alignedLines >= sungLines * MinimumCoverage;
}
