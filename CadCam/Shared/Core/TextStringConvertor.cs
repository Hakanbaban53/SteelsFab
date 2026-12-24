using System;
using System.ComponentModel;
using System.Globalization;

namespace SteelsCAM.CadCam.Shared.Core
{
    internal class TextStringConvertor : TypeConverter
    {
        public override bool CanConvertFrom(ITypeDescriptorContext? context, Type sourceType)
        {
            return sourceType == typeof(string) || base.CanConvertFrom(context, sourceType);
        }

        public override object? ConvertFrom(ITypeDescriptorContext? context, CultureInfo? culture, object value)
        {
            return value is not string text ? base.ConvertFrom(context, culture, value) : text;
        }

        public override object? ConvertTo(ITypeDescriptorContext? context, CultureInfo? culture, object? value, Type destinationType)
        {
            ArgumentNullException.ThrowIfNull(destinationType);
            return destinationType == typeof(string) ? Convert.ToString(value, culture)! : base.ConvertTo(context, culture, value, destinationType);
        }
    }
}
