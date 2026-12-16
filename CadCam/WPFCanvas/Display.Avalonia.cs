using System.Collections.Generic;
using Avalonia;
using Avalonia.Media;
using SteelsCAM.CadCam.Directx2D;

namespace SteelsCAM.CadCam.WPFCanvas;

public static class Display
{
	private static readonly object Sync = new();
	private static DisplayColors colors;

	public static Matrix CurrentTransform { get; set; } = Matrix.Identity;

	public static void ResetDrawingColors()
	{
		lock (Sync)
			colors = null;
	}

	public static Color ColorFromEnum(CommonEnums.eDrawingColorType type)
	{
		var current = GetColors();
		return type switch
		{
			CommonEnums.eDrawingColorType.BackgroundColor => current.BackgroundColor,
			CommonEnums.eDrawingColorType.DrawingColor => current.DrawingColor,
			CommonEnums.eDrawingColorType.SelectedObjectColor => current.SelectedObjectColor,
			CommonEnums.eDrawingColorType.MarkingColor => current.MarkingColor,
			CommonEnums.eDrawingColorType.OpenShapeColor => current.OpenShapeColor,
			CommonEnums.eDrawingColorType.ToolPathColor => current.ToolPathColor,
			CommonEnums.eDrawingColorType.RemnantColor => current.RemnantColor,
			CommonEnums.eDrawingColorType.InvalidRemnantColor => current.InvalidRemnantColor,
			CommonEnums.eDrawingColorType.DimensionColor => current.DimensionColor,
			CommonEnums.eDrawingColorType.GuideLineColor => current.GuideLineColor,
			CommonEnums.eDrawingColorType.PiercingHoleColor => current.PiercingHoleColor,
			CommonEnums.eDrawingColorType.BevelPiercingHoleColor => current.BevelPiercingHoleColor,
			CommonEnums.eDrawingColorType.ZeroPiercingHoleColor => current.ZeroPiercingHoleColor,
			CommonEnums.eDrawingColorType.CrossHairLinesColor => current.CrossHairLinesColor,
			CommonEnums.eDrawingColorType.TopBevelColor => current.TopBevelColor,
			CommonEnums.eDrawingColorType.BottomBevelColor => current.BottomBevelColor,
			CommonEnums.eDrawingColorType.CutEdgeColor => current.CutEdgeColor,
			CommonEnums.eDrawingColorType.NotCutEdgeColor => current.NotCutEdgeColor,
			CommonEnums.eDrawingColorType.SnapPointColor => current.SnapPointColor,
			CommonEnums.eDrawingColorType.AcquiredSnapPointColor => current.AcquiredSnapPointColor,
			CommonEnums.eDrawingColorType.TrackLineColor => current.TrackLineColor,
			CommonEnums.eDrawingColorType.LeadInColor => current.LeadInColor,
			CommonEnums.eDrawingColorType.LeadOutColor => current.LeadOutColor,
			CommonEnums.eDrawingColorType.ShadowShape => current.ShadowShapeColor,
			CommonEnums.eDrawingColorType.CommonCutColor => current.CommonCutColor,
			CommonEnums.eDrawingColorType.OriginPointColor => current.OriginPointColor,
			_ => current.DrawingColor
		};
	}

	public static void DrawLine(Point start, Point end, CommonEnums.eDrawingColorType type) { }
	public static void DrawArc(Point start, Point end, double radius, CommonEnums.eArc3PDirection direction, double sweep, CommonEnums.eDrawingColorType type) { }
	public static void DrawPolyLine(IEnumerable<Point> points, CommonEnums.eDrawingColorType type) { }
	public static void DrawCircle(Point center, double radius, CommonEnums.eDrawingColorType type) { }
	public static void DrawEllipse(double radiusX, double radiusY, double centerX, double centerY, double angle, CommonEnums.eDrawingColorType type) { }
	public static void DrawFixedSizeRect(double x, double y, double width, double height, Color color) { }
	public static void DrawRectangle(IEnumerable<Point> points, CommonEnums.eDrawingColorType type) { }
	public static void FillPolygon(IEnumerable<Point> points, CommonEnums.eDrawingColorType type) { }
	public static void FillRectangle(double x, double y, double width, double height, Color color) { }
	public static void FillRectangle(double x, double y, double width, double height, IBrush brush) { }
	public static void DrawGeometryWithOpacity(Geometry geometry, CommonEnums.eDrawingColorType type, string color, double opacity) { }

	private static DisplayColors GetColors()
	{
		if (colors != null)
			return colors;
		lock (Sync)
			return colors ??= new DisplayColors(Configuration.GetConfiguration(), screen: true);
	}
}
