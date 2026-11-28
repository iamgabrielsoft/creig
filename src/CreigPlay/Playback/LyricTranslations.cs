using CreigPlay.Lyrics.Translations;

namespace CreigPlay.Playback;

internal static class LyricTranslations
{
    private static readonly TimestampTranslationAligner Aligner = new();

    public static bool Any(IReadOnlyList<TimedLyric>? lyrics) =>
        lyrics is not null && lyrics.Any(line => !string.IsNullOrWhiteSpace(line.Translation));

    public static string? Normalize(string? translation, string original) =>
        TranslationNormalizer.Normalize(translation, original);

    public static IReadOnlyList<TimedLyric>? Attach(
        IReadOnlyList<TimedLyric> target,
        IReadOnlyList<TimedLyric> donor,
        Func<TimedLyric, string?> translationOf)
    {
        var targetLines = LyricDocumentMapper.ToLyricLines(target);
        var donorLines = new CreigPlay.Core.Models.LyricLine[donor.Count];
        for (var i = 0; i < donor.Count; i++)
        {
            donorLines[i] = LyricDocumentMapper.ToLyricLine(donor[i]) with
            {
                Translation = translationOf(donor[i])
            };
        }

        var aligned = Aligner.Align(targetLines, donorLines, line => line.Translation);
        return aligned is null ? null : LyricDocumentMapper.ToTimedLyrics(aligned);
    }
}
