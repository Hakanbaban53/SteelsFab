using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;

namespace SteelsFab.CadCam.Shared.Core
{
    internal class OrderedPropertyObjectConverter : ExpandableObjectConverter
    {
        public override PropertyDescriptorCollection GetProperties(ITypeDescriptorContext? context, object value, Attribute[]? attributes)
        {
            List<PropertyDescriptor> list = [.. base.GetProperties(context, value, attributes).Cast<PropertyDescriptor>()];
            list = [.. list.OrderBy(propertyDescriptor_0 => propertyDescriptor_0.Attributes.OfType<PropertyOrderAttribute>().FirstOrDefault()?.Order ?? int.MaxValue)];
            return new NoneSortingPropertyDescriptorCollection([.. list]);
        }

    }
}
