using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Windows;
using System.Windows.Forms;
using SteelsCAM.CadCam.Directx2D;
using SteelsCAM.CadCam.ShapeHelpers;
using SteelsCAM.CadCam.WPFCanvas;
using SteelsCAM.CommonResources;
using SteelsCAM.DrawingGeometry;
using netDxf;
using netDxf.Entities;
using DXFLibrary;
using ProtoBuf;

namespace SteelsCAM.CadCam;

[Serializable]
public partial class PolyLineTool : IDrawObject
{
	public PolyLineParameter PolyLineParam => (PolyLineParameter)ShapeParam;

	public override CommonEnums.eShape ObjectType => CommonEnums.eShape.PolyLine;

	public override int MaxDrawingPoints => -1;

	public override bool IsCloseShape => false;

	public UnitPoint Center
	{
		get
		{
			double num = 0.0;
			double num2 = 0.0;
			for (int i = 0; i < PolyLineParam.Points.Length; i++)
			{
				num += PolyLineParam.Points[i].X;
				num2 += PolyLineParam.Points[i].Y;
			}
			return new UnitPoint(num / (double)PolyLineParam.Points.Length, num2 / (double)PolyLineParam.Points.Length);
		}
	}

	private PolyLineTool(PolyLineParameter polyLineParameter_0)
	{
		ShapeParam = new PolyLineParameter(polyLineParameter_0);
	}

	private PolyLineTool(UnitPoint[] unitPoint_0)
	{
		ShapeParam = new PolyLineParameter(unitPoint_0);
	}

	public static PolyLineTool GetPolyLine(PolyLineParameter polyLineParameter_0)
	{
		return new PolyLineTool(polyLineParameter_0);
	}

	public static PolyLineTool GetPolyLine(UnitPoint[] unitPoint_0)
	{
		return new PolyLineTool(unitPoint_0);
	}

	protected override IDrawObject CloneMembers()
	{
		return GetPolyLine(PolyLineParam);
	}

	public override CommonEnums.eDrawObjectMouseDown GetMouseDownDrawingStatus()
	{
		return CommonEnums.eDrawObjectMouseDown.Continue;
	}

	public override void DrawShape(CommonEnums.eDrawingColorType colorType, ICanvas canvas)
	{
		SteelsCAM.CadCam.WPFCanvas.Display.DrawPolyLine(PolyLineParam.PolylinePoints.Select((UnitPoint unitPoint_0) => unitPoint_0.DrawingPoint), colorType);
	}

	public override void DrawShapeDx(RenderTargetD2D target, ICanvas canvas, Avalonia.Media.IBrush lineBrush, Avalonia.Media.IDashStyle strokeStyle, float strokeWidth)
	{
		SteelsCAM.CadCam.Directx2D.Display.Instance.DrawConnectedPoints(target, lineBrush, strokeStyle, strokeWidth, PolyLineParam.PolylinePoints, closed: false);
	}

	public override void QuickDrawShape(ICanvas canvas)
	{
		SteelsCAM.CadCam.WPFCanvas.Display.QuickDrawPolyLine(PolyLineParam.PolylinePoints.Select((UnitPoint unitPoint_0) => unitPoint_0.DrawingPoint));
	}

