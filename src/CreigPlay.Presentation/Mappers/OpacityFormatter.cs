using System.Globalization;

namespace CreigPlay.Presentation.Mappers;

public static class OpacityFormatter
{
    public static string FormatPercent(double opacity) =>
        string.Format(CultureInfo.InvariantCulture, "{0}%", Math.Round(Math.Clamp(opacity, 0.0, 1.0) * 100.0));
}
