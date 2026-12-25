using System;
using System.ComponentModel;
using System.Globalization;
using SteelsFab.CommonResources.Properties;

namespace SteelsFab.CadCam.Shared.Core
{
    internal class SidesConvertor : TypeConverter
    {
        public override bool CanConvertFrom(ITypeDescriptorContext? context, Type sourceType)
        {
            return sourceType == typeof(string) || base.CanConvertFrom(context, sourceType);
        }

        public override object? ConvertFrom(ITypeDescriptorContext? context, CultureInfo? culture, object value)
        {
            CultureInfo numberCulture = culture ?? CultureInfo.CurrentCulture;
            if (value is not string)
            {
                return base.ConvertFrom(context, numberCulture, value);
            }
            int num;
            try
            {
                num = Convert.ToInt32(value, numberCulture);
            }
            catch (FormatException innerException)
            {
                throw new FormatException(LegacyDrawingText.InvalidSideCount, innerException);
            }
            return num is <= 2 or > 360 ? throw new FormatException("SIDES_VALUE_MESSAGE") : (object)num;
        }

        public override object? ConvertTo(ITypeDescriptorContext? context, CultureInfo? culture, object? value, Type destinationType)
        {
            ArgumentNullException.ThrowIfNull(destinationType);
            CultureInfo numberCulture = culture ?? CultureInfo.CurrentCulture;
            return destinationType == typeof(string)
                ? Convert.ToInt32(value, numberCulture).ToString(numberCulture)
                : base.ConvertTo(context, numberCulture, value, destinationType);
        }
    }
}
