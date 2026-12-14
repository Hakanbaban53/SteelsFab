using System;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;

namespace SteelsCAM.Desktop;

[ValueConversion(typeof(ScaleTransform), typeof(Transform))]
public class InverseTransformConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		ScaleTransform scaleTransform = (ScaleTransform)value;
		Transform transform = scaleTransform.Inverse as Transform;
		if (transform == null)
		{
			transform = Transform.Identity;
		}
		if (parameter is TransformGroup transformGroup)
		{
			transformGroup.Children[1] = transform;
			return transformGroup;
		}
		return Transform.Identity;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		return value;
	}
}
