using Avalonia.Media;
using Avalonia.Media.Immutable;

namespace SteelsCAM.CadCam.Directx2D;

public partial class DisplayColors
{
	public DisplayColors(Configuration configuration_0, bool screen = false)
	{
		SetColor(configuration_0, screen);
	}

	public void SetColor(Configuration configuration_0, bool screen = false)
	{
		brushes.Clear();
		UsesScreenColors = screen;
		var configuredBackground = CanvasTheme.ToDrawingColor(configuration_0.BackgroundColor);
		BackgroundColor = screen ? CanvasTheme.Background(configuredBackground, AppTheme.IsDark) : configuredBackground;
		SheetColor = screen ? CanvasTheme.Sheet(BackgroundColor) : BackgroundColor;
		GridColor = screen ? CanvasTheme.Grid(BackgroundColor) : Colors.Transparent;
		Color Ink(System.Windows.Media.Color color) => ResolveInk(CanvasTheme.ToDrawingColor(color));
		DrawingColor = Ink(configuration_0.DrawingColor);
		SelectedObjectColor = Ink(configuration_0.SelectedObjectColor);
		SelectedPartFill = new ImmutableSolidColorBrush(SelectedObjectColor, 0.28);
		MarkingColor = Ink(configuration_0.MarkingColor);
		OpenShapeColor = Ink(configuration_0.OpenShapeColor);
		ToolPathColor = Ink(configuration_0.ToolPathColor);
		RemnantColor = Ink(configuration_0.RemnantColor);
		InvalidRemnantColor = Ink(configuration_0.InvalidRemnantColor);
		DimensionColor = Ink(configuration_0.DimensionColor);
		GuideLineColor = Ink(configuration_0.GuideLineColor);
		PiercingHoleColor = Ink(configuration_0.PiercingHoleColor);
		BevelPiercingHoleColor = Ink(configuration_0.BevelPiercingHoleColor);
		ZeroPiercingHoleColor = Ink(configuration_0.ZeroPiercingHoleColor);
		CrossHairLinesColor = Ink(configuration_0.CrossHairLinesColor);
		TopBevelColor = Ink(configuration_0.TopBevelColor);
		BottomBevelColor = Ink(configuration_0.BottomBevelColor);
		CutEdgeColor = Ink(configuration_0.CutEdgeColor);
		NotCutEdgeColor = Ink(configuration_0.NotCutEdgeColor);
		SnapPointColor = Ink(configuration_0.SnapPointColor);
		AcquiredSnapPointColor = Ink(configuration_0.AcquiredSnapPointColor);
		TrackLineColor = Ink(configuration_0.TrackLineColor);
		LeadInColor = Ink(configuration_0.LeadInColor);
		LeadOutColor = Ink(configuration_0.LeadOutColor);
		ShadowShapeColor = Ink(Common.DefaultShadowShapeColor);
		CommonCutColor = Ink(Common.DefaultCommonCutColor);
		NodePointBorderColor = Ink(Common.DefaultNodePointBorderColor);
		OriginPointColor = ResolveInk(Colors.Red);
	}
}
