using System;
using System.Globalization;
using Avalonia.Data.Converters;

namespace SteelsCAM.CadCam.Converters
{
    public class EnumToStringConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value == null)
            {
                return null;
            }
            if (targetType.IsEnum)
            {
                return Enum.Parse(targetType, value.ToString(), ignoreCase: true);
            }
            if (value.GetType().IsEnum)
            {
                return value.ToString();
            }
            return null;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return Convert(value, targetType, parameter, culture);
        }
    }
}
