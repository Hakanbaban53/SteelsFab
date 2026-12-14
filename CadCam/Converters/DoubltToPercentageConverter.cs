using System;
using System.Globalization;
using System.Windows.Data;

namespace SteelsCAM.CadCam.Converters;

public class DoubltToPercentageConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		return value.ConvertToDoubleSafe().ToPercentage(2);
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		return double.Parse(value.ToString());
	}
}
