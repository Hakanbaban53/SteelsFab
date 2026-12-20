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
            return sourceType == typeof(string) || base.CanConvertFrom(context, sourceType);
        }

        public override object ConvertFrom(ITypeDescriptorContext context, CultureInfo culture, object value)
        {
            if (value is not string)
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
            return num is <= 2 or > 360 ? throw new FormatException("SIDES_VALUE_MESSAGE") : (object)num;
        }

        public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
        {
            if (destinationType == null)
            {
                throw new ArgumentNullException("destinationType");
            }
            return destinationType == typeof(string)
                ? Convert.ToInt32(value, Thread.CurrentThread.CurrentUICulture).ToString()
                : base.ConvertTo(context, Thread.CurrentThread.CurrentUICulture, value, destinationType);
        }
    }
}
