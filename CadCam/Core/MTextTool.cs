using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Windows;
using System.Windows.Media;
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
public class MTextTool : IDrawObject
{
	[CompilerGenerated]
	private sealed class Class2462
	{
		public CommonEnums.eDrawingColorType eDrawingColorType_0;

		public ICanvas icanvas_0;

		public void method_0(IDrawObject idrawObject_0)
		{
			idrawObject_0.DrawShape(eDrawingColorType_0, icanvas_0);
		}
	}

	[CompilerGenerated]
	private sealed class Class2464
	{
		public ICanvas icanvas_0;

		public UnitPoint method_0(System.Windows.Point point_0)
		{
			return icanvas_0.CoOrdinateSys.ToUnit(new PointF(point_0.X, point_0.Y));
		}
	}

	public MTextParameter MTextParam => (MTextParameter)ShapeParam;

	public override CommonEnums.eShape ObjectType => CommonEnums.eShape.MText;

	public override int MaxDrawingPoints => 4;

	public override bool IsCloseShape => true;

	private MTextTool(MTextParameter mtextParameter_0)
	{
		ShapeParam = new MTextParameter(mtextParameter_0);
	}

	private MTextTool(UnitPoint unitPoint_0)
	{
		ShapeParam = new MTextParameter(unitPoint_0);
	}

	public static MTextTool GetMText(MTextParameter mtextParameter_0)
	{
		return new MTextTool(mtextParameter_0);
	}

	public static MTextTool GetMText(UnitPoint unitPoint_0)
	{
		return new MTextTool(unitPoint_0);
	}

	public override string GetInfoAsString()
	{
		return string.Format(CustomResourceManager.GetUIMessage("TEXT") + " : " + CustomResourceManager.GetUIMessage("START_POINT") + "= {0},{1} | " + CustomResourceManager.GetUIMessage("TEXT") + "= {2}", MTextParam.FirstPoint.X.RoundToThreePrecision().ToString(Thread.CurrentThread.CurrentUICulture), MTextParam.SecondPoint.Y.RoundToThreePrecision().ToString(Thread.CurrentThread.CurrentUICulture), MTextParam.Text);
	}

	protected override IDrawObject CloneMembers()
	{
		return GetMText(MTextParam);
	}

	public override CommonEnums.eDrawObjectMouseDown GetMouseDownDrawingStatus()
	{
		return CommonEnums.eDrawObjectMouseDown.Done;
	}

	public override RectangleF GetRectangle()
	{
		return ScreenUtils.GetRect(MTextParam.Points);
	}

	public override Envelope GetEnvelope()
	{
		return ScreenUtils.smethod_4(MTextParam.Points);
	}

	public override bool GetPointInShape(ICanvas canvas, UnitPoint point)
	{
		foreach (IDrawObject lstShapePolyLine in MTextParam.lstShapePolyLines)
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
		if (MTextParam.lstShapePolyLines.Count > 0)
		{
			MTextParam.lstShapePolyLines.ForEach((IDrawObject idrawObject_0) =>
			{
				idrawObject_0.DrawShape(colorType, canvas);
			});
		}
	}

	public override void DrawShapeDx(RenderTargetD2D target, ICanvas canvas, Avalonia.Media.IBrush lineBrush, Avalonia.Media.IDashStyle strokeStyle, float strokeWidth)
	{
		if (MTextParam.lstShapePolyLines.Count > 0)
		{
			MTextParam.lstShapePolyLines.ForEach((IDrawObject idrawObject_0) =>
			{
				idrawObject_0.DrawShapeDx(target, canvas, lineBrush, strokeStyle, strokeWidth);
			});
		}
	}

