using System;
using System.Globalization;
using System.Windows.Data;

namespace SteelsCAM.Desktop;

public class TabPanelMinHeightConverter : IMultiValueConverter
{
	public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
	{
		double num = 0.0;
		foreach (object obj in values)
		{
			if (obj is double)
			{
				num = Math.Max(num, (double)obj);
			}
		}
		double result = 0.0;
		if (parameter != null && double.TryParse(parameter.ToString(), out result))
		{
			return num - result;
		}
		return num;
	}

	public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}
