using System.Globalization;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Media;
using SteelsCAM.CadCam;

namespace SteelsCAM.Desktop;

public partial class ToolPathDialogWindow : Window
{
	private CommonEnums.SheetOperationMode sheetOperationMode_0 = CommonEnums.SheetOperationMode.Cancel;

	public ToolPathDialogWindow()
	{
		InitializeComponent();
		FlowDirection = CultureInfo.CurrentUICulture.TextInfo.IsRightToLeft ? FlowDirection.RightToLeft : FlowDirection.LeftToRight;
		DialogHelper.ApplyDialogResources(this, "toolpathdialogwindow");
		rbtnApplyForAllSheets.IsChecked = true;
	}

	private void btnApply_Click(object sender, RoutedEventArgs e)
	{
		sheetOperationMode_0 = (!(rbtnApplyForThisSheetOnly.IsChecked ?? false)) ? CommonEnums.SheetOperationMode.All : CommonEnums.SheetOperationMode.Selected;
		Close();
	}

	private void btnCancel_Click(object sender, RoutedEventArgs e)
	{
		Close();
	}

	public static CommonEnums.SheetOperationMode GetSelectedSheetOperationMode(Window owner)
	{
		ToolPathDialogWindow toolPathDialogWindow = new ToolPathDialogWindow();
		DialogHelper.ShowOwnedAvaloniaDialog(owner, toolPathDialogWindow);
		return toolPathDialogWindow.sheetOperationMode_0;
	}
}
