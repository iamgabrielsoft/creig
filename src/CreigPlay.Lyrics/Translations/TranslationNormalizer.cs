namespace CreigPlay.Lyrics.Translations;

public static class TranslationNormalizer
{
    public static string? Normalize(string? translation, string original)
    {
        var text = translation?.Trim();
        if (string.IsNullOrEmpty(text) || text.Trim('/', ' ').Length == 0)
            return null;

        return string.Equals(text, original.Trim(), StringComparison.OrdinalIgnoreCase)
            ? null
            : text;
    }
}
