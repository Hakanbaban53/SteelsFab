using System;
using System.Globalization;
using Avalonia.Data.Converters;

namespace SteelsCAM.CadCam.Converters
{
    public class DoubleToStringConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            object formatted = method_1(value);
            return formatted is double number ? number.ToString(culture) : formatted;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return method_0(value);
        }

        private static object method_0(object object_0)
        {
            if (object_0 is string)
            {
                return !IsDoubleRealNumber(object_0 as string) ? double.NaN : object_0.ConvertToDoubleSafe().RoundToThreePrecision();
            }
            double num = object_0.ConvertToDoubleSafe().RoundToThreePrecision();
            return !double.IsInfinity(num) && !double.IsNaN(num) ? num : double.NaN;
        }

        private static object method_1(object object_0)
        {
            if (object_0 is string)
            {
                return !IsDoubleRealNumber(object_0 as string) ? MixedValueConverter.Label : object_0.ConvertToDoubleSafe().RoundToThreePrecision();
            }
            double num = object_0.ConvertToDoubleSafe().RoundToThreePrecision();
            return !double.IsInfinity(num) && !double.IsNaN(num) ? num : MixedValueConverter.Label;
        }

        public static bool IsDoubleRealNumber(string string1)
        {
            return double.TryParse(string1, out double result) && !double.IsNaN(result) && !double.IsInfinity(result);
        }
    }
}
