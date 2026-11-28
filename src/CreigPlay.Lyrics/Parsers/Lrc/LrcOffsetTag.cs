using System.Globalization;
using System.Text.RegularExpressions;

namespace CreigPlay.Lyrics.Parsers.Lrc;

public static class LrcOffsetTag
{
    private static readonly Regex OffsetPattern = new(
        @"\[\s*offset\s*:\s*(?<milliseconds>[+-]?\d+)\s*\]",
        RegexOptions.Compiled | RegexOptions.CultureInvariant | RegexOptions.IgnoreCase);

    public static TimeSpan Parse(IEnumerable<string> lines)
    {
        var milliseconds = 0;
        foreach (var line in lines)
        {
            var match = OffsetPattern.Match(line);
            if (match.Success &&
                int.TryParse(match.Groups["milliseconds"].Value, NumberStyles.Integer, CultureInfo.InvariantCulture, out var parsed))
            {
                milliseconds = parsed;
            }
        }

        return TimeSpan.FromMilliseconds(milliseconds);
    }
}
