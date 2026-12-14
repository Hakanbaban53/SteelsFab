using System;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Markup;

namespace SteelsCAM.CadCam.Converters;

public class InverseBoolConverter : MarkupExtension, IValueConverter
{
	private static InverseBoolConverter inverseBoolConverter_0;

	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (value is bool)
		{
			return !(bool)value;
		}
		return value;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		return value;
	}

	public override object ProvideValue(IServiceProvider serviceProvider)
	{
		return inverseBoolConverter_0 ?? (inverseBoolConverter_0 = new InverseBoolConverter());
	}
}
