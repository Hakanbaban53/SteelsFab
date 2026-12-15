using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using Matrix = Avalonia.Matrix;
using System.Windows.Media;
using SteelsCAM.CadCam.Command;
using SteelsCAM.CadCam.Directx2D;
using SteelsCAM.CadCam.ShapeHelpers;
using SteelsCAM.CommonResources;
using SteelsCAM.DrawingGeometry;
using netDxf;
using netDxf.Entities;
using netDxf.Tables;
using DXFLibrary;
using ProtoBuf;

namespace SteelsCAM.CadCam;

[Serializable]
[ProtoContract(SkipConstructor = true)]
public class TextTool : IDrawObject
{
	[CompilerGenerated]
	private sealed class Class2522
	{
		public CommonEnums.eDrawingColorType eDrawingColorType_0;

		public ICanvas icanvas_0;

		public void method_0(IDrawObject idrawObject_0)
		{
			idrawObject_0.DrawShape(eDrawingColorType_0, icanvas_0);
		}
	}

	public TextParameter TextParam => (TextParameter)ShapeParam;

	public override CommonEnums.eShape ObjectType => CommonEnums.eShape.Text;

	public override int MaxDrawingPoints => 4;

	public override bool IsCloseShape => true;

	private TextTool(TextParameter textParameter_0)
	{
		ShapeParam = new TextParameter(textParameter_0);
	}

	private TextTool(UnitPoint unitPoint_0)
	{
		ShapeParam = new TextParameter(unitPoint_0);
	}

	public static TextTool GetText(TextParameter textParameter_0)
	{
		return new TextTool(textParameter_0);
	}

	public static TextTool GetText(UnitPoint unitPoint_0)
	{
		return new TextTool(unitPoint_0);
	}

	public override string GetInfoAsString()
	{
		return string.Format(CustomResourceManager.GetUIMessage("TEXT") + " : " + CustomResourceManager.GetUIMessage("START_POINT") + "= {0},{1} | " + CustomResourceManager.GetUIMessage("TEXT") + "= {2}", TextParam.FirstPoint.X.RoundToThreePrecision().ToString(Thread.CurrentThread.CurrentUICulture), TextParam.SecondPoint.Y.RoundToThreePrecision().ToString(Thread.CurrentThread.CurrentUICulture), TextParam.Text);
	}

	protected override IDrawObject CloneMembers()
	{
		return GetText(TextParam);
	}

	public override CommonEnums.eDrawObjectMouseDown GetMouseDownDrawingStatus()
	{
		return CommonEnums.eDrawObjectMouseDown.Done;
	}

	public override RectangleF GetRectangle()
	{
		return ScreenUtils.GetRect(TextParam.Points);
	}

	public override Envelope GetEnvelope()
	{
		return ScreenUtils.smethod_4(TextParam.Points);
	}

	public override bool GetPointInShape(ICanvas canvas, UnitPoint point)
	{
		foreach (IDrawObject lstShapePolyLine in TextParam.lstShapePolyLines)
		{
			if (lstShapePolyLine.GetPointInShape(canvas, point))
			{
				return true;
			}
		}
		return false;
	}

	public override int IsHitPoint(ICanvas canvas, UnitPoint PointToCheck)
	{
		PointToEdit = -1;
		int num = 0;
		while (true)
		{
			if (num < ShapeParam.Points.Length)
			{
				if (CircleHelper.CircleHitPoint(ShapeParam.Points[num], canvas.CoOrdinateSys.GetHitWidth(), PointToCheck))
				{
					break;
				}
				num++;
				continue;
			}
			return PointToEdit;
		}
		PointToEdit = num;
		return PointToEdit;
	}

