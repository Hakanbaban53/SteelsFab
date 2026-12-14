using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;
using SteelsCAM.CadCam.Command;

namespace SteelsCAM.CadCam.Converters;

public class DrawingInputPropertyStatusToVisibilityConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		return (CommandEnums.InputPropertyStatus)value switch
		{
			CommandEnums.InputPropertyStatus.Unlocked => (object)Visibility.Collapsed, 
			CommandEnums.InputPropertyStatus.Locked => Visibility.Visible, 
			_ => Visibility.Collapsed, 
		};
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotSupportedException("Cannot convert back");
	}
}
