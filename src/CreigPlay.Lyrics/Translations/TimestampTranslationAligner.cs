using CreigPlay.Core.Abstractions;
using CreigPlay.Core.Models;

namespace CreigPlay.Lyrics.Translations;

public sealed class TimestampTranslationAligner : ITranslationAligner
{
    private readonly TranslationCoverageRule _rule;

    public TimestampTranslationAligner(TranslationCoverageRule? rule = null)
    {
        _rule = rule ?? TranslationCoverageRule.Default;
    }

    public IReadOnlyList<LyricLine>? Align(
        IReadOnlyList<LyricLine> target,
        IReadOnlyList<LyricLine> donor,
        Func<LyricLine, string?> translationSelector)
    {
        var anchors = donor.Where(l => !l.IsPlainText && !l.IsEstimatedTiming).ToArray();
        if (anchors.Length == 0 || target.Any(l => l.IsPlainText || l.IsEstimatedTiming))
            return null;

        var result = new LyricLine[target.Count];
        var sung = 0;
        var aligned = 0;
        var translated = 0;

        for (var i = 0; i < target.Count; i++)
        {
            var line = target[i];
            result[i] = line;
            if (string.IsNullOrWhiteSpace(line.Text))
                continue;

            sung++;
            LyricLine? nearest = null;
            var bestDistance = TimeSpan.MaxValue;
            foreach (var anchor in anchors)
            {
                var distance = (anchor.Start - line.Start).Duration();
                if (distance < bestDistance)
                {
                    bestDistance = distance;
                    nearest = anchor;
                }
            }

            if (nearest is null || bestDistance > _rule.Tolerance)
                continue;

            aligned++;
            var normalized = TranslationNormalizer.Normalize(translationSelector(nearest), line.Text);
            if (normalized is null)
                continue;

            translated++;
            result[i] = line with { Translation = normalized };
        }

        return _rule.IsSatisfied(aligned, sung, translated) ? result : null;
    }
}
