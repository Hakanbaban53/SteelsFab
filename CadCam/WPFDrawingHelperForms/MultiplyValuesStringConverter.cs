using System;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows.Data;

namespace SteelsCAM.CadCam.WPFDrawingHelperForms;

public class MultiplyValuesStringConverter : IMultiValueConverter
{
	[CompilerGenerated]
	private static Func<double, double, double> func_0;

	public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
	{
		try
		{
			double[] source = values.Cast<double>().ToArray();
			return source.Aggregate((double double_0, double double_1) => double_0 * double_1).ToString();
		}
		catch (Exception)
		{
			return string.Empty;
		}
	}

	public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}

	[CompilerGenerated]
	private static double smethod_0(double double_0, double double_1)
	{
		return double_0 * double_1;
	}
}
