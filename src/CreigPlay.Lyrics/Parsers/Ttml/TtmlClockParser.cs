using System.Globalization;

namespace CreigPlay.Lyrics.Parsers.Ttml;

public static class TtmlClockParser
{
    public static bool TryParse(string? value, out TimeSpan result)
    {
        result = TimeSpan.Zero;
        if (string.IsNullOrWhiteSpace(value))
            return false;

        var trimmed = value.Trim();
        if (trimmed.EndsWith("ms", StringComparison.OrdinalIgnoreCase))
        {
            if (double.TryParse(trimmed[..^2], NumberStyles.Float, CultureInfo.InvariantCulture, out var ms))
            {
                result = TimeSpan.FromMilliseconds(ms);
                return true;
            }

            return false;
        }

        if (trimmed.EndsWith("s", StringComparison.OrdinalIgnoreCase))
        {
            if (double.TryParse(trimmed[..^1], NumberStyles.Float, CultureInfo.InvariantCulture, out var sec))
            {
                result = TimeSpan.FromSeconds(sec);
                return true;
            }

            return false;
        }

        if (double.TryParse(trimmed, NumberStyles.Float, CultureInfo.InvariantCulture, out var bareSeconds))
        {
            result = TimeSpan.FromSeconds(bareSeconds);
            return true;
        }

        var parts = trimmed.Split(':');
        if (parts.Length == 2 &&
            int.TryParse(parts[0], NumberStyles.Integer, CultureInfo.InvariantCulture, out var m2) &&
            double.TryParse(parts[1], NumberStyles.Float, CultureInfo.InvariantCulture, out var s2))
        {
            result = TimeSpan.FromSeconds(m2 * 60 + s2);
            return true;
        }

        if (parts.Length == 3 &&
            int.TryParse(parts[0], NumberStyles.Integer, CultureInfo.InvariantCulture, out var h3) &&
            int.TryParse(parts[1], NumberStyles.Integer, CultureInfo.InvariantCulture, out var m3) &&
            double.TryParse(parts[2], NumberStyles.Float, CultureInfo.InvariantCulture, out var s3))
        {
            result = TimeSpan.FromSeconds(h3 * 3600 + m3 * 60 + s3);
            return true;
        }

        return false;
    }
}
