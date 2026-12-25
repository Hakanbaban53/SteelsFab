using SteelsFab.CadCam.Shared.Core;
using System;
using System.Globalization;
using Avalonia.Data;
using Avalonia.Data.Converters;

namespace SteelsFab.CadCam.Shared.Converters
{
    internal class RoundDoubleToThreePrecisionConverter : IValueConverter
    {
        public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            return System.Convert.ToDouble(value, culture).RoundToThreePrecision().ToString(culture);
        }

        public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            return double.TryParse(value as string, NumberStyles.Float, culture, out double number) && double.IsFinite(number)
                ? number : BindingOperations.DoNothing;
        }
    }
}
