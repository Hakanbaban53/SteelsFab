using System;
using System.ComponentModel;
using System.Globalization;
using System.Threading;

namespace SteelsCAM.CadCam
{
    public class XyConverter : TypeConverter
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
            double num;
            try
            {
                num = (double)Convert.ToDecimal(value, Thread.CurrentThread.CurrentUICulture);
            }
            catch (FormatException innerException)
            {
                throw new FormatException("SCALLING_VALUE_MESSAGE", innerException);
            }
            return num is < 0.0 or > 100.0 ? throw new FormatException("SCALLING_VALUE_MESSAGE") : (object)num;
        }

        public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
        {
            if (destinationType == null)
            {
                throw new ArgumentNullException("destinationType");
            }
            return destinationType == typeof(string)
                ? Convert.ToDouble(value, Thread.CurrentThread.CurrentUICulture).ToString()
                : base.ConvertTo(context, Thread.CurrentThread.CurrentUICulture, value, destinationType);
        }
    }
}
