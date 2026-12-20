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

        private object method_0(object object_0)
        {
            if (object_0 is string)
            {
                if (!IsDoubleRealNumber(object_0 as string))
                {
                    return double.NaN;
                }
                return object_0.ConvertToDoubleSafe().RoundToThreePrecision();
            }
            double num = object_0.ConvertToDoubleSafe().RoundToThreePrecision();
            if (!double.IsInfinity(num) && !double.IsNaN(num))
            {
                return num;
            }
            return double.NaN;
        }

        private object method_1(object object_0)
        {
            if (object_0 is string)
            {
                if (!IsDoubleRealNumber(object_0 as string))
                {
                    return MixedValueConverter.Label;
                }
                return object_0.ConvertToDoubleSafe().RoundToThreePrecision();
            }
            double num = object_0.ConvertToDoubleSafe().RoundToThreePrecision();
            if (!double.IsInfinity(num) && !double.IsNaN(num))
            {
                return num;
            }
            return MixedValueConverter.Label;
        }

        public bool IsDoubleRealNumber(string string_1)
        {
            if (double.TryParse(string_1, out double result) && !double.IsNaN(result))
            {
                return !double.IsInfinity(result);
            }
            return false;
        }
    }
}
