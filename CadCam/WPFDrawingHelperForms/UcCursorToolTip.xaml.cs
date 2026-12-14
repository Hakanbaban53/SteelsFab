using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;

namespace SteelsCAM.CadCam.WPFDrawingHelperForms;

public partial class UcCursorToolTip : UserControl, IComponentConnector
{
	private bool bool_0;

	public UcCursorToolTip()
	{
		InitializeComponent();
		method_0();
	}

	public void SetToolTip(string string_0)
	{
		labelToolTip.Content = string_0.Trim();
		labelToolTip.Visibility = Visibility.Visible;
	}

	private void method_0()
	{
		labelToolTip.Margin = new Thickness(10.0, 10.0, 0.0, 0.0);
	}
}
