using SteelsCAM.CadCam.Shared.Core;
using System;
using System.Globalization;
using Avalonia.Data.Converters;
using SteelsCAM.CadCam.Shared.Commands;

namespace SteelsCAM.CadCam.Shared.Converters
{
    internal sealed class DrawingInputLockConverter : IValueConverter
    {
        public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            return value is CommandEnums.InputPropertyStatus.Locked;
        }

        public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            throw new NotSupportedException();
        }
    }

    internal sealed class DrawingInputPrecisionConverter : IValueConverter
    {
        public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            return System.Convert.ToDouble(value, culture).RoundToThreePrecision().ToString(culture);
        }

        public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            throw new NotSupportedException();
        }
    }
}
