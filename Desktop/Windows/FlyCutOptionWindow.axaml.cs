using System.Globalization;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using SteelsCAM.CadCam;
using SteelsCAM.Localization;

namespace SteelsCAM.Desktop;

public partial class FlyCutOptionWindow : Window
{
	private CommonEnums.FlyCutAxisOption flyCutAxisOption_0 = CommonEnums.FlyCutAxisOption.Cancel;

	public FlyCutOptionWindow()
	{
		InitializeComponent();
		DialogHelper.ApplyDialogResources(this, "flycutoptionwindow");
		Resources["FlyCutTitle"] = LocalizedText.Get("Cam.FlyCutOptions", CultureInfo.CurrentUICulture);
		rbtnXCuttingDirection.IsChecked = true;
	}

	private void imgXCuttingDirection_MouseLeftButtonUp(object sender, PointerReleasedEventArgs e)
	{
		if (e.InitialPressMouseButton == MouseButton.Left)
			rbtnXCuttingDirection.IsChecked = true;
	}

	private void imgYCuttingDirection_MouseLeftButtonUp(object sender, PointerReleasedEventArgs e)
	{
		if (e.InitialPressMouseButton == MouseButton.Left)
			rbtnYCuttingDirection.IsChecked = true;
	}

	public static CommonEnums.FlyCutAxisOption GetSelectedStrategyOperationMode()
	{
		FlyCutOptionWindow flyCutOptionWindow = new FlyCutOptionWindow();
		DialogHelper.ShowAvaloniaDialog(null, flyCutOptionWindow);
		return flyCutOptionWindow.flyCutAxisOption_0;
	}

	private void btnApply_Click(object sender, RoutedEventArgs e)
	{
		flyCutAxisOption_0 = rbtnXCuttingDirection.IsChecked == true
			? CommonEnums.FlyCutAxisOption.XAxisCuttingDirection
			: CommonEnums.FlyCutAxisOption.YAxisCuttingDirection;
		Close();
	}

	private void btnCancel_Click(object sender, RoutedEventArgs e) => Close();

	private void Window_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.Key == Key.Escape)
		{
			e.Handled = true;
			Close();
		}
	}
}