	public override void DrawShape(CommonEnums.eDrawingColorType colorType, ICanvas canvas)
	{
		if (TextParam.lstShapePolyLines.Count > 0)
		{
			if (!TextParam.FillText)
			{
				TextParam.lstShapePolyLines.ForEach((IDrawObject idrawObject_0) =>
				{
					idrawObject_0.DrawShape(colorType, canvas);
				});
				return;
			}
			System.Windows.Media.Geometry textGeometry = GetTextGeometry();
			if (textGeometry.IsEmpty())
			{
				return;
			}
			if (colorType == CommonEnums.eDrawingColorType.DrawingColor)
			{
				SteelsCAM.CadCam.WPFCanvas.Display.DrawGeometry(textGeometry, CommonEnums.eDrawingColorType.DrawingColor, SteelsCAM.CadCam.WPFCanvas.Display.PenFromEnum(CommonEnums.eDrawingColorType.DrawingColor).Brush, TextParam.FillText);
			}
			else
			{
				SteelsCAM.CadCam.WPFCanvas.Display.DrawGeometry(textGeometry, colorType, SteelsCAM.CadCam.WPFCanvas.Display.PenFromEnum(colorType).Brush, TextParam.FillText);
			}
		}
		_ = Debugger.IsAttached;
	}

	public override void DrawShapeDx(RenderTargetD2D target, ICanvas canvas, Avalonia.Media.IBrush lineBrush, Avalonia.Media.IDashStyle strokeStyle, float strokeWidth)
	{
		var drawing = CanvasObjectDrawing.Record([this], lineBrush, strokeWidth);
		target.DrawAvaloniaLayer(drawing, strokeWidth, Avalonia.Media.EdgeMode.Antialias);
	}

	public System.Windows.Media.Geometry GetTextGeometry()
	{
		if (TextParam != null && TextParam.lstShapePolyLines.Count != 0)
		{
			List<PathFigure> list = new List<PathFigure>();
			foreach (IDrawObject lstShapePolyLine in TextParam.lstShapePolyLines)
			{
				if (lstShapePolyLine == null)
				{
					continue;
				}
				System.Windows.Point[] array = lstShapePolyLine.ShapeParam.Points.Select((UnitPoint unitPoint_0) => unitPoint_0.DrawingPoint).ToArray();
				PolyLineSegment polyLineSegment = new PolyLineSegment(array, isStroked: true);
				if (polyLineSegment != null)
				{
					PathFigure pathFigure = new PathFigure();
					pathFigure.StartPoint = array.First();
					PathFigure pathFigure2 = pathFigure;
					pathFigure2.Segments.Add(polyLineSegment);
					if (pathFigure2 != null)
					{
						list.Add(pathFigure2);
					}
				}
			}
			if (list != null && list.Count != 0)
			{
				System.Windows.Media.PathGeometry pathGeometry = new System.Windows.Media.PathGeometry(list);
				pathGeometry.FillRule = FillRule.EvenOdd;
				System.Windows.Media.PathGeometry pathGeometry2 = pathGeometry;
				if (pathGeometry2.IsEmpty())
				{
					return System.Windows.Media.Geometry.Empty;
				}
				return pathGeometry2;
			}
			return System.Windows.Media.Geometry.Empty;
		}
		return System.Windows.Media.Geometry.Empty;
	}

	public override void QuickDrawShape(ICanvas canvas)
	{
		var text = TextParam;
		var bounds = DrawQuickOutline(canvas, text.Text, text.TextFont.FamilyName, TextParam.FontStyle, text.FontSize,
			text.FirstPoint, text.Angle > 0.0 ? Angle : 0.0, IsSelected, text.lstShapePolyLines);
		if (bounds is not { } area)
			return;
		text.SecondPoint = canvas.CoOrdinateSys.ToUnit(new PointF(area.Right, area.Top));
		text.ThirdPoint = canvas.CoOrdinateSys.ToUnit(new PointF(area.Right, area.Bottom));
		text.FourthPoint = canvas.CoOrdinateSys.ToUnit(new PointF(area.Left, area.Bottom));
	}

	internal static Avalonia.Rect? DrawQuickOutline(ICanvas canvas, string text, string family, CadFontStyle style,
		double height, UnitPoint anchor, double angle, bool selected, List<IDrawObject> polylines)
	{
		polylines.Clear();
		using var outline = TextHelper.GetOutline(text, family, 1.0, style);
		var bounds = outline.TightBounds;
		if (bounds.Height <= 0 || !double.IsFinite(height) || height <= 0)
			return null;

		var screen = canvas.CoOrdinateSys.ToScreenPoint(anchor);
		double scale = height / bounds.Height;
		var transform = Matrix.CreateScale(scale, scale) * Matrix.CreateTranslation(screen.X, screen.Y);
		foreach (var contour in TextHelper.FlattenOutline(outline, transform))
		{
			var points = contour.Select(point => canvas.CoOrdinateSys.ToUnit(new PointF(point.X, point.Y))).ToArray();
			var shape = ShapeFactory.CreateShape(CommonEnums.eShape.PolyLine, new PolyLineParameter(points));
			if (angle != 0.0)
				shape.RotateShape(angle, shape.GetCenterPoint());
			shape.ShowNodePoint = false;
			shape.IsSelected = selected;
			polylines.Add(shape);
			shape.Draw(canvas);
		}
		return new Avalonia.Rect(bounds.Left * scale + screen.X, bounds.Top * scale + screen.Y, bounds.Width * scale, height);
	}