	public override void OnKeyDown(ICanvas canvas, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			IsSelected = false;
			PolyLineParam.PolylinePoints.RemoveAt(PolyLineParam.PolylinePoints.Count - 1);
			canvas.DataModel.AddObject(canvas.DataModel.ActiveLayer, this);
		}
	}

	public override string GetInfoAsString()
	{
		string text = CustomResourceManager.GetUIMessage("POLY_LINE") + ":";
		for (int i = 0; i < PolyLineParam.PolylinePoints.Count; i++)
		{
			text += string.Format(CustomResourceManager.GetUIMessage("POINT") + i + "={0} : {1} ", PolyLineParam.PolylinePoints[i].X.RoundToThreePrecision().ToString(Thread.CurrentThread.CurrentUICulture), PolyLineParam.PolylinePoints[i].Y.RoundToThreePrecision().ToString(Thread.CurrentThread.CurrentUICulture));
		}
		return text;
	}

	public string GetInfoAsString(bool bool_0)
	{
		string text = CustomResourceManager.GetUIMessage("POLY_LINE") + ":";
		List<UnitPoint> list = PolyLineParam.PolylinePoints.ToList();
		if (list.Count > 2)
		{
			list.Clear();
			list.Add(PolyLineParam.PolylinePoints.First());
			list.Add(PolyLineParam.PolylinePoints[PolyLineParam.PolylinePoints.Count - 2]);
		}
		for (int i = 0; i < list.Count; i++)
		{
			text += string.Format(CustomResourceManager.GetUIMessage("POINT") + i + "={0} : {1} ", list[i].X.RoundToThreePrecision().ToString(Thread.CurrentThread.CurrentUICulture), list[i].Y.RoundToThreePrecision().ToString(Thread.CurrentThread.CurrentUICulture));
		}
		return text;
	}

	public override RectangleF GetRectangle()
	{
		return ScreenUtils.GetRect(PolyLineParam.Points);
	}

	public override Envelope GetEnvelope()
	{
		return ScreenUtils.smethod_4(PolyLineParam.Points);
	}

	public override bool GetPointInShape(ICanvas canvas, UnitPoint point)
	{
		bool result = false;
		int num = PolyLineParam.PolylinePoints.Count - 1;
		double hitWidth = canvas.CoOrdinateSys.GetHitWidth();
		for (int i = 0; i < num; i++)
		{
			if (LineHelper.IsPointInLine(PolyLineParam.PolylinePoints[i], PolyLineParam.PolylinePoints[i + 1], point, hitWidth))
			{
				result = true;
				break;
			}
		}
		return result;
	}

	public override int IsHitPoint(ICanvas canvas, UnitPoint pointToCheck)
	{
		PointToEdit = -1;
		int num = 0;
		while (true)
		{
			if (num < PolyLineParam.PolylinePoints.Count)
			{
				if (CircleHelper.CircleHitPoint(PolyLineParam.PolylinePoints[num], canvas.CoOrdinateSys.GetHitWidth(), pointToCheck))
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

	public override UnitPoint GetCenterPoint()
	{
		double num = 0.0;
		double num2 = 0.0;
		UnitPoint[] points = PolyLineParam.Points;
		for (int i = 0; i < points.Length; i++)
		{
			num += points[i].X;
			num2 += points[i].Y;
		}
		return new UnitPoint(num / (double)points.Length, num2 / (double)points.Length);
	}

	public override Entity GetDXFEntity()
	{
		PolyLine polyLine = new PolyLine("0", OperationMode.ToColorCode());
		polyLine.AddData(66, Convert.ToInt16(1));
		polyLine.AddData(10, 0f);
		polyLine.AddData(20, 0f);
		polyLine.AddData(30, 0f);
		polyLine.AddData(70, Convert.ToInt16(128));
		polyLine.AddData(40, 0f);
		polyLine.AddData(41, 0f);
		foreach (UnitPoint polylinePoint in PolyLineParam.PolylinePoints)
		{
			Vertex vertex_ = new Vertex(polylinePoint.XWhole, polylinePoint.YWhole, "0");
			polyLine.AddVertex(vertex_);
		}
		return polyLine;
	}

	public override void GetGCodeEntity(StreamWriter sr, bool isCircle = false, BevelCuttingType bevelCutting = BevelCuttingType.Side)
	{
		UnitPoint[] points = PolyLineParam.Points;
		UnitPoint[] array = points;
		for (int i = 0; i < array.Length; i++)
		{
			UnitPoint unitPoint = array[i];
			sr.WriteGcodeLine("G01 X" + Math.Round(unitPoint.X, 1) + " Y" + Math.Round(unitPoint.Y, 1));
		}
	}

	public override UnitPoint[] GetPolylinePoints(bool isAllPoints)
	{
		return ShapeParam.Points;
	}

	public override UnitPoint[] GetPolyLinePointsForDirection()
	{
		return GetPolylinePoints(isAllPoints: false);
	}

	public override IDrawObject Offset(double offsetBy, bool isInsideOffset, CloseShapeTool closeShape, bool canResolveLoops = true)
	{
		UnitPoint[] points = PolyLineParam.Points;
		List<LineParameter> list = new List<LineParameter>();
		for (int i = 1; i < points.Length; i++)
		{
			UnitPoint unitPoint_ = points[i - 1];
			UnitPoint unitPoint_2 = points[i];
			LineParameter item = OffsetHelper.OffsetLine(unitPoint_, unitPoint_2, offsetBy, isInsideOffset, closeShape);
			list.Add(item);
		}
		int num = list.Count - 1;
		for (int i = 0; i < num; i++)
		{
			LineParameter line = list[i];
			LineParameter line2 = list[i + 1];
			OffsetHelper.MeetLines(ref line, ref line2, changeLine1StartPoint: false, changeLine2StartPoint: true);
		}
		if (points[0].IsConnected(points.Last()))
		{
			LineParameter line3 = list.Last();
			LineParameter line4 = list[0];
			OffsetHelper.MeetLines(ref line3, ref line4, changeLine1StartPoint: false, changeLine2StartPoint: true);
		}
		List<UnitPoint> list2 = new List<UnitPoint>();
		for (int i = 0; i <= num; i++)
		{
			list2.Add(list[i].StartPoint);
		}
		list2.Add(list[num].EndPoint);
		PolyLineParameter shapeParam = new PolyLineParameter(list2.ToArray());
		return ShapeFactory.CreateShape(CommonEnums.eShape.PolyLine, shapeParam);
	}

	public override double Area()
	{
		int count = PolyLineParam.PolylinePoints.Count;
		double num = 0.0;
		for (int i = 0; i < count; i++)
		{
			int index = (i + 1) % PolyLineParam.PolylinePoints.Count;
			num += PolyLineParam.PolylinePoints[i].X * PolyLineParam.PolylinePoints[index].Y;
			num -= PolyLineParam.PolylinePoints[i].Y * PolyLineParam.PolylinePoints[index].X;
		}
		num /= 2.0;
		if (!(num < 0.0))
		{
			return num;
		}
		return 0.0 - num;
	}

	public override UnitPoint Minimum()
	{
		return new UnitPoint(PolyLineParam.Points.Min((UnitPoint unitPoint_0) => unitPoint_0.XWhole), PolyLineParam.Points.Min((UnitPoint unitPoint_0) => unitPoint_0.YWhole));
	}

	public override UnitPoint Maximum()
	{
		return new UnitPoint(PolyLineParam.Points.Max((UnitPoint unitPoint_0) => unitPoint_0.XWhole), PolyLineParam.Points.Max((UnitPoint unitPoint_0) => unitPoint_0.YWhole));
	}

	public override UnitPoint CenterOfGravity()
	{
		double num = 0.0;
		double num2 = 0.0;
		int count = PolyLineParam.PolylinePoints.Count;
		double num3;
		for (int i = 0; i < count; i++)
		{
			int index = (i + 1) % count;
			num3 = PolyLineParam.PolylinePoints[i].X * PolyLineParam.PolylinePoints[index].Y - PolyLineParam.PolylinePoints[index].X * PolyLineParam.PolylinePoints[i].Y;
			num += (PolyLineParam.PolylinePoints[i].X + PolyLineParam.PolylinePoints[index].X) * num3;
			num2 += (PolyLineParam.PolylinePoints[i].Y + PolyLineParam.PolylinePoints[index].Y) * num3;
		}
		double num4 = Area();
		num4 *= 6.0;
		num3 = 1.0 / num4;
		num *= num3;
		num2 *= num3;
		num = Math.Abs(num);
		num2 = Math.Abs(num2);
		return new UnitPoint(num, num2);
	}

	public override void GetLXDEntity(List<LXDEntity> list, UnitPoint pointOnShape)
	{
		UnitPoint[] points = PolyLineParam.Points;
		UnitPoint[] array = points;
		foreach (UnitPoint unitPoint_ in array)
		{
			LXDEntity lXDEntity = new LXDEntity(CommonEnums.eShape.Point);
			lXDEntity.AddCordinate(unitPoint_);
			list.Add(lXDEntity);
		}
	}

	public override UnitPoint GetNearestPointOnShape(UnitPoint referencePoint, CommonEnums.eNearestPointType type)
	{
		List<UnitPoint> list = new List<UnitPoint>();
		for (int i = 0; i < PolyLineParam.PolylinePoints.Count - 1; i++)
		{
			list.Add(LineHelper.LineMidpoint(PolyLineParam.PolylinePoints[i], PolyLineParam.PolylinePoints[i + 1]));
		}
		return PointHelper.GetNearestPoint(referencePoint, list);
	}

	public bool GetPointInShapeForCAM(ICanvas icanvas_0, UnitPoint unitPoint_0)
	{
		bool result = false;
		for (int i = 0; i < PolyLineParam.PolylinePoints.Count - 1; i++)
		{
			if (LineHelper.IsPointInLine(PolyLineParam.PolylinePoints[i], PolyLineParam.PolylinePoints[i + 1], unitPoint_0, icanvas_0.CoOrdinateSys.GetHitWidth()))
			{
				result = true;
				break;
			}
		}
		return result;
	}

	public override List<EndPointsInfo> GetEndPointsInfo()
	{
		List<EndPointsInfo> list = new List<EndPointsInfo>();
		for (int i = 0; i < PolyLineParam.PolylinePoints.Count - 1; i++)
		{
			list.Add(new EndPointsInfo(PolyLineParam.PolylinePoints[i], PolyLineParam.PolylinePoints[i + 1], CommonEnums.eShape.Line));
		}
		return list;
	}

	public static List<IDrawObject> GetLines(IEnumerable<UnitPoint> ienumerable_0)
	{
		return GetLines(ienumerable_0.ToArray());
	}

	public static List<IDrawObject> GetLines(UnitPoint[] unitPoint_0)
	{
		List<IDrawObject> list = new List<IDrawObject>();
		if (unitPoint_0.Length < 2)
		{
			return list;
		}
		for (int i = 1; i < unitPoint_0.Length; i++)
		{
			list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(unitPoint_0[i - 1], unitPoint_0[i])));
		}
		return list;
	}

	public static List<IDrawObject> GetLines(UnitPoint[] unitPoint_0, bool bool_0)
	{
		List<IDrawObject> lines = GetLines(unitPoint_0);
		UnitPoint p = unitPoint_0.Last();
		UnitPoint unitPoint = unitPoint_0.First();
		if (bool_0 && !p.IsEqual(unitPoint))
		{
			lines.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(p, unitPoint)));
		}
		return lines;
	}

	public override EntityObject GetNetDXFEntity()
	{
		Polyline3D polyline = new Polyline3D();
		foreach (UnitPoint polylinePoint in PolyLineParam.PolylinePoints)
		{
			polyline.Vertexes.Add(new Vector3(polylinePoint.XWhole, polylinePoint.YWhole, 0.0));
		}
		polyline.Color = new AciColor(OperationMode.ToColorCode());
		return polyline;
	}

	protected override List<ISnapPoint> CalculateSnapPoints(CommonEnums.SnapPointMode snapPointMode, ICanvas canvas, SnapPointSettings snapPointSettings, UnitPoint mousePoint, IDrawObject newDrawingObject)
	{
		List<ISnapPoint> list = new List<ISnapPoint>();
		if (snapPointSettings.VertexSnapPointEnable)
		{
			if (snapPointMode == CommonEnums.SnapPointMode.Calculative)
			{
				list.Add(new VertextSnapPoint(canvas, this, PolyLineParam.Points.First()));
				list.Add(new VertextSnapPoint(canvas, this, PolyLineParam.Points.Last()));
			}
			else
			{
				UnitPoint[] points = PolyLineParam.Points;
				foreach (UnitPoint unitPoint_ in points)
				{
					list.Add(new VertextSnapPoint(canvas, this, unitPoint_));
				}
			}
		}
		if (snapPointSettings.MidPointSnapPointEnable)
		{
			List<UnitPoint> list2 = GetPolylinePoints(isAllPoints: true).Distinct().ToList();
			for (int j = 0; j < list2.Count - 1; j++)
			{
				int nextIndex = ShapeHelper.GetNextIndex(j, list2.Count);
				UnitPoint unitPoint_2 = LineHelper.LineMidpoint(list2[j], list2[nextIndex]);
				if (snapPointMode == CommonEnums.SnapPointMode.Calculative)
				{
					list.Add(new MidPointSnapPoint(canvas, this, unitPoint_2));
				}
				else
				{
					list.Add(new VertextSnapPoint(canvas, this, unitPoint_2));
				}
			}
		}
		if (snapPointMode == CommonEnums.SnapPointMode.Calculative && snapPointSettings.SnapPointEnable)
		{
			if (snapPointSettings.PerpendicularSnapPointEnable)
			{
				UnitPoint unitPoint = SnapPointHelper.smethod_2(canvas, newDrawingObject, this, mousePoint);
				if (unitPoint != UnitPoint.Empty)
				{
					list.Add(new PerpendicularSnapPoint(canvas, this, unitPoint));
				}
			}
			if (snapPointSettings.NearestSnapPointEnable)
			{
				UnitPoint unitPoint2 = SnapPointHelper.smethod_4(canvas, newDrawingObject, this, mousePoint);
				if (unitPoint2 != UnitPoint.Empty)
				{
					list.Add(new NearestSnapPoint(canvas, this, unitPoint2));
				}
			}
			if (snapPointSettings.IntersectSnapPointEnable && canvas.DataModel.ActiveDrawingObjects.Count >= 2)
			{
				list.AddRange(CalculateIntersectingSnapPoints(canvas, mousePoint));
			}
		}
		return list;
	}

	protected override void NonCalculativeSnapPoints(ICanvas canvas, SnapPointSettings snapPointSettings, UnitPoint mousePoint, IDrawObject newDrawingObject)
	{
		List<ISnapPoint> list = new List<ISnapPoint>();
		UnitPoint[] points = PolyLineParam.Points;
		foreach (UnitPoint unitPoint_ in points)
		{
			list.Add(new VertextSnapPoint(canvas, this, unitPoint_));
		}
		ShapeParam.AddNonCalculativeSnapPoints(CommonEnums.SnapPointType.VertexSnapPoint, list);
		List<UnitPoint> list2 = GetPolylinePoints(isAllPoints: true).Distinct().ToList();
		list = new List<ISnapPoint>();
		for (int j = 0; j < list2.Count - 1; j++)
		{
			int nextIndex = ShapeHelper.GetNextIndex(j, list2.Count);
			UnitPoint unitPoint_2 = LineHelper.LineMidpoint(list2[j], list2[nextIndex]);
			list.Add(new VertextSnapPoint(canvas, this, unitPoint_2));
		}
		ShapeParam.AddNonCalculativeSnapPoints(CommonEnums.SnapPointType.MidPointSnapPoint, list);
	}

	[CompilerGenerated]
	private static System.Windows.Point smethod_0(UnitPoint unitPoint_0)
	{
		return unitPoint_0.DrawingPoint;
	}

	[CompilerGenerated]
	private static System.Windows.Point smethod_1(UnitPoint unitPoint_0)
	{
		return unitPoint_0.DrawingPoint;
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

	[CompilerGenerated]
	private static double smethod_4(UnitPoint unitPoint_0)
	{
		return unitPoint_0.XWhole;
	}

	[CompilerGenerated]
	private static double smethod_5(UnitPoint unitPoint_0)
	{
		return unitPoint_0.YWhole;
	}
}
