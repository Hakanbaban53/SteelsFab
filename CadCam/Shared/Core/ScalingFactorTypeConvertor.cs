using System;
using System.ComponentModel;
using System.Globalization;
using System.Threading;

namespace SteelsCAM.CadCam
{
    public class ScalingFactorTypeConvertor : ExpandableObjectConverter
    {
        public override bool CanConvertTo(ITypeDescriptorContext context, Type destinationType)
        {
            if (destinationType == typeof(ScalingFactor))
            {
                return true;
            }
            return base.CanConvertTo(context, destinationType);
        }

        public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
        {
            return base.ConvertTo(context, Thread.CurrentThread.CurrentUICulture, value, destinationType);
        }
    }
}