	public override void RotateShape(double degree, UnitPoint referencePoint)
	{
		UnitPoint[] array = new UnitPoint[ShapeParam.Points.Length];
		for (int i = 0; i < ShapeParam.Points.Length; i++)
		{
			ref UnitPoint reference = ref array[i];
			reference = PointHelper.GetRotatedPoint(ShapeParam.Points[i], referencePoint, degree);
		}
		foreach (IDrawObject lstShapePolyLine in TextParam.lstShapePolyLines)
		{
			lstShapePolyLine.RotateShape(degree, referencePoint);
		}
		TextParam.Angle += degree;
		ShapeParam.Points = array;
	}

	public override UnitPoint Minimum()
	{
		return new UnitPoint(TextParam.Points.Min((UnitPoint unitPoint_0) => unitPoint_0.XWhole), TextParam.Points.Min((UnitPoint unitPoint_0) => unitPoint_0.YWhole));
	}

	public override UnitPoint Maximum()
	{
		return new UnitPoint(TextParam.Points.Max((UnitPoint unitPoint_0) => unitPoint_0.XWhole), TextParam.Points.Max((UnitPoint unitPoint_0) => unitPoint_0.YWhole));
	}

	public override void ScaleShape(SizeF scaleSize, UnitPoint referencePoint)
	{
		UnitPoint[] array = new UnitPoint[ShapeParam.Points.Length];
		for (int i = 1; i <= ShapeParam.Points.Length; i++)
		{
			ref UnitPoint reference = ref array[i - 1];
			reference = PointHelper.GetScallingOffset(ShapeParam.Points[i - 1], scaleSize, referencePoint);
		}
		TextParam.ScalePoint = new PointF(scaleSize.Width, scaleSize.Height);
		ShapeParam.Points = array;
	}

	public override UnitPoint GetCenterPoint()
	{
		return TextParam.FirstPoint;
	}

	public Entity GetDXFEntity_1()
	{
		return new DXFLibrary.Text(TextParam.Text, TextParam.FirstPoint.XWhole, TextParam.SecondPoint.YWhole, TextParam.FontSize, TextParam.XScaleFactor, TextParam.Angle, TextParam.ObliqueAngle, "0", OperationMode.ToColorCode());
	}

	public override Entity GetDXFEntity()
	{
		return new DXFLibrary.Text(TextParam.Text.Replace('°'.ToString(), "%%d").Replace('Ø'.ToString(), "%%c"), TextParam.FourthPoint.XWhole, TextParam.FourthPoint.YWhole, TextParam.FontSize, TextParam.XScaleFactor, TextParam.Angle, TextParam.ObliqueAngle, "0", OperationMode.ToColorCode());
	}

	public override void GetGCodeEntity(StreamWriter sr, bool isCircle = false, BevelCuttingType bevelCutting = BevelCuttingType.Side)
	{
		throw new Exception("The method or operation is not implemented.");
	}

	public override UnitPoint[] GetPolylinePoints(bool isAllPoints)
	{
		if (TextParam.lstShapePolyLines.Count == 0)
		{
			CalculatePoints();
		}
		List<IDrawObject> lstShapePolyLines = TextParam.lstShapePolyLines;
		List<UnitPoint> list = new List<UnitPoint>();
		foreach (IDrawObject item in lstShapePolyLines)
		{
			list.AddRange(item.ShapeParam.Points);
		}
		return list.ToArray();
	}

	public override UnitPoint[] GetPolyLinePointsForDirection()
	{
		return GetPolylinePoints(isAllPoints: false);
	}

