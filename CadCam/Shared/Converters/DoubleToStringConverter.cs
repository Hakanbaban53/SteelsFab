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
            object formatted = Method_1(value);
            return formatted is double number ? number.ToString(culture) : formatted;
        }

        public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            return Method0(value);
        }

        private static double Method0(object? object_0)
        {
            if (object_0 is string text)
            {
                return !IsDoubleRealNumber(text) ? double.NaN : object_0.ConvertToDoubleSafe().RoundToThreePrecision();
            }
            double num = object_0.ConvertToDoubleSafe().RoundToThreePrecision();
            return !double.IsInfinity(num) && !double.IsNaN(num) ? num : double.NaN;
        }

        private static object Method_1(object? object_0)
        {
            if (object_0 is string text)
            {
                return !IsDoubleRealNumber(text) ? MixedValueConverter.Label : object_0.ConvertToDoubleSafe().RoundToThreePrecision();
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
