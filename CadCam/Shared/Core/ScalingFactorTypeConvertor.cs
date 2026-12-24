using System;
using System.ComponentModel;
using System.Globalization;
using System.Threading;

namespace SteelsCAM.CadCam.Shared.Core
{
    internal class ScalingFactorTypeConvertor : ExpandableObjectConverter
    {
        public override bool CanConvertTo(ITypeDescriptorContext? context, Type? destinationType)
        {
            return destinationType == typeof(ScalingFactor) || base.CanConvertTo(context, destinationType);
        }

        public override object? ConvertTo(ITypeDescriptorContext? context, CultureInfo? culture, object? value, Type destinationType)
        {
            return base.ConvertTo(context, Thread.CurrentThread.CurrentUICulture, value, destinationType);
        }
    }
}
