using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;

namespace SteelsCAM.CadCam.WPFDrawingHelperForms;

public partial class FrmLeadInLeadOutValidationErrorDialog : Window
{
	public bool IsOkClicked;

	public FrmLeadInLeadOutValidationErrorDialog()
	{
		InitializeComponent();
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
			btnNo_Click(this, e);
		}
	}

}
