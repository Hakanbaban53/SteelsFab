using System;
using System.ComponentModel;
using System.Globalization;
using System.Threading;

namespace SteelsCAM.CadCam
{
    public class DegreeConverter : TypeConverter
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
                num = Convert.ToSingle(value, Thread.CurrentThread.CurrentUICulture);
            }
            catch (FormatException innerException)
            {
                throw new FormatException("ROTATION_VALUE_MESSAGE", innerException);
            }
            if (num < -36000.0 || num > 36000.0)
            {
                throw new FormatException("ROTATION_VALUE_MESSAGE");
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
                return ((double)Convert.ToSingle(value, Thread.CurrentThread.CurrentUICulture)).ToString();
            }
            return base.ConvertTo(context, Thread.CurrentThread.CurrentUICulture, value, destinationType);
        }
    }
}
