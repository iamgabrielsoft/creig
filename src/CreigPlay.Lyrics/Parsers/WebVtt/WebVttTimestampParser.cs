using System.Globalization;
using System.Text.RegularExpressions;

namespace CreigPlay.Lyrics.Parsers.WebVtt;

public static class WebVttTimestampParser
{
    private static readonly Regex RangePattern = new(
        @"(?:(?<sh>\d{2}):)?(?<sm>\d{2}):(?<ss>\d{2})\.(?<sms>\d{3})\s*-->\s*(?:(?<eh>\d{2}):)?(?<em>\d{2}):(?<es>\d{2})\.(?<ems>\d{3})",
        RegexOptions.Compiled | RegexOptions.CultureInvariant);

    public static bool TryParseRange(string line, out TimeSpan start, out TimeSpan end)
    {
        start = TimeSpan.Zero;
        end = TimeSpan.Zero;
        var match = RangePattern.Match(line);
        if (!match.Success)
            return false;

        var sh = match.Groups["sh"].Success ? int.Parse(match.Groups["sh"].Value, CultureInfo.InvariantCulture) : 0;
        var eh = match.Groups["eh"].Success ? int.Parse(match.Groups["eh"].Value, CultureInfo.InvariantCulture) : 0;

        start = new TimeSpan(
            0,
            sh,
            int.Parse(match.Groups["sm"].Value, CultureInfo.InvariantCulture),
            int.Parse(match.Groups["ss"].Value, CultureInfo.InvariantCulture),
            int.Parse(match.Groups["sms"].Value, CultureInfo.InvariantCulture));

        end = new TimeSpan(
            0,
            eh,
            int.Parse(match.Groups["em"].Value, CultureInfo.InvariantCulture),
            int.Parse(match.Groups["es"].Value, CultureInfo.InvariantCulture),
            int.Parse(match.Groups["ems"].Value, CultureInfo.InvariantCulture));

        return end >= start;
    }
}
