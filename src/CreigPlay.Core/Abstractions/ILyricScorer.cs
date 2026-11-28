namespace CreigPlay.Core.Abstractions;

public interface ILyricScorer
{
    int MinimumScore { get; }

    int Score(
        string candidateTitle,
        string candidateArtist,
        double candidateDurationSeconds,
        string targetTitle,
        string targetArtist,
        TimeSpan targetDuration);
}
