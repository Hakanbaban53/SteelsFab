using System;
using Avalonia;
using Avalonia.Automation.Peers;
using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Styling;

namespace SteelsCAM.CadCam.WPFDrawingHelperForms;

public sealed class CanvasColorPicker : ColorPicker
{
	public static readonly DirectProperty<CanvasColorPicker, IBrush> PreviewBrushProperty =
		AvaloniaProperty.RegisterDirect<CanvasColorPicker, IBrush>(nameof(PreviewBrush), picker => picker.PreviewBrush);

	private Color canvasBackground;
	private IBrush previewBrush = Brushes.Transparent;

	protected override Type StyleKeyOverride => typeof(ColorPicker);

	public bool IsCanvasBackground { get; set; }

	public IBrush PreviewBrush => previewBrush;

	public CanvasColorPicker()
	{
		ColorChanged += (_, _) => UpdatePreview();
		ActualThemeVariantChanged += (_, _) => UpdatePreview();
	}

	internal Color CanvasBackground
	{
		set
		{
			canvasBackground = value;
			UpdatePreview();
		}
	}

	protected override AutomationPeer OnCreateAutomationPeer() => new ControlAutomationPeer(this);

	private void UpdatePreview()
	{
		var background = CanvasTheme.Background(canvasBackground, ActualThemeVariant == ThemeVariant.Dark);
		var color = IsCanvasBackground ? background : CanvasTheme.Ink(Color, background);
		SetAndRaise(PreviewBrushProperty, ref previewBrush, new SolidColorBrush(color));
	}
}
