using System;
using System.Globalization;
using System.Windows.Data;

namespace SteelsCAM.CadCam.WPFCustomControlsLib.ZoomControl.Converters;

public class DoubleToLog10Converter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		double d = (double)value;
		return Math.Log10(d);
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		double y = (double)value;
		return Math.Pow(10.0, y);
	}
}
