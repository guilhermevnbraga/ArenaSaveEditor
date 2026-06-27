using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace ArenaSaveEditor.Converters;

/// <summary>
/// Converte qualquer referência para <see cref="Visibility"/>: não-nula vira
/// <see cref="Visibility.Visible"/>, nula vira <see cref="Visibility.Collapsed"/>.
/// Passe <c>ConverterParameter=Invert</c> para inverter (útil no estado "nada selecionado").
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
