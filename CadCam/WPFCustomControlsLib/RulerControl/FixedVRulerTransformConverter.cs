using System;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;

namespace SteelsCAM.CadCam.WPFCustomControlsLib.RulerControl;

public class FixedVRulerTransformConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		double num = System.Convert.ToDouble(parameter);
		double num2 = (double)value;
		double offsetY = 0.0 - (num2 - num);
		return new TranslateTransform(0.0, offsetY);
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		return value;
	}
}
