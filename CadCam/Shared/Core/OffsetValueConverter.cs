using System;
using System.ComponentModel;
using System.Globalization;
using System.Threading;

namespace SteelsCAM.CadCam
{
    public class OffsetValueConverter : TypeConverter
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
                return base.ConvertFrom(context, Thread.CurrentThread.CurrentUICulture, value);
            }
            double num;
            try
            {
                num = Convert.ToDouble(value, Thread.CurrentThread.CurrentUICulture);
            }
            catch (FormatException innerException)
            {
                throw new FormatException("ROTATION_VALUE_MESSAGE", innerException);
            }
            if (num < 0.0)
            {
                throw new FormatException("INVALID_OFFSET_BY_VALUE");
            }
            return num;
        }

        public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
        {
            if (destinationType == null)
            {
                throw new ArgumentNullException("destinationType");
            }
            if (destinationType == typeof(string))
            {
                return Convert.ToDouble(value, Thread.CurrentThread.CurrentUICulture).ToString(Thread.CurrentThread.CurrentUICulture);
            }
            return base.ConvertTo(context, Thread.CurrentThread.CurrentUICulture, value, destinationType);
        }
    }
}
