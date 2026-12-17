using System.Globalization;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Media;
using SteelsCAM.CadCam;

namespace SteelsCAM.Desktop;

public partial class ToolPathCuttingPathStrategyWindow : Window
{
	private CommonEnums.CuttingPathStragtegyMode cuttingPathStragtegyMode_0 = CommonEnums.CuttingPathStragtegyMode.Cancel;

	public ToolPathCuttingPathStrategyWindow()
	{
		InitializeComponent();
		FlowDirection = CultureInfo.CurrentUICulture.TextInfo.IsRightToLeft ? FlowDirection.RightToLeft : FlowDirection.LeftToRight;
		DialogHelper.ApplyDialogResources(this, "toolpathcuttingpathstrategywindow");
		rbtnApplyForThisSheetOnly.IsChecked = true;
	}

	public static CommonEnums.CuttingPathStragtegyMode GetSelectedStrategyOperationMode(Window owner)
	{
		ToolPathCuttingPathStrategyWindow toolPathCuttingPathStrategyWindow = new ToolPathCuttingPathStrategyWindow();
		DialogHelper.ShowOwnedAvaloniaDialog(owner, toolPathCuttingPathStrategyWindow);
		return toolPathCuttingPathStrategyWindow.cuttingPathStragtegyMode_0;
	}

	private void btnApply_Click(object sender, RoutedEventArgs e)
	{
		cuttingPathStragtegyMode_0 = (!(rbtnApplyForThisSheetOnly.IsChecked ?? false)) ? CommonEnums.CuttingPathStragtegyMode.AllSheetsmarkThenCut : CommonEnums.CuttingPathStragtegyMode.AllShapeMarkThenCut;
		Close();
	}

	private void btnCancel_Click(object sender, RoutedEventArgs e)
	{
		Close();
	}
}
