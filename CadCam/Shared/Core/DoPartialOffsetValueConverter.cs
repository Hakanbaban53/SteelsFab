using System;
using System.ComponentModel;
using System.Globalization;

namespace SteelsCAM.CadCam
{
    public class DoPartialOffsetValueConverter : TypeConverter
    {
        public override bool CanConvertFrom(ITypeDescriptorContext context, Type sourceType)
        {
            if (!(sourceType == typeof(string)))
            {
                return base.CanConvertFrom(context, sourceType);
            }
            return true;
        }

        public override object ConvertFrom(ITypeDescriptorContext context, CultureInfo culture, object value)
        {
            if (!(value is string))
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
            if (destinationType == typeof(string))
            {
                return Convert.ToBoolean(value).ToString();
            }
            return base.ConvertTo(context, culture, value, destinationType);
        }
    }
}
