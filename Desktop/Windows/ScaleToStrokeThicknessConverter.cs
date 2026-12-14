using System;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;

namespace SteelsCAM.Desktop;

[ValueConversion(typeof(ScaleTransform), typeof(double))]
public class ScaleToStrokeThicknessConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		return parameter;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		return value;
	}
}
