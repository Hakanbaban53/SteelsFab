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
		var background = screen ? CanvasTheme.Background(configuration_0) : configuration_0.BackgroundColor;
		Color Ink(System.Windows.Media.Color color) => FromWpf(screen ? CanvasTheme.Ink(color, background) : color);
		BackgroundColor = FromWpf(background);
		SheetColor = screen ? FromWpf(CanvasTheme.Sheet(background)) : BackgroundColor;
		GridColor = screen ? FromWpf(CanvasTheme.Grid(background)) : Colors.Transparent;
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
		OriginPointColor = Ink(System.Windows.Media.Colors.Red);
	}

	internal IBrush GetStrokeCasing(Color stroke)
	{
		if (!UsesScreenColors || stroke.A < byte.MaxValue)
			return null;
		var rgb = System.Windows.Media.Color.FromRgb(stroke.R, stroke.G, stroke.B);
		return CanvasTheme.Ink(System.Windows.Media.Colors.Black, rgb) == System.Windows.Media.Colors.Black
			? Brushes.Black : Brushes.White;
	}

	private static Color FromWpf(System.Windows.Media.Color color) => Color.FromArgb(color.A, color.R, color.G, color.B);
}
