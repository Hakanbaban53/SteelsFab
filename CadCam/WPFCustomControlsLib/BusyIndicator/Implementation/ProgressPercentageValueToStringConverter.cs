using System;
using System.Globalization;
using System.Windows.Data;

namespace SteelsCAM.CadCam.WPFCustomControlsLib.BusyIndicator.Implementation;

[ValueConversion(typeof(double), typeof(string))]
public class ProgressPercentageValueToStringConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (((double)value).Equals(0.0))
		{
			return string.Empty;
		}
		double num = (double)value / 100.0;
		return $"{num:0.00%}";
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		return value;
	}
}
