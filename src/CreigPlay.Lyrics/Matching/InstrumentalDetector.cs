using System.Text.RegularExpressions;

namespace CreigPlay.Lyrics.Matching;

public static class InstrumentalDetector
{
    private static readonly Regex Pattern = new(
        @"instrumental|accompaniment|karaoke|off[\s-]?vocal|backing[\s-]?track",
        RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);

    public static bool IsInstrumental(string? title) =>
        !string.IsNullOrWhiteSpace(title) && Pattern.IsMatch(title);
}
