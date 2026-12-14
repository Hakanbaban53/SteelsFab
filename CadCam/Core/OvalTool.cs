using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using SteelsCAM.CadCam.Directx2D;
using SteelsCAM.CadCam.ShapeHelpers;
using SteelsCAM.CommonResources;
using SteelsCAM.DrawingGeometry;
using netDxf.Entities;
using DXFLibrary;
using ProtoBuf;

namespace SteelsCAM.CadCam;

[Serializable]
[ProtoContract(SkipConstructor = true)]
public class OvalTool : IDrawObject
{
	[CompilerGenerated]
	private sealed class Class1379
	{
		public CommonEnums.eDrawingColorType eDrawingColorType_0;

		public ICanvas icanvas_0;

		public void method_0(IDrawObject idrawObject_0)
		{
			idrawObject_0.DrawShape(eDrawingColorType_0, icanvas_0);
		}
	}

	[CompilerGenerated]
	private sealed class Class1381
	{
		public ICanvas icanvas_0;

		public UnitPoint unitPoint_0;

		public bool method_0(IDrawObject idrawObject_0)
		{
			return idrawObject_0.GetPointInShape(icanvas_0, unitPoint_0);
		}
	}

	[CompilerGenerated]
	private sealed class Class1382
	{
		public List<UnitPoint> list_0;

		public void method_0(UnitPoint[] unitPoint_0)
		{
			list_0.AddRange(unitPoint_0);
		}
	}

	[CompilerGenerated]
	private sealed class Class1383
	{
		public StreamWriter streamWriter_0;

		public bool bool_0;

		public void method_0(IDrawObject idrawObject_0)
		{
			idrawObject_0.GetGCodeEntity(streamWriter_0, bool_0);
		}
	}

	[CompilerGenerated]
	private sealed class Class1384
	{
		public List<UnitPoint> list_0;

		public bool bool_0;

		public void method_0(IDrawObject idrawObject_0)
		{
			list_0.AddRange(idrawObject_0.GetPolylinePoints(bool_0));
		}
	}

	[CompilerGenerated]
	private sealed class Class1385
	{
		public List<UnitPoint> list_0;

		public void method_0(IDrawObject idrawObject_0)
		{
			list_0.AddRange(idrawObject_0.GetPolyLinePointsForDirection());
		}
	}

	[CompilerGenerated]
	private sealed class Class1386
	{
		public double double_0;

		public UnitPoint unitPoint_0;

		public void method_0(IDrawObject idrawObject_0)
		{
			idrawObject_0.RotateShape(double_0, unitPoint_0);
		}
	}

	public OvalParameter OvalParam => (OvalParameter)ShapeParam;

	public override bool IsCloseShape => true;

	public override CommonEnums.eShape ObjectType => CommonEnums.eShape.Oval;

	public override int MaxDrawingPoints => 2;

	public override List<EndPointsInfo> GetEndPointsInfo()
	{
		throw new NotImplementedException();
	}

	protected override IDrawObject CloneMembers()
	{
		return GetOval(OvalParam);
	}

	public override CommonEnums.eDrawObjectMouseDown GetMouseDownDrawingStatus()
	{
		if (PointToDraw == 0)
		{
			return CommonEnums.eDrawObjectMouseDown.Continue;
		}
		return CommonEnums.eDrawObjectMouseDown.DoneRepeatNew;
	}

	public override void DrawShape(CommonEnums.eDrawingColorType colorType, ICanvas canvas)
	{
		OvalParam.DrawingObjects.ForEach((IDrawObject idrawObject_0) =>
		{
			idrawObject_0.DrawShape(colorType, canvas);
		});
	}

	public override void DrawShapeDx(RenderTargetD2D target, ICanvas canvas, Avalonia.Media.IBrush lineBrush, Avalonia.Media.IDashStyle strokeStyle, float strokeWidth)
	{
		OvalParam.DrawingObjects.ForEach((IDrawObject idrawObject_0) =>
		{
			idrawObject_0.DrawShapeDx(target, canvas, lineBrush, strokeStyle, strokeWidth);
		});
	}

