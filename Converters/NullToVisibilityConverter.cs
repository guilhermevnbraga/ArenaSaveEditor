using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace ArenaSaveEditor.Converters;

public sealed class NullToVisibilityConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        var isInverted = string.Equals(parameter as string, "Invert", StringComparison.OrdinalIgnoreCase);
        var isPresent = value is not null;
        return (isPresent ^ isInverted) ? Visibility.Visible : Visibility.Collapsed;
    }

    public object ConvertBack(object value, Type targetType, object? parameter, CultureInfo culture) =>
        throw new NotSupportedException();
}
