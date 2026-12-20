using System;
using System.ComponentModel;
using System.Globalization;
using System.Threading;
using SteelsCAM.CommonResources.Properties;

namespace SteelsCAM.CadCam
{
    public class SidesConvertor : TypeConverter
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
            int num;
            try
            {
                num = Convert.ToInt32(value, Thread.CurrentThread.CurrentUICulture);
            }
            catch (FormatException innerException)
            {
                throw new FormatException(Resources.SIDES_VALUE_MESSAGE, innerException);
            }
            if (num <= 2 || num > 360)
            {
                throw new FormatException("SIDES_VALUE_MESSAGE");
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
                return Convert.ToInt32(value, Thread.CurrentThread.CurrentUICulture).ToString();
            }
            return base.ConvertTo(context, Thread.CurrentThread.CurrentUICulture, value, destinationType);
        }
    }
}
