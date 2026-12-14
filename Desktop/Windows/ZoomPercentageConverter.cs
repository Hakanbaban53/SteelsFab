using System;
using System.Globalization;
using System.Windows.Data;
using SteelsCAM.CadCam.WPFCustomControlsLib.ZoomControl;

namespace SteelsCAM.Desktop;

[ValueConversion(typeof(double), typeof(double))]
public class ZoomPercentageConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		double num = (double)value;
		return num / ((ZoomControl)parameter).MeasurementFactor;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		double num = (double)value;
		return num * ((ZoomControl)parameter).MeasurementFactor;
	}
}
