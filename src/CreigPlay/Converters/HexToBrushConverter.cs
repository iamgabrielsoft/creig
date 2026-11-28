using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;
using CreigPlay.Core.Models;

namespace CreigPlay.Converters;

public sealed class HexToBrushConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is string hex && ColorRgba.TryParseHex(hex, out var parsed))
        {
            return new SolidColorBrush(System.Windows.Media.Color.FromArgb(parsed.A, parsed.R, parsed.G, parsed.B));
        }

        return System.Windows.Media.Brushes.White;
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) =>
        value is SolidColorBrush brush ? brush.Color.ToString() : "#FFFFFFFF";
}
