using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;
using SteelsCAM.CadCam.CAM.Parts;

namespace SteelsCAM.CadCam.Converters;

public class PartPropertyVisibilityConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (value is SinglePartInfo)
		{
			return Visibility.Visible;
		}
		return Visibility.Hidden;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		return value;
	}
}