	public override string GetInfoAsString()
	{
		return string.Format(CustomResourceManager.GetUIMessage("ELLIPSE") + " : " + CustomResourceManager.GetUIMessage("CENTER_POINT") + "={0} : {1} | " + CustomResourceManager.GetUIMessage("WIDTH") + "={2}  | " + CustomResourceManager.GetUIMessage("HEIGHT") + " {3} ", OvalParam.StartPoint.X.RoundToThreePrecision().ToString(Thread.CurrentThread.CurrentUICulture), OvalParam.StartPoint.Y.RoundToThreePrecision().ToString(Thread.CurrentThread.CurrentUICulture), OvalParam.Width.RoundToThreePrecision().ToString(Thread.CurrentThread.CurrentUICulture), OvalParam.Height.RoundToThreePrecision().ToString(Thread.CurrentThread.CurrentUICulture));
	}

	public override RectangleF GetRectangle()
	{
		return RectangleHelper.GetBoundingRectangle(OvalParam.DrawingObjects);
	}

	public override Envelope GetEnvelope()
	{
		return ScreenUtils.smethod_5(OvalParam.DrawingObjects);
	}

	public override bool GetPointInShape(ICanvas canvas, UnitPoint point)
	{
		return OvalParam.DrawingObjects.Any((IDrawObject idrawObject_0) => idrawObject_0.GetPointInShape(canvas, point));
	}

	public override int IsHitPoint(ICanvas canvas, UnitPoint pointToCheck)
	{
		PointToEdit = -1;
		foreach (LineTool item in OvalParam.DrawingObjects.Where((IDrawObject idrawObject_0) => idrawObject_0.ObjectType == CommonEnums.eShape.Line))
		{
			int num = item.IsHitPoint(canvas, pointToCheck);
			if (num > 0)
			{
				PointToEdit = 4;
				return PointToEdit;
			}
		}
		foreach (ArcTool item2 in OvalParam.DrawingObjects.Where((IDrawObject idrawObject_0) => idrawObject_0.ObjectType == CommonEnums.eShape.Arc))
		{
			int num2 = item2.IsHitPoint(canvas, pointToCheck);
			if (num2 > 0)
			{
				PointToEdit = 2;
				return PointToEdit;
			}
		}
		return PointToEdit;
	}

	public override UnitPoint GetCenterPoint()
	{
		return OvalParam.StartPoint;
	}

	public override Entity GetDXFEntity()
	{
		List<UnitPoint[]> list = OvalParam.DrawingObjects.Select((IDrawObject idrawObject_0) => idrawObject_0.GetPolylinePoints(isAllPoints: true)).ToList();
		List<UnitPoint> list_0 = new List<UnitPoint>();
		list.ForEach((UnitPoint[] unitPoint_0) =>
		{
			list_0.AddRange(unitPoint_0);
		});
		PolyLineParameter polyLineParameter_ = new PolyLineParameter(list_0.ToArray());
		PolyLineTool polyLine = PolyLineTool.GetPolyLine(polyLineParameter_);
		return polyLine.GetDXFEntity();
	}

	public List<Entity> GetAllDXFEntity()
	{
		return OvalParam.DrawingObjects.Select((IDrawObject idrawObject_0) => idrawObject_0.GetDXFEntity()).ToList();
	}

	public override void GetGCodeEntity(StreamWriter sr, bool hasBevelLead = false, BevelCuttingType bevelCutting = BevelCuttingType.Side)
	{
		OvalParam.DrawingObjects.ForEach((IDrawObject idrawObject_0) =>
		{
			idrawObject_0.GetGCodeEntity(sr, hasBevelLead);
		});
	}

	public override UnitPoint[] GetPolylinePoints(bool isAllPoints)
	{
		List<UnitPoint> list_0 = new List<UnitPoint>();
		OvalParam.DrawingObjects.ForEach((IDrawObject idrawObject_0) =>
		{
			list_0.AddRange(idrawObject_0.GetPolylinePoints(isAllPoints));
		});
		return list_0.ToArray();
	}

