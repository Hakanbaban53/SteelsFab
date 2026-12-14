using System;
using System.Drawing;
using System.Globalization;
using System.Windows.Data;

namespace SteelsCAM.CadCam.Converters;

public class StringToFontFamilyConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (value == null)
		{
			return null;
		}
		if (value is FontFamily)
		{
			FontFamily fontFamily = value as FontFamily;
			return fontFamily.Name;
		}
		return null;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (value == null)
		{
			return string.Empty;
		}
		return new FontFamily(value.ToString());
	}
}
