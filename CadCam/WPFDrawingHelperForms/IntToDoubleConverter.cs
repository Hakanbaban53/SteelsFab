using System;
using System.Globalization;
using System.Windows.Data;

namespace SteelsCAM.CadCam.WPFDrawingHelperForms;

public class IntToDoubleConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (value == null)
		{
			return 0.0;
		}
		return double.Parse(value.ToString());
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}
