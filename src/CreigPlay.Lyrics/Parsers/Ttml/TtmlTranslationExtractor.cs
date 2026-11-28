using System.Xml.Linq;

namespace CreigPlay.Lyrics.Parsers.Ttml;

public static class TtmlTranslationExtractor
{
    public static string? Extract(XElement paragraph)
    {
        var translations = paragraph.Descendants()
            .Where(e => e.Name.LocalName == "span" && TtmlRoleFilter.IsTranslation(e))
            .Select(e => e.Value.Trim())
            .Where(v => v.Length > 0)
            .ToArray();

        return translations.Length == 0 ? null : string.Join(" ", translations);
    }
}
