using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;

namespace SteelsCAM.CadCam;

public class OrderedPropertyObjectConverter : ExpandableObjectConverter
{
	[CompilerGenerated]
	private static Func<PropertyDescriptor, int> func_0;

	public override PropertyDescriptorCollection GetProperties(ITypeDescriptorContext context, object value, Attribute[] attributes)
	{
		List<PropertyDescriptor> list = new List<PropertyDescriptor>();
		foreach (PropertyDescriptor property in base.GetProperties(context, value, attributes))
		{
			list.Add(property);
		}
		list = list.OrderBy((PropertyDescriptor propertyDescriptor_0) => propertyDescriptor_0.Attributes.OfType<Attribute0>().FirstOrDefault()?.Int32_0 ?? int.MaxValue).ToList();
		return new NoneSortingPropertyDescriptorCollection(list.ToArray());
	}

	[CompilerGenerated]
	private static int smethod_0(PropertyDescriptor propertyDescriptor_0)
	{
		return propertyDescriptor_0.Attributes.OfType<Attribute0>().FirstOrDefault()?.Int32_0 ?? int.MaxValue;
	}
}
