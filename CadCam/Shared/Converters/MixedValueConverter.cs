using SteelsCAM.CadCam.Shared.Core;
using System;
using System.Globalization;
using Avalonia.Data.Converters;
using SteelsCAM.Localization;

namespace SteelsCAM.CadCam.Shared.Converters
{
    internal sealed class MixedValueConverter : IValueConverter
    {
        internal static string Label => LocalizedText.GetRequired("Common.MixedValues");

        public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            return value is TextToolInputDataParameter.VARIES ? Label : value;
        }

        public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            return value is string text && text == Label ? TextToolInputDataParameter.VARIES : value;
        }
    }
}
