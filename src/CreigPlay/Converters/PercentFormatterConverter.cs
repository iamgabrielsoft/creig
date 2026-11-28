using System.Globalization;
using System.Windows.Data;

namespace CreigPlay.Converters;

public sealed class PercentFormatterConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture) =>
        value is double ratio
            ? string.Format(CultureInfo.InvariantCulture, "{0}%", Math.Round(Math.Clamp(ratio, 0.0, 1.0) * 100.0))
            : "0%";

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) =>
        System.Windows.Data.Binding.DoNothing;
}
