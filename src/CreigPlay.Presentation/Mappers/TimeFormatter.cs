using System.Globalization;

namespace CreigPlay.Presentation.Mappers;

public static class TimeFormatter
{
    public static string FormatTrackTime(TimeSpan value)
    {
        if (value < TimeSpan.Zero)
            value = TimeSpan.Zero;

        return value.TotalHours >= 1
            ? string.Format(CultureInfo.InvariantCulture, "{0}:{1:00}:{2:00}", (int)value.TotalHours, value.Minutes, value.Seconds)
            : string.Format(CultureInfo.InvariantCulture, "{0}:{1:00}", (int)value.TotalMinutes, value.Seconds);
    }

    public static string FormatOffsetSeconds(double seconds) =>
        seconds > 0
            ? string.Format(CultureInfo.InvariantCulture, "+{0:0.0}s", seconds)
            : string.Format(CultureInfo.InvariantCulture, "{0:0.0}s", seconds);
}
