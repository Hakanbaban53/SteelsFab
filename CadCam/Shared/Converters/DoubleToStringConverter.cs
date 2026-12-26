using SteelsFab.CadCam.Shared.Core;
using System;
using System.Globalization;
using Avalonia.Data.Converters;

namespace SteelsFab.CadCam.Shared.Converters
{
    internal class DoubleToStringConverter : IValueConverter
    {
        public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            object formatted = ToDisplayValue(value);
            return formatted is double number ? number.ToString(culture) : formatted;
        }

        public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            return ToDouble(value);
        }

        private static double ToDouble(object? data3)
        {
            if (data3 is string text)
            {
                return !IsDoubleRealNumber(text) ? double.NaN : data3.ConvertToDoubleSafe().RoundToThreePrecision();
            }
            double num = data3.ConvertToDoubleSafe().RoundToThreePrecision();
            return !double.IsInfinity(num) && !double.IsNaN(num) ? num : double.NaN;
        }

        private static object ToDisplayValue(object? data3)
        {
            if (data3 is string text)
            {
                return !IsDoubleRealNumber(text) ? MixedValueConverter.Label : data3.ConvertToDoubleSafe().RoundToThreePrecision();
            }
            double num = data3.ConvertToDoubleSafe().RoundToThreePrecision();
            return !double.IsInfinity(num) && !double.IsNaN(num) ? num : MixedValueConverter.Label;
        }

        public static bool IsDoubleRealNumber(string string1)
        {
            return double.TryParse(string1, out double result) && !double.IsNaN(result) && !double.IsInfinity(result);
        }
    }
}
