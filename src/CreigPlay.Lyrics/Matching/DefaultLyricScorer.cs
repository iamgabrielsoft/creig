using CreigPlay.Core.Abstractions;

namespace CreigPlay.Lyrics.Matching;

public sealed class DefaultLyricScorer : ILyricScorer
{
    private readonly ILyricMatcher _matcher;

    public DefaultLyricScorer(ILyricMatcher? matcher = null)
    {
        _matcher = matcher ?? new ScriptConsistencyValidator();
    }

    public int MinimumScore => 55;

    public int Score(
        string candidateTitle,
        string candidateArtist,
        double candidateDurationSeconds,
        string targetTitle,
        string targetArtist,
        TimeSpan targetDuration)
    {
        if (string.IsNullOrWhiteSpace(candidateTitle))
            return 0;
        if (!_matcher.CandidateMatches(targetTitle, candidateTitle))
            return 0;

        var normalizedTargetTitle = TitleNormalizer.Normalize(targetTitle);
        var normalizedCandidateTitle = TitleNormalizer.Normalize(candidateTitle);
        if (normalizedTargetTitle.Length == 0 || normalizedCandidateTitle.Length == 0)
            return 0;

        int score;
        if (normalizedCandidateTitle == normalizedTargetTitle)
            score = 50;
        else if (normalizedCandidateTitle.Contains(normalizedTargetTitle, StringComparison.Ordinal) ||
                 normalizedTargetTitle.Contains(normalizedCandidateTitle, StringComparison.Ordinal))
            score = 25;
        else
            return 0;

        var normalizedTargetArtist = TitleNormalizer.Normalize(targetArtist);
        var normalizedCandidateArtist = TitleNormalizer.Normalize(candidateArtist);
        if (normalizedTargetArtist.Length > 0 && normalizedCandidateArtist.Length > 0)
        {
            if (normalizedCandidateArtist == normalizedTargetArtist)
                score += 30;
            else if (normalizedCandidateArtist.Contains(normalizedTargetArtist, StringComparison.Ordinal) ||
                     normalizedTargetArtist.Contains(normalizedCandidateArtist, StringComparison.Ordinal))
                score += 15;
        }

        score += DurationPenaltyCalculator.ComputeDelta(candidateDurationSeconds, targetDuration);
        return score;
    }
}
