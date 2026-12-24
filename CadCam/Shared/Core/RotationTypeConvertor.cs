using System;
using System.ComponentModel;
using System.Globalization;

namespace SteelsCAM.CadCam.Shared.Core
{
    internal class RotationTypeConvertor : ExpandableObjectConverter
    {
        public override bool CanConvertTo(ITypeDescriptorContext? context, Type? destinationType)
        {
            return destinationType == typeof(Rotation) || base.CanConvertTo(context, destinationType);
        }

        public override object? ConvertTo(ITypeDescriptorContext? context, CultureInfo? culture, object? value, Type destinationType)
        {
            return base.ConvertTo(context, culture, value, destinationType);
        }
    }
}
