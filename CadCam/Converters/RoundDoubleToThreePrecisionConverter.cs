using System;
using System.Globalization;
using System.Windows.Data;

namespace SteelsCAM.CadCam.Converters;

public class RoundDoubleToThreePrecisionConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		return System.Convert.ToDouble(value).RoundToThreePrecision();
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		return value;
	}
}