	public override void QuickDrawShape(ICanvas canvas)
	{
		MTextParam.lstShapePolyLines.Clear();
		FormattedText formattedText = new FormattedText(MTextParam.Text, CultureInfo.CurrentCulture, FlowDirection.LeftToRight, new Typeface(MTextParam.TextFont.FontFamily.Name), 1.0, Brushes.Yellow, 1.0);
		double emSize = MTextParam.FontSize / formattedText.Extent;
		FormattedText formattedText2 = new FormattedText(MTextParam.Text, CultureInfo.CurrentCulture, FlowDirection.LeftToRight, new Typeface(MTextParam.TextFont.FontFamily.Name), emSize, Brushes.Yellow, 1.0);
		UnitPoint unitPoint = new UnitPoint(canvas.CoOrdinateSys.ToScreenPoint(MTextParam.FirstPoint));
		System.Windows.Media.Geometry geometry = formattedText2.BuildGeometry(new System.Windows.Point(unitPoint.X, unitPoint.Y));
		System.Windows.Media.PathGeometry flattenedPathGeometry = geometry.GetOutlinedPathGeometry().GetFlattenedPathGeometry();
		Rect bounds = flattenedPathGeometry.Bounds;
		MTextParam.SecondPoint = new UnitPoint(canvas.CoOrdinateSys.ToUnit(new PointF(bounds.Right, bounds.Top)));
		MTextParam.ThirdPoint = new UnitPoint(canvas.CoOrdinateSys.ToUnit(new PointF(bounds.Right, bounds.Bottom)));
		MTextParam.FourthPoint = new UnitPoint(canvas.CoOrdinateSys.ToUnit(new PointF(bounds.Left, bounds.Bottom)));
		UnitPoint item = UnitPoint.Empty;
		foreach (PathFigure figure in flattenedPathGeometry.Figures)
		{
			PathSegmentCollection segments = figure.Segments;
			if (item.IsEmpty)
			{
				item = canvas.CoOrdinateSys.ToUnit(new PointF(figure.StartPoint.X, figure.StartPoint.Y));
			}
			foreach (System.Windows.Media.PathSegment item2 in segments)
			{
				if (item2 is PolyLineSegment)
				{
					PointCollection points = ((PolyLineSegment)item2).Points;
					List<UnitPoint> list = new List<UnitPoint>();
					list.Add(item);
					List<UnitPoint> list2 = list;
					list2.AddRange(points.Select((System.Windows.Point point_0) => canvas.CoOrdinateSys.ToUnit(new PointF(point_0.X, point_0.Y))));
					IDrawObject drawObject = ShapeFactory.CreateShape(CommonEnums.eShape.PolyLine, new PolyLineParameter(list2.ToArray()));
					if (MTextParam.Angle > 0.0)
					{
						drawObject.RotateShape(Angle, drawObject.GetCenterPoint());
					}
					drawObject.ShowNodePoint = false;
					drawObject.IsSelected = IsSelected;
					MTextParam.lstShapePolyLines.Add(drawObject);
					foreach (IDrawObject lstShapePolyLine in MTextParam.lstShapePolyLines)
					{
						lstShapePolyLine.Draw(canvas);
					}
					item = list2[list2.Count - 1];
				}
				else
				{
					Common.ShowMessage(string.Concat("Segment: ", item2, " is not implemented please contact Software Vender"));
				}
			}
			item = UnitPoint.Empty;
		}
	}

	public override void RotateShape(double degree, UnitPoint referencePoint)
	{
		UnitPoint[] array = new UnitPoint[ShapeParam.Points.Length];
		for (int i = 0; i < ShapeParam.Points.Length; i++)
		{
			ref UnitPoint reference = ref array[i];
			reference = PointHelper.GetRotatedPoint(ShapeParam.Points[i], referencePoint, degree);
		}
		foreach (IDrawObject lstShapePolyLine in MTextParam.lstShapePolyLines)
		{
			lstShapePolyLine.RotateShape(degree, referencePoint);
		}
		MTextParam.Angle += degree;
		ShapeParam.Points = array;
	}

	public override UnitPoint Minimum()
	{
		return new UnitPoint(MTextParam.Points.Min((UnitPoint unitPoint_0) => unitPoint_0.XWhole), MTextParam.Points.Min((UnitPoint unitPoint_0) => unitPoint_0.YWhole));
	}

