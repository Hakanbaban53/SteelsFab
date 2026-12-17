using System.Globalization;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Media;

namespace SteelsCAM.CadCam.DrawingDialogs;

public partial class FrmLeadInLeadOutValidationErrorDialog : Window
{
	public bool IsOkClicked;

	public FrmLeadInLeadOutValidationErrorDialog()
	{
		InitializeComponent();
		FlowDirection = CultureInfo.CurrentUICulture.TextInfo.IsRightToLeft ? FlowDirection.RightToLeft : FlowDirection.LeftToRight;
		DialogHelper.ApplyDialogResources(this, "frmleadinleadoutvalidationerrordialog");
	}

	private void btnNo_Click(object sender, RoutedEventArgs e)
	{
		IsOkClicked = false;
		Close();
	}

	private void btnYes_Click(object sender, RoutedEventArgs e)
	{
		IsOkClicked = true;
		Close();
	}

	private void Window_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.Key == Key.Escape)
		{
			e.Handled = true;
			btnNo_Click(this, e);
		}
	}

}
