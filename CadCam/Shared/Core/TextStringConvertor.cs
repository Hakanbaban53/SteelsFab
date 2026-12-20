using System;
using System.ComponentModel;
using System.Globalization;

namespace SteelsCAM.CadCam
{
    public class TextStringConvertor : TypeConverter
    {
        public override bool CanConvertFrom(ITypeDescriptorContext context, Type sourceType)
        {
            return sourceType == typeof(string) || base.CanConvertFrom(context, sourceType);
        }

        public override object ConvertFrom(ITypeDescriptorContext context, CultureInfo culture, object value)
        {
            return value is not string ? base.ConvertFrom(context, culture, value) : Convert.ToString(value);
        }

        public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
        {
            if (destinationType == null)
            {
                throw new ArgumentNullException("destinationType");
            }
            return !(destinationType == typeof(string)) ? base.ConvertTo(context, culture, value, destinationType) : Convert.ToString(value);
        }
    }
}
