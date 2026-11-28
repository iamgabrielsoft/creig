using System.Text.RegularExpressions;

namespace CreigPlay.Lyrics.Matching;

public static class VersionTagExtractor
{
    private static readonly Regex VersionPattern = new(
        @"(?<!\p{L})(?<language>English|Chinese|Mandarin|Cantonese|Japanese|Korean|EN|ZH|JP|JA|KO)\s*ver(?:sion)?\.?(?!\p{L})",
        RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);

    public static string? ExtractLanguageCode(string? title)
    {
        if (string.IsNullOrWhiteSpace(title))
            return null;

        var match = VersionPattern.Match(title);
        if (!match.Success)
            return null;

        return match.Groups["language"].Value.ToLowerInvariant() switch
        {
            "english" or "en" => "en",
            "chinese" or "mandarin" or "cantonese" or "zh" => "zh",
            "japanese" or "jp" or "ja" => "ja",
            "korean" or "ko" => "ko",
            _ => null
        };
    }
}