	public void CalculatePoints()
	{
		TextParam.MidPoint12 = LineHelper.LineMidpoint(ShapeParam.Points[0], ShapeParam.Points[1]);
		TextParam.MidPoint23 = LineHelper.LineMidpoint(ShapeParam.Points[3], ShapeParam.Points[0]);
		TextParam.MidPoint34 = LineHelper.LineMidpoint(ShapeParam.Points[1], ShapeParam.Points[2]);
		TextParam.MidPoint41 = LineHelper.LineMidpoint(ShapeParam.Points[2], ShapeParam.Points[3]);
		TextParam.CalculatePoints();
	}

	public override UnitPoint GetNearestPointOnShape(UnitPoint referencePoint, CommonEnums.eNearestPointType type)
	{
		return UnitPoint.Empty;
	}

	public override List<EndPointsInfo> GetEndPointsInfo()
	{
		return new List<EndPointsInfo>();
	}

	public List<IDrawObject> GetTextVectors()
	{
		return TextToVectorCommand.smethod_0(this);
	}

	public override EntityObject GetNetDXFEntity()
	{
		netDxf.Entities.Text text = new netDxf.Entities.Text();
		text.Value = TextParam.Text;
		text.Position = new Vector3(TextParam.FourthPoint.XWhole, TextParam.FourthPoint.YWhole, 0.0);
		text.Rotation = TextParam.Angle;
		text.Layer = new netDxf.Tables.Layer("0");
		text.Height = Math.Abs(TextParam.FourthPoint.YWhole - TextParam.FirstPoint.YWhole);
		text.Color = new AciColor(OperationMode.ToColorCode());
		return text;
	}

	public EntityObject GetNetDXFEntity_1()
	{
		netDxf.Entities.Text text = new netDxf.Entities.Text();
		text.Value = TextParam.Text;
		text.Position = new Vector3(TextParam.FourthPoint.XWhole, TextParam.FourthPoint.YWhole, 0.0);
		text.Rotation = TextParam.Angle;
		text.Layer = new netDxf.Tables.Layer("0");
		text.Height = TextParam.FontSize;
		text.Color = new AciColor(OperationMode.ToColorCode());
		return text;
	}

	public Entity GetDimensionDXFEntity()
	{
		return new DXFLibrary.Text(TextParam.Text.Replace('°'.ToString(), "%%d").Replace('Ø'.ToString(), "%%c"), TextParam.FourthPoint.XWhole, TextParam.FourthPoint.YWhole, Math.Abs(TextParam.FourthPoint.YWhole - TextParam.FirstPoint.YWhole), TextParam.XScaleFactor, TextParam.Angle, TextParam.ObliqueAngle, "0", OperationMode.ToColorCode(), "SerifStyle");
	}

	public EntityObject GetNetDimensionDXFEntity()
	{
		TextStyle style = new TextStyle("SerifStyle", "Microsoft Sans Serif.ttf");
		netDxf.Entities.Text text = new netDxf.Entities.Text();
		text.Value = TextParam.Text;
		text.Position = new Vector3(TextParam.FourthPoint.XWhole, TextParam.FourthPoint.YWhole, 0.0);
		text.Rotation = TextParam.Angle;
		text.Layer = new netDxf.Tables.Layer("0");
		text.Height = Math.Abs(TextParam.FourthPoint.YWhole - TextParam.FirstPoint.YWhole);
		text.Color = new AciColor(OperationMode.ToColorCode());
		text.Style = style;
		return text;
	}

	[CompilerGenerated]
	private static System.Windows.Point smethod_0(UnitPoint unitPoint_0)
	{
		return unitPoint_0.DrawingPoint;
	}

	[CompilerGenerated]
	private static double smethod_1(UnitPoint unitPoint_0)
	{
		return unitPoint_0.XWhole;
	}

	[CompilerGenerated]
	private static double smethod_2(UnitPoint unitPoint_0)
	{
		return unitPoint_0.YWhole;
	}

	[CompilerGenerated]
	private static double smethod_3(UnitPoint unitPoint_0)
	{
		return unitPoint_0.XWhole;
	}

	[CompilerGenerated]
	private static double smethod_4(UnitPoint unitPoint_0)
	{
		return unitPoint_0.YWhole;
	}
}
