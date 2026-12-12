using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace ProcessAnalyzer.Converters;

public class BoolToFontStyleConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        => (value is true) ? FontStyles.Italic : FontWeights.Normal;

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        => throw new NotSupportedException();
}