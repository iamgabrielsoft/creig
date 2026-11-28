using CreigPlay.Lyrics.Parsers.Krc;
using CreigPlay.Lyrics.Translations;

namespace CreigPlay.Playback;

internal static class KrcParser
{
    private static readonly KrcDocumentParser Parser = new();

    public static IReadOnlyList<TimedLyric> Parse(string? krc, bool stripCredits = false, TimeSpan? duration = null)
    {
        if (string.IsNullOrWhiteSpace(krc))
            return Array.Empty<TimedLyric>();

        var document = Parser.Parse(krc, stripCredits, duration);
        var mapped = LyricDocumentMapper.ToTimedLyrics(document);
        var result = new TimedLyric[mapped.Count];
        for (var i = 0; i < mapped.Count; i++)
        {
            var line = mapped[i];
            result[i] = line with
            {
                Translation = TranslationNormalizer.Normalize(line.Translation, line.Text)
            };
        }

        return result;
    }

    internal static IReadOnlyList<string?> ReadTranslations(IEnumerable<string> sourceLines) =>
        KrcLanguageTag.ExtractTranslations(sourceLines);
}
