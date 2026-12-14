using System;
using System.Globalization;
using System.Windows.Data;

namespace SteelsCAM.CadCam.WPFCustomControlsLib.ZoomControl.Converters;

public class EqualityToBooleanConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		return object.Equals(value, parameter);
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (!(bool)value)
		{
			throw new Exception("EqualityToBooleanConverter: It's false, I won't bind back.");
		}
		return parameter;
	}
}
