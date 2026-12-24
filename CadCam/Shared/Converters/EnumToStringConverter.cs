using System;
using System.Globalization;
using Avalonia.Data.Converters;

namespace SteelsCAM.CadCam.Shared.Converters
{
    internal class EnumToStringConverter : IValueConverter
    {
        public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            if (value == null)
            {
                return null;
            }

            ArgumentNullException.ThrowIfNull(targetType);
            return targetType.IsEnum
                ? Enum.Parse(targetType, value.ToString() ?? string.Empty, ignoreCase: true)
                : value.GetType().IsEnum ? value.ToString() : (object?)null;
        }

        public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            return Convert(value, targetType, parameter, culture);
        }
    }
}
