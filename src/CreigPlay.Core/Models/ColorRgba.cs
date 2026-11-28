using System.Globalization;

namespace CreigPlay.Core.Models;

public readonly record struct ColorRgba(byte A, byte R, byte G, byte B)
{
    public string ToHex() => $"#{A:X2}{R:X2}{G:X2}{B:X2}";

    public static bool TryParseHex(string? value, out ColorRgba color)
    {
        color = default;
        if (string.IsNullOrWhiteSpace(value))
            return false;

        var span = value.Trim().AsSpan();
        if (span.StartsWith("#"))
            span = span[1..];

        if (span.Length == 6 &&
            byte.TryParse(span[0..2], NumberStyles.HexNumber, CultureInfo.InvariantCulture, out var r6) &&
            byte.TryParse(span[2..4], NumberStyles.HexNumber, CultureInfo.InvariantCulture, out var g6) &&
            byte.TryParse(span[4..6], NumberStyles.HexNumber, CultureInfo.InvariantCulture, out var b6))
        {
            color = new ColorRgba(255, r6, g6, b6);
            return true;
        }

        if (span.Length == 8 &&
            byte.TryParse(span[0..2], NumberStyles.HexNumber, CultureInfo.InvariantCulture, out var a8) &&
            byte.TryParse(span[2..4], NumberStyles.HexNumber, CultureInfo.InvariantCulture, out var r8) &&
            byte.TryParse(span[4..6], NumberStyles.HexNumber, CultureInfo.InvariantCulture, out var g8) &&
            byte.TryParse(span[6..8], NumberStyles.HexNumber, CultureInfo.InvariantCulture, out var b8))
        {
            color = new ColorRgba(a8, r8, g8, b8);
            return true;
        }

        return false;
    }
}
