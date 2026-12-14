using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Styling;

namespace SteelsCAM.CadCam.WPFDrawingHelperForms;

public partial class InnerCuttingStrategySettings : UserControl
{
	private readonly RadioButton[] strategies;
	private readonly RadioButton[] directions;

	public InnerCuttingStrategySettings()
	{
		InitializeComponent();
		strategies = [rbtnInnerStrategy1, rbtnInnerStrategy2, rbtnInnerStrategy3, rbtnInnerStrategy4, rbtnInnerStrategy5];
		directions = [rbInnerXPlusYPlus, rbInnerXPlusYMinus, rbInnerXMinusYPlus, rbInnerXMinusYMinus];
		Loaded += (_, _) => RefreshPreview();
		Unloaded += (_, _) => ThemeIcon.Release(imgInnerStretegy);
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
			ThemeIcon.UpdateStrategyPreview(imgInnerStretegy, "InnerCuttingStrategy", strategies, directions, ActualThemeVariant == ThemeVariant.Dark);
	}

	private void SelectRadio(object sender, PointerPressedEventArgs e)
	{
		if (sender is Control { Tag: RadioButton radio } icon && e.GetCurrentPoint(icon).Properties.IsLeftButtonPressed)
			radio.IsChecked = true;
	}
}
