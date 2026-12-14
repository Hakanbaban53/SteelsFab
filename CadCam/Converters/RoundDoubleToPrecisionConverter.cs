using System;
using System.Globalization;
using System.Windows.Data;

namespace SteelsCAM.CadCam.Converters;

public class RoundDoubleToPrecisionConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		double double_ = (double)value;
		int int_ = int.Parse(parameter.ToString());
		return double_.Round(int_);
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		return null;
	}
}
