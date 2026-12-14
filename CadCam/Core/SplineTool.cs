using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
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
[ProtoContract(SkipConstructor = true)]
public class SplineTool : IDrawObject
{
	[ProtoMember(1)]
	private UnitPoint mLastMouseDownPoint = UnitPoint.Empty;

	public SplineParameter SplineParam => (SplineParameter)ShapeParam;

	public override bool IsCloseShape => false;

	public override CommonEnums.eShape ObjectType => CommonEnums.eShape.Spline;

	public override int MaxDrawingPoints => 100;

	public SplineTool(SplineParameter splineParameter_0)
	{
		ShapeParam = new SplineParameter(splineParameter_0);
	}

	public override void OnKeyDown(ICanvas canvas, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			IsSelected = false;
			if (!SplineParam.Points.Last().IsEqual(mLastMouseDownPoint))
			{
				List<UnitPoint> list = SplineParam.Points.ToList();
				list.RemoveAt(list.Count - 1);
				SplineParam.Points = list.ToArray();
			}
			if (SplineParam.ControlPoints.Count >= 4)
			{
				canvas.DataModel.AddObject(canvas.DataModel.ActiveLayer, this);
			}
		}
	}

	public override List<EndPointsInfo> GetEndPointsInfo()
	{
		List<EndPointsInfo> list = new List<EndPointsInfo>();
		for (int i = 0; i < SplineParam.ControlPoints.Count - 1; i++)
		{
			list.Add(new EndPointsInfo(SplineParam.ControlPoints[i], SplineParam.ControlPoints[i + 1], CommonEnums.eShape.Line));
		}
		return list;
	}

	protected override IDrawObject CloneMembers()
	{
		return GetSpline(SplineParam);
	}

	public override CommonEnums.eDrawObjectMouseDown GetMouseDownDrawingStatus()
	{
		return CommonEnums.eDrawObjectMouseDown.Continue;
	}

	public override void DrawShape(CommonEnums.eDrawingColorType colorType, ICanvas canvas)
	{
		SteelsCAM.CadCam.WPFCanvas.Display.DrawSpline(SplineParam.SplinePoints.ConvertAll((UnitPoint unitPoint_0) => unitPoint_0.DrawingPoint), SplineParam.ControlPoints.ConvertAll((UnitPoint unitPoint_0) => unitPoint_0.DrawingPoint), colorType, IsSelected);
	}

	public override void DrawShapeDx(RenderTargetD2D target, ICanvas canvas, Avalonia.Media.IBrush lineBrush, Avalonia.Media.IDashStyle strokeStyle, float strokeWidth)
	{
		SteelsCAM.CadCam.Directx2D.Display.Instance.DrawConnectedPoints(target, lineBrush, strokeStyle, strokeWidth, SplineParam.SplinePoints, closed: false);
		if (IsSelected)
		{
			SteelsCAM.CadCam.Directx2D.Display.Instance.DrawConnectedPoints(target, target.DisplayBrush.ErrorBrush, Avalonia.Media.DashStyle.Dash, strokeWidth, SplineParam.ControlPoints, closed: false);
		}
	}

	public override void QuickDrawShape(ICanvas canvas)
	{
		SteelsCAM.CadCam.WPFCanvas.Display.QuickDrawSpline(SplineParam.SplinePoints.ConvertAll((UnitPoint unitPoint_0) => unitPoint_0.DrawingPoint), SplineParam.ControlPoints.ConvertAll((UnitPoint unitPoint_0) => unitPoint_0.DrawingPoint), IsSelected);
	}

	public override string GetInfoAsString()
	{
		if (SplineParam.ControlPoints.Count < 4)
		{
			return string.Format(CustomResourceManager.GetUIMessage("Spline") + ": " + CustomResourceManager.GetUIMessage("START_POINT") + "={0} : {1} | " + CustomResourceManager.GetUIMessage("END_POINT") + "={2} : {3}", SplineParam.ControlPoints.First().X.RoundToThreePrecision(), SplineParam.ControlPoints.First().Y.RoundToThreePrecision(), SplineParam.ControlPoints.Last().X.RoundToThreePrecision(), SplineParam.ControlPoints.Last().Y.RoundToThreePrecision());
		}
		return string.Format(CustomResourceManager.GetUIMessage("Spline") + ": " + CustomResourceManager.GetUIMessage("START_POINT") + "={0} : {1} | " + CustomResourceManager.GetUIMessage("ControlPoints") + " : " + CustomResourceManager.GetUIMessage("First") + "={2} : {3} " + CustomResourceManager.GetUIMessage("Last") + "={4} : {5} | " + CustomResourceManager.GetUIMessage("END_POINT") + "={6} : {7}", SplineParam.ControlPoints.First().X.RoundToThreePrecision(), SplineParam.ControlPoints.First().Y.RoundToThreePrecision(), SplineParam.ControlPoints[1].X.RoundToThreePrecision(), SplineParam.ControlPoints[1].Y.RoundToThreePrecision(), SplineParam.ControlPoints[SplineParam.ControlPoints.Count - 2].X.RoundToThreePrecision(), SplineParam.ControlPoints[SplineParam.ControlPoints.Count - 2].Y.RoundToThreePrecision(), SplineParam.ControlPoints.Last().X.RoundToThreePrecision(), SplineParam.ControlPoints.Last().Y.RoundToThreePrecision());
	}

	public override RectangleF GetRectangle()
	{
		return ScreenUtils.GetRect(SplineParam.Points);
	}

	public override Envelope GetEnvelope()
	{
		return ScreenUtils.smethod_4(SplineParam.Points);
	}

	public override bool GetPointInShape(ICanvas canvas, UnitPoint point)
	{
		bool flag = false;
		if (IsSelected)
		{
			for (int i = 0; i < SplineParam.Points.Length - 1; i++)
			{
				if (LineHelper.IsPointInLine(SplineParam.Points[i], SplineParam.Points[i + 1], point, canvas.CoOrdinateSys.GetHitWidth()))
				{
					flag = true;
					break;
				}
			}
		}
		if (!flag)
		{
			for (int j = 0; j < SplineParam.SplinePoints.Count - 1; j++)
			{
				if (LineHelper.IsPointInLine(SplineParam.SplinePoints[j], SplineParam.SplinePoints[j + 1], point, canvas.CoOrdinateSys.GetHitWidth()))
				{
					flag = true;
					break;
				}
			}
		}
		return flag;
	}

	public override int IsHitPoint(ICanvas canvas, UnitPoint pointToCheck)
	{
		PointToEdit = -1;
		int num = 0;
		while (true)
		{
			if (num < SplineParam.ControlPoints.Count)
			{
				if (CircleHelper.CircleHitPoint(SplineParam.ControlPoints[num], canvas.CoOrdinateSys.GetHitWidth(), pointToCheck))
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
		UnitPoint[] points = SplineParam.Points;
		for (int i = 0; i < points.Length; i++)
		{
			num += points[i].X;
			num2 += points[i].Y;
		}
		return new UnitPoint(num / (double)points.Length, num2 / (double)points.Length);
	}

	public override Entity GetDXFEntity()
	{
		List<PointF> list = new List<PointF>();
		foreach (UnitPoint controlPoint in SplineParam.ControlPoints)
		{
			list.Add(new PointF(controlPoint.XWhole, controlPoint.YWhole));
		}
		return new SpLine(SplineParam.Degree, SplineParam.KnotVector.Count, SplineParam.ControlPoints.Count, SplineParam.KnotVector, list, "0");
	}

	public override void GetGCodeEntity(StreamWriter sr, bool isCircle = false, BevelCuttingType bevelCutting = BevelCuttingType.Side)
	{
		throw new NotImplementedException();
	}

	public override UnitPoint[] GetPolylinePoints(bool isAllPoints)
	{
		return SplineParam.SplinePoints.ToArray();
	}

	public override UnitPoint[] GetPolyLinePointsForDirection()
	{
		return GetPolylinePoints(isAllPoints: false);
	}

	public override UnitPoint GetNearestPointOnShape(UnitPoint referencePoint, CommonEnums.eNearestPointType type)
	{
		throw new NotImplementedException();
	}

	public override UnitPoint Minimum()
	{
		return new UnitPoint(SplineParam.Points.Min((UnitPoint unitPoint_0) => unitPoint_0.XWhole), SplineParam.SplinePoints.Min((UnitPoint unitPoint_0) => unitPoint_0.YWhole));
	}

	public override UnitPoint Maximum()
	{
		return new UnitPoint(SplineParam.Points.Max((UnitPoint unitPoint_0) => unitPoint_0.XWhole), SplineParam.SplinePoints.Max((UnitPoint unitPoint_0) => unitPoint_0.YWhole));
	}

	public static SplineTool GetSpline(SplineParameter splineParameter_0)
	{
		return new SplineTool(splineParameter_0);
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

	public override EntityObject GetNetDXFEntity()
	{
		List<Vector3> list = new List<Vector3>();
		for (int i = 0; i < SplineParam.ControlPoints.Count; i++)
		{
			list.Add(new Vector3(SplineParam.ControlPoints[i].X, SplineParam.ControlPoints[i].Y, 0.0));
		}
		var knots = SplineParam.KnotVector.Select(knot => (double)knot);
		Spline spline = new Spline(list, null, knots, (short)SplineParam.Degree, closedPeriodic: false);
		spline.Color = new AciColor(OperationMode.ToColorCode());
		return spline;
	}

	public override void OnMouseUp(ICanvas canvas, UnitPoint point)
	{
		base.OnMouseUp(canvas, point);
		mLastMouseDownPoint = point;
	}

	protected override List<ISnapPoint> CalculateSnapPoints(CommonEnums.SnapPointMode snapPointMode, ICanvas canvas, SnapPointSettings snapPointSettings, UnitPoint mousePoint, IDrawObject newDrawingObject)
	{
		List<ISnapPoint> list = new List<ISnapPoint>();
		if (snapPointSettings.VertexSnapPointEnable)
		{
			if (snapPointMode == CommonEnums.SnapPointMode.NonCalculative)
			{
				UnitPoint[] points = ShapeParam.Points;
				foreach (UnitPoint unitPoint_ in points)
				{
					list.Add(new VertextSnapPoint(canvas, this, unitPoint_));
				}
			}
			else
			{
				list.Add(new VertextSnapPoint(canvas, this, ShapeParam.Points.First()));
				list.Add(new VertextSnapPoint(canvas, this, ShapeParam.Points.Last()));
			}
		}
		return list;
	}

	protected override void NonCalculativeSnapPoints(ICanvas canvas, SnapPointSettings snapPointSettings, UnitPoint mousePoint, IDrawObject newDrawingObject)
	{
		List<ISnapPoint> list = new List<ISnapPoint>();
		UnitPoint[] points = ShapeParam.Points;
		foreach (UnitPoint unitPoint_ in points)
		{
			list.Add(new VertextSnapPoint(canvas, this, unitPoint_));
		}
		ShapeParam.AddNonCalculativeSnapPoints(CommonEnums.SnapPointType.VertexSnapPoint, list);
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
	private static System.Windows.Point smethod_2(UnitPoint unitPoint_0)
	{
		return unitPoint_0.DrawingPoint;
	}

	[CompilerGenerated]
	private static System.Windows.Point smethod_3(UnitPoint unitPoint_0)
	{
		return unitPoint_0.DrawingPoint;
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

	[CompilerGenerated]
	private static double smethod_6(UnitPoint unitPoint_0)
	{
		return unitPoint_0.XWhole;
	}

	[CompilerGenerated]
	private static double smethod_7(UnitPoint unitPoint_0)
	{
		return unitPoint_0.YWhole;
	}

	[CompilerGenerated]
	private static double smethod_8(float float_0)
	{
		return float_0;
	}
}
