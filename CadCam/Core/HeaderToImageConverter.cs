using System;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Media.Imaging;

namespace SteelsCAM.CadCam;

[ValueConversion(typeof(string), typeof(bool))]
public class HeaderToImageConverter : IValueConverter
{
	public static HeaderToImageConverter Instance = new HeaderToImageConverter();

	public static string[] AppExtensions = new string[2] { ".dxf", ".ccn" };

	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{

		if (((string)value).Contains("\\"))
		{
			return SvgCommandIcons.Get("diskdrive", 25);
		}
		string[] appExtensions = AppExtensions;
		int num = 0;
		while (true)
		{
			if (num < appExtensions.Length)
			{
				string value2 = appExtensions[num];
				if (((string)value).ToLowerInvariant().Contains(value2))
				{
					break;
				}
				num++;
				continue;
			}
			return SvgCommandIcons.Get("folder", 25);
		}
		Uri uriSource = new Uri("pack://application:,,,/SteelsCAM.CadCam;component/WPFDrawingHelperForms/Images/Logo128.ico");
		return new BitmapImage(uriSource);
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotSupportedException("Cannot convert back");
	}
}
