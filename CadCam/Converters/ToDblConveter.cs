using System;
using System.Globalization;
using System.Windows.Data;

namespace SteelsCAM.CadCam.Converters;

public class ToDblConveter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		string s = value.ToString();
		double result = 0.0;
		double.TryParse(s, out result);
		return result;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}
