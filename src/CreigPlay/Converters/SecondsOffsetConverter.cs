using System.Globalization;
using System.Windows.Data;

namespace CreigPlay.Converters;

public sealed class SecondsOffsetConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is not double seconds)
            return "0.0s";

        return seconds > 0
            ? string.Format(CultureInfo.InvariantCulture, "+{0:0.0}s", seconds)
            : string.Format(CultureInfo.InvariantCulture, "{0:0.0}s", seconds);
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) =>
        System.Windows.Data.Binding.DoNothing;
}
