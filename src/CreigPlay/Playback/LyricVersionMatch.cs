using CreigPlay.Lyrics.Matching;

namespace CreigPlay.Playback;

internal static class LyricVersionMatch
{
    private static readonly ScriptConsistencyValidator Validator = new();

    internal static string? Language(string? title) =>
        VersionTagExtractor.ExtractLanguageCode(title);

    public static bool CandidateMatches(string requested, string? returned) =>
        Validator.CandidateMatches(requested, returned);

    public static bool TextMatches(string track, IReadOnlyList<TimedLyric> lyrics) =>
        Validator.TextMatches(track, LyricDocumentMapper.ToLyricLines(lyrics));
}
