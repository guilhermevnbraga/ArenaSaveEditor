using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace ArenaSaveEditor.Converters;

/// <summary>
/// Converts any reference to <see cref="Visibility"/>: non-null becomes
/// <see cref="Visibility.Visible"/>, null becomes <see cref="Visibility.Collapsed"/>.
/// Pass <c>ConverterParameter=Invert</c> to invert (useful for the "nothing selected" state).
/// </summary>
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
