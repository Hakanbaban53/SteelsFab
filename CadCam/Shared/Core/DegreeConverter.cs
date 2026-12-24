using System;
using System.ComponentModel;
using System.Globalization;

namespace SteelsCAM.CadCam.Shared.Core
{
    internal class DegreeConverter : TypeConverter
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
                num = Convert.ToSingle(value, numberCulture);
            }
            catch (FormatException innerException)
            {
                throw new FormatException("ROTATION_VALUE_MESSAGE", innerException);
            }
            return num is < -36000.0 or > 36000.0 ? throw new FormatException("ROTATION_VALUE_MESSAGE") : (object)num;
        }

        public override object? ConvertTo(ITypeDescriptorContext? context, CultureInfo? culture, object? value, Type destinationType)
        {
            ArgumentNullException.ThrowIfNull(destinationType);
            CultureInfo numberCulture = culture ?? CultureInfo.CurrentCulture;
            return destinationType == typeof(string)
                ? ((double)Convert.ToSingle(value, numberCulture)).ToString(numberCulture)
                : base.ConvertTo(context, numberCulture, value, destinationType);
        }
    }
}
