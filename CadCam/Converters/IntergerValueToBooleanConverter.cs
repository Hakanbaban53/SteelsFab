using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace SteelsCAM.CadCam.Converters;

public class IntergerValueToBooleanConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (value == null)
		{
			return DependencyProperty.UnsetValue;
		}
		int num = (int)value;
		if (num > 0)
		{
			return true;
		}
		return false;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}
