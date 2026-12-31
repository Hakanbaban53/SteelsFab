using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Diagnostics.CodeAnalysis;

namespace SteelsFab.CadCam.Shared.Core
{
    internal class OrderedPropertyObjectConverter : ExpandableObjectConverter
    {
        [RequiresUnreferencedCode("Use GetPropertiesFromRegisteredType for trimmed applications.")]
        public override PropertyDescriptorCollection GetProperties(ITypeDescriptorContext? context, object value, Attribute[]? attributes)
        {
            List<PropertyDescriptor> list = [.. TypeDescriptor.GetPropertiesFromRegisteredType(value).Cast<PropertyDescriptor>()];
            list = [.. list.OrderBy(propertyDescriptor => propertyDescriptor.Attributes.OfType<PropertyOrderAttribute>().FirstOrDefault()?.Order ?? int.MaxValue)];
            return new NoneSortingPropertyDescriptorCollection([.. list]);
        }

    }
}
