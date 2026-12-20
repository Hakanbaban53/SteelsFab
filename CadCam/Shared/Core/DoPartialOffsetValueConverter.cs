using System;
using System.ComponentModel;
using System.Globalization;

namespace SteelsCAM.CadCam
{
    public class DoPartialOffsetValueConverter : TypeConverter
    {
        public override bool CanConvertFrom(ITypeDescriptorContext context, Type sourceType)
        {
            return sourceType == typeof(string) || base.CanConvertFrom(context, sourceType);
        }

        public override object ConvertFrom(ITypeDescriptorContext context, CultureInfo culture, object value)
        {
            if (value is not string)
            {
                return base.ConvertFrom(context, culture, value);
            }
            bool flag;
            try
            {
                flag = Convert.ToBoolean(value);
            }
            catch (FormatException innerException)
            {
                throw new FormatException("INVALID_IS_DEFAULT_OFFSET_BY_VALUE", innerException);
            }
            return flag;
        }

        public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
        {
            if (destinationType == null)
            {
                throw new ArgumentNullException("destinationType");
            }
            return destinationType == typeof(string)
                ? Convert.ToBoolean(value).ToString()
                : base.ConvertTo(context, culture, value, destinationType);
        }
    }
}
