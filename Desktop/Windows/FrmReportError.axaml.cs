using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Input;
using SteelsCAM.CadCam.Logging;

using SteelsCAM.CadCam;

namespace SteelsCAM.Desktop;

public partial class FrmReportError : Window
{
	public FrmReportError()
	{
		InitializeComponent();
		DialogHelper.ApplyDialogResources(this, "frmreporterror");
		AddHandler(KeyDownEvent, method_1, RoutingStrategies.Tunnel);
	}

	private void btnNext_Click(object sender, RoutedEventArgs e)
	{
		Close();
		ReportErrorHelper.ReportError(txtErrorDesc.Text);
	}

	private void btnCancel_Click(object sender, RoutedEventArgs e) => Close();

	private void WindowBase_Loaded(object sender, RoutedEventArgs e)
	{
		txtErrorDesc.Focus();
	}

	private void method_1(object sender, KeyEventArgs e)
	{
		if (e.Key == Key.Escape)
		{
			e.Handled = true;
			Close();
		}
	}
}
