using System.Xml.Linq;

namespace CreigPlay.Lyrics.Parsers.Ttml;

public static class TtmlRoleFilter
{
    public static string? GetRole(XElement element) =>
        element.Attributes().FirstOrDefault(a => a.Name.LocalName == "role")?.Value;

    public static bool IsBackground(XElement element) =>
        string.Equals(GetRole(element), "x-bg", StringComparison.OrdinalIgnoreCase);

    public static bool IsTranslation(XElement element) =>
        string.Equals(GetRole(element), "x-translation", StringComparison.OrdinalIgnoreCase);
}