	public override UnitPoint Maximum()
	{
		return new UnitPoint(MTextParam.Points.Max((UnitPoint unitPoint_0) => unitPoint_0.XWhole), MTextParam.Points.Max((UnitPoint unitPoint_0) => unitPoint_0.YWhole));
	}

	public override void ScaleShape(SizeF scaleSize, UnitPoint referencePoint)
	{
		UnitPoint[] array = new UnitPoint[ShapeParam.Points.Length];
		for (int i = 1; i <= ShapeParam.Points.Length; i++)
		{
			ref UnitPoint reference = ref array[i - 1];
			reference = PointHelper.GetScallingOffset(ShapeParam.Points[i - 1], scaleSize, referencePoint);
		}
		MTextParam.ScalePoint = new PointF(scaleSize.Width, scaleSize.Height);
		ShapeParam.Points = array;
	}

	public override UnitPoint GetCenterPoint()
	{
		return MTextParam.FirstPoint;
	}

	public override Entity GetDXFEntity()
	{
		return new DXFLibrary.MText(MTextParam.Text, MTextParam.FourthPoint.XWhole, MTextParam.FourthPoint.YWhole, Math.Abs(MTextParam.FourthPoint.YWhole - MTextParam.FirstPoint.YWhole), 7, MTextParam.Angle, "0", OperationMode.ToColorCode());
	}

	public override void GetGCodeEntity(StreamWriter sr, bool isCircle = false, BevelCuttingType bevelCutting = BevelCuttingType.Side)
	{
		throw new Exception("The method or operation is not implemented.");
	}

	public override UnitPoint[] GetPolylinePoints(bool isAllPoints)
	{
		if (MTextParam.lstShapePolyLines.Count == 0)
		{
			CalculatePoints();
		}
		List<IDrawObject> lstShapePolyLines = MTextParam.lstShapePolyLines;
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
		double fontSize = MTextParam.FontSize;
		FormattedText formattedText = new FormattedText(MTextParam.Text, CultureInfo.CurrentCulture, FlowDirection.LeftToRight, new Typeface(MTextParam.TextFont.FontFamily.Name), fontSize, Brushes.Yellow, 1.0);
		UnitPoint unitPoint = new UnitPoint(MTextParam.FirstPoint);
		System.Windows.Media.Geometry geometry = formattedText.BuildGeometry(new System.Windows.Point(unitPoint.X, unitPoint.Y));
		System.Windows.Media.PathGeometry flattenedPathGeometry = geometry.GetOutlinedPathGeometry().GetFlattenedPathGeometry();
		MTextParam.MidPoint12 = LineHelper.LineMidpoint(ShapeParam.Points[0], ShapeParam.Points[1]);
		MTextParam.MidPoint23 = LineHelper.LineMidpoint(ShapeParam.Points[3], ShapeParam.Points[0]);
		MTextParam.MidPoint34 = LineHelper.LineMidpoint(ShapeParam.Points[1], ShapeParam.Points[2]);
		MTextParam.MidPoint41 = LineHelper.LineMidpoint(ShapeParam.Points[2], ShapeParam.Points[3]);
		UnitPoint item = UnitPoint.Empty;
		foreach (PathFigure figure in flattenedPathGeometry.Figures)
		{
			PathSegmentCollection segments = figure.Segments;
			if (item.IsEmpty)
			{
				item = new UnitPoint(figure.StartPoint.X, figure.StartPoint.Y);
			}
			foreach (System.Windows.Media.PathSegment item3 in segments)
			{
				if (item3 is PolyLineSegment)
				{
					PointCollection points = ((PolyLineSegment)item3).Points;
					List<UnitPoint> list = new List<UnitPoint>();
					list.Add(item);
					for (int i = 0; i < points.Count; i++)
					{
						UnitPoint item2 = new UnitPoint(points[i].X, points[i].Y);
						list.Add(item2);
					}
					IDrawObject drawObject = ShapeFactory.CreateShape(CommonEnums.eShape.PolyLine, new PolyLineParameter(list.ToArray()));
					if (MTextParam.Angle > 0.0)
					{
						drawObject.RotateShape(Angle, drawObject.GetCenterPoint());
					}
					drawObject.ShowNodePoint = false;
					drawObject.IsSelected = IsSelected;
					MTextParam.lstShapePolyLines.Add(drawObject);
					item = list[list.Count - 1];
				}
				else
				{
					Common.ShowMessage(string.Concat("Segment: ", item3, " is not implemented please contact Software Vender"));
				}
			}
			item = UnitPoint.Empty;
		}
	}

