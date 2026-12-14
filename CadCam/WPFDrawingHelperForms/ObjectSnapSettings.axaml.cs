using System;
using Avalonia.Automation.Peers;
using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Styling;

namespace SteelsCAM.CadCam.WPFDrawingHelperForms;

public partial class ObjectSnapSettings : UserControl
{
	private Color canvasBackground;

	public ObjectSnapSettings()
	{
		InitializeComponent();
		ConnectPreview(cpSnapPointColor, snapPointPreview);
		ConnectPreview(cpAcquiredSnapPointColor, acquiredSnapPointPreview);
		ConnectPreview(cpTrackLineColor, trackLinePreview);
	}

	internal Color CanvasBackground
	{
		set
		{
			canvasBackground = value;
			UpdatePreview(cpSnapPointColor, snapPointPreview);
			UpdatePreview(cpAcquiredSnapPointColor, acquiredSnapPointPreview);
			UpdatePreview(cpTrackLineColor, trackLinePreview);
		}
	}

	private void ConnectPreview(ColorPicker picker, Border preview)
	{
		picker.ColorChanged += (_, _) => UpdatePreview(picker, preview);
		picker.ActualThemeVariantChanged += (_, _) => UpdatePreview(picker, preview);
		UpdatePreview(picker, preview);
	}

	private void UpdatePreview(ColorPicker picker, Border preview)
	{
		var background = CanvasTheme.Background(canvasBackground, picker.ActualThemeVariant == ThemeVariant.Dark);
		preview.Background = new SolidColorBrush(CanvasTheme.Ink(picker.Color, background));
	}
}

public sealed class CanvasColorPicker : ColorPicker
{
	protected override Type StyleKeyOverride => typeof(ColorPicker);

	protected override AutomationPeer OnCreateAutomationPeer() => new ControlAutomationPeer(this);
}
