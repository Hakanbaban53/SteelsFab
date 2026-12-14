using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;

namespace SteelsCAM.CadCam.WPFDrawingHelperForms;

public partial class FrmCAMShapeErrorDialog : Window
{
	public bool IsOkClicked { get; private set; }

	public FrmCAMShapeErrorDialog()
	{
		InitializeComponent();
		DialogHelper.ApplyDialogResources(this, "frmcamshapeerrordialog");
	}

	private void btnNo_Click(object sender, RoutedEventArgs e) => Close();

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
