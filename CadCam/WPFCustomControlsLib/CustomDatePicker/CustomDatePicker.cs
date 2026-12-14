using System.Windows;
using System.Windows.Controls;

namespace SteelsCAM.CadCam.WPFCustomControlsLib.CustomDatePicker;

public class CustomDatePicker : DatePicker
{
	static CustomDatePicker()
	{
		FrameworkElement.DefaultStyleKeyProperty.OverrideMetadata(typeof(CustomDatePicker), new FrameworkPropertyMetadata(typeof(CustomDatePicker)));
	}
}
