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

        private static double ToDouble(object? value)
        {
            if (value is string text)
            {
                return !IsDoubleRealNumber(text) ? double.NaN : value.ConvertToDoubleSafe().RoundToThreePrecision();
            }
            double num = value.ConvertToDoubleSafe().RoundToThreePrecision();
            return !double.IsInfinity(num) && !double.IsNaN(num) ? num : double.NaN;
        }

        private static object ToDisplayValue(object? value)
        {
            if (value is string text)
            {
                return !IsDoubleRealNumber(text) ? MixedValueConverter.Label : value.ConvertToDoubleSafe().RoundToThreePrecision();
            }
            double num = value.ConvertToDoubleSafe().RoundToThreePrecision();
            return !double.IsInfinity(num) && !double.IsNaN(num) ? num : MixedValueConverter.Label;
        }

        public static bool IsDoubleRealNumber(string text)
        {
            return double.TryParse(text, out double result) && !double.IsNaN(result) && !double.IsInfinity(result);
        }
    }
}
