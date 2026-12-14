using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Styling;

namespace SteelsCAM.CadCam.WPFDrawingHelperForms;

public partial class OuterCuttingStrategySettings : UserControl
{
	private readonly RadioButton[] strategies;
	private readonly RadioButton[] directions;

	public OuterCuttingStrategySettings()
	{
		InitializeComponent();
		strategies = [rbtnOuterStrategy1, rbtnOuterStrategy2, rbtnOuterStrategy3, rbtnOuterStrategy4];
		directions = [rbOuterXPlusYPlus, rbOuterXPlusYMinus, rbOuterXMinusYPlus, rbOuterXMinusYMinus];
		Loaded += (_, _) => RefreshPreview();
		Unloaded += (_, _) => ThemeIcon.Release(imgStretegy);
		ActualThemeVariantChanged += (_, _) => RefreshPreview();
	}

	private void StrategyChanged(object sender, RoutedEventArgs e)
	{
		if (sender is RadioButton { IsChecked: true })
			RefreshPreview();
	}

	private void RefreshPreview()
	{
		if (IsLoaded)
			ThemeIcon.UpdateStrategyPreview(imgStretegy, "CuttingStrategy", strategies, directions, ActualThemeVariant == ThemeVariant.Dark);
	}

	private void SelectRadio(object sender, PointerPressedEventArgs e)
	{
		if (sender is Control { Tag: RadioButton radio } icon && e.GetCurrentPoint(icon).Properties.IsLeftButtonPressed)
			radio.IsChecked = true;
	}
}
