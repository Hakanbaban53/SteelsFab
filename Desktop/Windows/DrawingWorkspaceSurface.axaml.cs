using Avalonia.Automation;
using Avalonia.Controls;
using SteelsCAM.CadCam.Directx2D;
using SteelsCAM.CadCam.WPFCustomControlsLib.RulerControl;

namespace SteelsCAM.Desktop;

public sealed partial class DrawingWorkspaceSurface : UserControl
{
	public DrawingWorkspaceSurface() => InitializeComponent();

	internal void SetSurfaces(WPFCadCanvasDirect2D cad, WPFCamCanvasDirect2D cam,
		RulerControl horizontalRuler, RulerControl verticalRuler)
	{
		AutomationProperties.SetAutomationId(cad, "cadCanvasDx");
		AutomationProperties.SetAutomationId(cam, "camCanvasDx");
		CadSurface.Content = cad;
		CamSurface.Content = cam;
		HorizontalRuler.Content = horizontalRuler;
		VerticalRuler.Content = verticalRuler;
	}

	internal void SetMode(bool cam)
	{
		CadDockPanel.IsVisible = !cam;
		CamDockPanel.IsVisible = cam;
	}

	internal void SetRulerSize(double size)
	{
		HorizontalRuler.Height = size;
		VerticalRuler.Width = size;
	}

	internal void SetRulersVisible(bool visible)
	{
		HorizontalRuler.IsVisible = visible;
		VerticalRuler.IsVisible = visible;
	}
}