	public override UnitPoint GetNearestPointOnShape(UnitPoint referencePoint, CommonEnums.eNearestPointType type)
	{
		return UnitPoint.Empty;
	}

	public override List<EndPointsInfo> GetEndPointsInfo()
	{
		return new List<EndPointsInfo>();
	}

	public static Rect GetTextBoundingBox(string string_0, double double_0)
	{
		FormattedText formattedText = new FormattedText(string_0, CultureInfo.GetCultureInfo("en-US"), FlowDirection.LeftToRight, new Typeface("Microsoft Sans Serif"), 1.0, Brushes.Yellow, 1.0);
		double_0 /= formattedText.Extent;
		FormattedText formattedText2 = new FormattedText(string_0, CultureInfo.GetCultureInfo("en-US"), FlowDirection.LeftToRight, new Typeface("Microsoft Sans Serif"), double_0, Brushes.Yellow, 1.0);
		System.Windows.Media.Geometry geometry = formattedText2.BuildGeometry(new System.Windows.Point(0.0, 0.0));
		System.Windows.Media.PathGeometry flattenedPathGeometry = geometry.GetOutlinedPathGeometry().GetFlattenedPathGeometry();
		return flattenedPathGeometry.Bounds;
	}

	public override EntityObject GetNetDXFEntity()
	{
		netDxf.Entities.MText mText = new netDxf.Entities.MText();
		mText.Position = new Vector3(MTextParam.FourthPoint.XWhole, MTextParam.FourthPoint.YWhole, 0.0);
		mText.Rotation = MTextParam.Angle;
		mText.Layer = new netDxf.Tables.Layer("0");
		mText.Height = Math.Abs(MTextParam.FourthPoint.YWhole - MTextParam.FirstPoint.YWhole);
		mText.Color = new AciColor(OperationMode.ToColorCode());
		mText.AttachmentPoint = MTextAttachmentPoint.BottomLeft;
		netDxf.Entities.MText mText2 = mText;
		mText2.Write(MTextParam.Text);
		return mText2;
	}

	public EntityObject GetNetDXFEntity_1()
	{
		netDxf.Entities.MText mText = new netDxf.Entities.MText();
		mText.Position = new Vector3(MTextParam.FourthPoint.XWhole, MTextParam.FourthPoint.YWhole, 0.0);
		mText.Rotation = MTextParam.Angle;
		mText.Layer = new netDxf.Tables.Layer("0");
		mText.Height = MTextParam.FontSize;
		mText.Color = new AciColor(OperationMode.ToColorCode());
		netDxf.Entities.MText mText2 = mText;
		mText2.Write(MTextParam.Text);
		return mText2;
	}

	[CompilerGenerated]
	private static double smethod_0(UnitPoint unitPoint_0)
	{
		return unitPoint_0.XWhole;
	}

	[CompilerGenerated]
	private static double smethod_1(UnitPoint unitPoint_0)
	{
		return unitPoint_0.YWhole;
	}

	[CompilerGenerated]
	private static double smethod_2(UnitPoint unitPoint_0)
	{
		return unitPoint_0.XWhole;
	}

	[CompilerGenerated]
	private static double smethod_3(UnitPoint unitPoint_0)
	{
		return unitPoint_0.YWhole;
	}
}
