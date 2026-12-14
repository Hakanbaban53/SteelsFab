using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;
using System.Windows.Media;

namespace SteelsCAM.CadCam;

public sealed class CanvasColorPreviewConverter : IMultiValueConverter
{
	public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
	{
		if (values.Length != 3 || values[0] is not Color color || values[1] is not Color background || values[2] is not bool dark)
		{
			return DependencyProperty.UnsetValue;
		}

		var screenBackground = CanvasTheme.Background(background, dark);
		return new SolidColorBrush(parameter as string == "Background" ? screenBackground : CanvasTheme.Ink(color, screenBackground));
	}

	public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture) =>
		throw new NotSupportedException();
}
