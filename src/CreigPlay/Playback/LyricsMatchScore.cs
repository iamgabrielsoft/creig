using CreigPlay.Lyrics.Matching;

namespace CreigPlay.Playback;

internal static class LyricsMatchScore
{
    private static readonly DefaultLyricScorer Scorer = new();

    public static int Minimum => Scorer.MinimumScore;

    public const double VersionMismatchSeconds = 25;

    public static int Score(
        string candidateTitle,
        string candidateArtist,
        double candidateDurationSeconds,
        string track,
        string artist,
        TimeSpan duration) =>
        Scorer.Score(
            candidateTitle,
            candidateArtist,
            candidateDurationSeconds,
            track,
            artist,
            duration);

    public static string Normalize(string? value) =>
        TitleNormalizer.Normalize(value);
}
