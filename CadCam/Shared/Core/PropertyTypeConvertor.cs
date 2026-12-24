using System;
using System.ComponentModel;
using System.ComponentModel.Design.Serialization;

namespace SteelsCAM.CadCam.Shared.Core
{
    internal class PropertyTypeConvertor : ExpandableObjectConverter
    {
        public override bool CanConvertFrom(ITypeDescriptorContext? context, Type sourceType)
        {
            return sourceType == typeof(string) || base.CanConvertFrom(context, sourceType);
        }

        public override bool CanConvertTo(ITypeDescriptorContext? context, Type? destinationType)
        {
            return destinationType == typeof(InstanceDescriptor) || base.CanConvertTo(context, destinationType);
        }
    }
}
