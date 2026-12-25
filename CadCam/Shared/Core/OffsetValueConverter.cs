using System;
using System.ComponentModel;
using System.Globalization;

namespace SteelsFab.CadCam.Shared.Core
{
    internal class OffsetValueConverter : TypeConverter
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
            double num;
            try
            {
                num = Convert.ToDouble(value, numberCulture);
            }
            catch (FormatException innerException)
            {
                throw new FormatException("ROTATION_VALUE_MESSAGE", innerException);
            }
            return num < 0.0 ? throw new FormatException("INVALID_OFFSET_BY_VALUE") : (object)num;
        }

        public override object? ConvertTo(ITypeDescriptorContext? context, CultureInfo? culture, object? value, Type destinationType)
        {
            ArgumentNullException.ThrowIfNull(destinationType);
            CultureInfo numberCulture = culture ?? CultureInfo.CurrentCulture;
            return destinationType == typeof(string)
                ? Convert.ToDouble(value, numberCulture).ToString(numberCulture)
                : base.ConvertTo(context, numberCulture, value, destinationType);
        }
    }
}
