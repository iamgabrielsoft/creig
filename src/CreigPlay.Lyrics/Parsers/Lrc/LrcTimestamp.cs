using System.Globalization;
using System.Text.RegularExpressions;

namespace CreigPlay.Lyrics.Parsers.Lrc;

public static class LrcTimestamp
{
    private static readonly Regex LinePattern = new(
        @"\[(?<minutes>\d{1,3}):(?<seconds>\d{2}(?:\.\d{1,3})?)\]",
        RegexOptions.Compiled | RegexOptions.CultureInvariant);

    private static readonly Regex WordPattern = new(
        @"<(?<minutes>\d{1,3}):(?<seconds>\d{2}(?:\.\d{1,3})?)>",
        RegexOptions.Compiled | RegexOptions.CultureInvariant);

    public static MatchCollection MatchLineTimestamps(string line) => LinePattern.Matches(line);

    public static MatchCollection MatchWordTimestamps(string text) => WordPattern.Matches(text);

    public static string StripWordTimestamps(string text) => WordPattern.Replace(text, string.Empty);

    public static bool TryRead(Match match, out TimeSpan value)
    {
        value = TimeSpan.Zero;
        if (!int.TryParse(match.Groups["minutes"].Value, NumberStyles.None, CultureInfo.InvariantCulture, out var minutes))
            return false;
        if (!double.TryParse(match.Groups["seconds"].Value, NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out var seconds))
            return false;

        value = TimeSpan.FromSeconds(minutes * 60 + seconds);
        return true;
    }
}