	public override UnitPoint[] GetPolyLinePointsForDirection()
	{
		List<UnitPoint> list_0 = new List<UnitPoint>();
		OvalParam.DrawingObjects.ForEach((IDrawObject idrawObject_0) =>
		{
			list_0.AddRange(idrawObject_0.GetPolyLinePointsForDirection());
		});
		return list_0.ToArray();
	}

	public override UnitPoint GetNearestPointOnShape(UnitPoint referencePoint, CommonEnums.eNearestPointType type)
	{
		double num = 0.0;
		UnitPoint[] points = OvalParam.Points;
		num = PointHelper.Distance(referencePoint, points[1]);
		UnitPoint result = points[1];
		for (int i = 2; i < points.Length; i++)
		{
			double num2 = PointHelper.Distance(referencePoint, points[i]);
			if (num2 < num)
			{
				result = points[i];
				num = num2;
			}
		}
		return result;
	}

	public override UnitPoint Minimum()
	{
		UnitPoint[] polylinePoints = GetPolylinePoints(isAllPoints: true);
		double xWhole = polylinePoints[0].XWhole;
		double yWhole = polylinePoints[0].YWhole;
		for (int i = 1; i < polylinePoints.Length; i++)
		{
			UnitPoint unitPoint = polylinePoints[i];
			if (unitPoint.XWhole < xWhole)
			{
				xWhole = unitPoint.XWhole;
			}
			if (unitPoint.YWhole < yWhole)
			{
				yWhole = unitPoint.YWhole;
			}
		}
		return new UnitPoint(xWhole, yWhole);
	}

	public override UnitPoint Maximum()
	{
		UnitPoint[] polylinePoints = GetPolylinePoints(isAllPoints: true);
		double xWhole = polylinePoints[0].XWhole;
		double yWhole = polylinePoints[0].YWhole;
		for (int i = 1; i < polylinePoints.Length; i++)
		{
			UnitPoint unitPoint = polylinePoints[i];
			if (unitPoint.XWhole > xWhole)
			{
				xWhole = unitPoint.XWhole;
			}
			if (unitPoint.YWhole > yWhole)
			{
				yWhole = unitPoint.YWhole;
			}
		}
		return new UnitPoint(xWhole, yWhole);
	}

	public override IDrawObject Offset(double offsetBy, bool isInsideOffset, CloseShapeTool closeShape, bool canResolveLoops = true)
	{
		OvalParameter ovalParameter = OffsetHelper.OffsetOval(OvalParam, offsetBy, isInsideOffset);
		if (ovalParameter == null)
		{
			return null;
		}
		return ShapeFactory.CreateShape(CommonEnums.eShape.Oval, ovalParameter);
	}

	public override void RotateShape(double degree, UnitPoint referencePoint)
	{
		OvalParam.DrawingObjects.ForEach((IDrawObject idrawObject_0) =>
		{
			idrawObject_0.RotateShape(degree, referencePoint);
		});
		OvalParam.StartPoint = PointHelper.GetRotatedPoint(OvalParam.StartPoint, referencePoint, degree);
		OvalParam.Angle += degree;
	}

	public static OvalTool GetOval(OvalParameter ovalParameter_0)
	{
		return new OvalTool(ovalParameter_0);
	}

	private OvalTool(OvalParameter ovalParameter_0)
	{
		ShapeParam = new OvalParameter(ovalParameter_0);
	}

	public override EntityObject GetNetDXFEntity()
	{
		throw new NotImplementedException();
	}

	[CompilerGenerated]
	private static bool smethod_0(IDrawObject idrawObject_0)
	{
		return idrawObject_0.ObjectType == CommonEnums.eShape.Line;
	}

	[CompilerGenerated]
	private static bool smethod_1(IDrawObject idrawObject_0)
	{
		return idrawObject_0.ObjectType == CommonEnums.eShape.Arc;
	}

	[CompilerGenerated]
	private static UnitPoint[] smethod_2(IDrawObject idrawObject_0)
	{
		return idrawObject_0.GetPolylinePoints(isAllPoints: true);
	}

	[CompilerGenerated]
	private static Entity smethod_3(IDrawObject idrawObject_0)
	{
		return idrawObject_0.GetDXFEntity();
	}
}
