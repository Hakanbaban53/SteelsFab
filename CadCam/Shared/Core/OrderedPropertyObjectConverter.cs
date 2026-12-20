using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;

namespace SteelsCAM.CadCam
{
    public class OrderedPropertyObjectConverter : ExpandableObjectConverter
    {
        public override PropertyDescriptorCollection GetProperties(ITypeDescriptorContext context, object value, Attribute[] attributes)
        {
            List<PropertyDescriptor> list = new();
            foreach (PropertyDescriptor property in base.GetProperties(context, value, attributes))
            {
                list.Add(property);
            }
            list = list.OrderBy((PropertyDescriptor propertyDescriptor_0) => propertyDescriptor_0.Attributes.OfType<Attribute0>().FirstOrDefault()?.Int32_0 ?? int.MaxValue).ToList();
            return new NoneSortingPropertyDescriptorCollection(list.ToArray());
        }

    }
}
