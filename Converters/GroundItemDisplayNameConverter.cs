using System.Globalization;
using System.Text;
using System.Windows.Data;
using ArenaSaveEditor.Models;

namespace ArenaSaveEditor.Converters;

/// <summary>
/// Builds an item's display name from <see cref="MaterialType"/> and
/// <see cref="WeaponType"/> (used via MultiBinding in the master list and the edit
/// form header). Items with a WeaponType not yet mapped by reverse engineering
/// (TES_ARENA_SAVE_EDITOR.md §9, item 1) have no name derivable from the enums —
/// falls back to a readable placeholder instead of an empty string.
/// </summary>
public sealed class GroundItemDisplayNameConverter : IMultiValueConverter
{
    public object Convert(object[] values, Type targetType, object? parameter, CultureInfo culture)
    {
        if (values.Length < 2 || values[0] is not MaterialType material || values[1] is not WeaponType weaponType)
        {
            return "Common Item";
        }

        if (weaponType == WeaponType.Unknown)
        {
            return "Common Item";
        }

        var hasMaterialPrefix = material is not (MaterialType.Iron or MaterialType.IronWeaponSentinel);
        var weaponName = InsertSpacesBeforeCapitals(weaponType.ToString());

        return hasMaterialPrefix ? $"{material} {weaponName}" : weaponName;
    }

    public object[] ConvertBack(object value, Type[] targetTypes, object? parameter, CultureInfo culture) =>
        throw new NotSupportedException();

    private static string InsertSpacesBeforeCapitals(string value)
    {
        var builder = new StringBuilder(value.Length + 4);
        for (var i = 0; i < value.Length; i++)
        {
            if (i > 0 && char.IsUpper(value[i]))
            {
                builder.Append(' ');
            }
            builder.Append(value[i]);
        }
        return builder.ToString();
    }
}
