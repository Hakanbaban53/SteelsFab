using Avalonia.Controls;
using Avalonia.Interactivity;
using SteelsCAM.CadCam;

namespace SteelsCAM.Desktop;

public partial class ToolPathDialogWindow : Window
{
	private CommonEnums.SheetOperationMode sheetOperationMode_0 = CommonEnums.SheetOperationMode.Cancel;

	public ToolPathDialogWindow()
	{
		InitializeComponent();
		DialogHelper.ApplyDialogResources(this, "toolpathdialogwindow");
		rbtnApplyForAllSheets.IsChecked = true;
	}

	private void btnApply_Click(object sender, RoutedEventArgs e)
	{
		sheetOperationMode_0 = ((!(rbtnApplyForThisSheetOnly.IsChecked ?? false)) ? CommonEnums.SheetOperationMode.All : CommonEnums.SheetOperationMode.Selected);
		Close();
	}

	private void btnCancel_Click(object sender, RoutedEventArgs e)
	{
		Close();
	}

	public static CommonEnums.SheetOperationMode GetSelectedSheetOperationMode(System.Windows.Window owner)
	{
		ToolPathDialogWindow toolPathDialogWindow = new ToolPathDialogWindow();
		DialogHelper.ShowAvaloniaDialog(owner, toolPathDialogWindow);
		return toolPathDialogWindow.sheetOperationMode_0;
	}
}
