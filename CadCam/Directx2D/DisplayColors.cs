using System.Collections.Generic;
using Avalonia.Media;
using Avalonia.Media.Immutable;

namespace SteelsCAM.CadCam.Directx2D;

public partial class DisplayColors
{
	internal const float ErrorOpacity = 0.5f;
	internal static IBrush ErrorBrush { get; } = new ImmutableSolidColorBrush(Colors.Red, ErrorOpacity);

	private readonly Dictionary<Color, IBrush> brushes = new();
	internal Dictionary<string, IBrush> PartFillBrushes { get; } = new();

	internal bool UsesScreenColors { get; private set; }
	internal Color SheetColor { get; private set; }
	internal Color GridColor { get; private set; }
	internal IBrush SelectedPartFill { get; private set; }

	public Color BackgroundColor { get; private set; }
	public Color DrawingColor { get; private set; }
	public Color SelectedObjectColor { get; private set; }
	public Color MarkingColor { get; private set; }
	public Color OpenShapeColor { get; private set; }
	public Color ToolPathColor { get; private set; }
	public Color RemnantColor { get; private set; }
	public Color InvalidRemnantColor { get; private set; }
	public Color DimensionColor { get; private set; }
	public Color GuideLineColor { get; private set; }
	public Color PiercingHoleColor { get; private set; }
	public Color BevelPiercingHoleColor { get; private set; }
	public Color ZeroPiercingHoleColor { get; private set; }
	public Color CrossHairLinesColor { get; private set; }
	public Color TopBevelColor { get; private set; }
	public Color BottomBevelColor { get; private set; }
	public Color CutEdgeColor { get; private set; }
	public Color NotCutEdgeColor { get; private set; }
	public Color SnapPointColor { get; private set; }
	public Color AcquiredSnapPointColor { get; private set; }
	public Color TrackLineColor { get; private set; }
	public Color LeadInColor { get; private set; }
	public Color LeadOutColor { get; private set; }
	public Color ShadowShapeColor { get; private set; }
	public Color CommonCutColor { get; private set; }
	public Color NodePointBorderColor { get; private set; }
	public Color OriginPointColor { get; private set; }

	private Color ResolveInk(Color configured) => UsesScreenColors ? CanvasTheme.Ink(configured, BackgroundColor) : configured;

	internal IBrush GetStrokeCasing(Color stroke)
	{
		if (!UsesScreenColors || stroke.A < byte.MaxValue)
			return null;
		return CanvasTheme.Ink(Colors.Black, stroke) == Colors.Black ? Brushes.Black : Brushes.White;
	}

	internal IBrush GetBrush(Color color)
	{
		if (!brushes.TryGetValue(color, out var brush))
			brushes.Add(color, brush = new ImmutableSolidColorBrush(color));
		return brush;
	}
}
