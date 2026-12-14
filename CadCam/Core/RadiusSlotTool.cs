using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using SteelsCAM.CadCam.Directx2D;
using SteelsCAM.CadCam.ShapeHelpers;
using SteelsCAM.DrawingGeometry;
using netDxf.Entities;
using DXFLibrary;

namespace SteelsCAM.CadCam;

public class RadiusSlotTool : IDrawObject
{
	[CompilerGenerated]
	private sealed class Class1356
	{
		public CommonEnums.eDrawingColorType eDrawingColorType_0;

		public ICanvas icanvas_0;

		public void method_0(IDrawObject idrawObject_0)
		{
			idrawObject_0.DrawShape(eDrawingColorType_0, icanvas_0);
		}
	}

	[CompilerGenerated]
	private sealed class Class1358
	{
		public ICanvas icanvas_0;

		public UnitPoint unitPoint_0;

		public bool method_0(IDrawObject idrawObject_0)
		{
			return idrawObject_0.GetPointInShape(icanvas_0, unitPoint_0);
		}
	}

	[CompilerGenerated]
	private sealed class Class1359
	{
		public List<UnitPoint> list_0;

		public void method_0(UnitPoint[] unitPoint_0)
		{
			list_0.AddRange(unitPoint_0);
		}
	}

	[CompilerGenerated]
	private sealed class Class1360
	{
		public StreamWriter streamWriter_0;

		public bool bool_0;

		public void method_0(IDrawObject idrawObject_0)
		{
			idrawObject_0.GetGCodeEntity(streamWriter_0, bool_0);
		}
	}

	[CompilerGenerated]
	private sealed class Class1361
	{
		public List<UnitPoint> list_0;

		public bool bool_0;

		public void method_0(IDrawObject idrawObject_0)
		{
			list_0.AddRange(idrawObject_0.GetPolylinePoints(bool_0));
		}
	}

	[CompilerGenerated]
	private sealed class Class1362
	{
		public List<UnitPoint> list_0;

		public void method_0(IDrawObject idrawObject_0)
		{
			list_0.AddRange(idrawObject_0.GetPolyLinePointsForDirection());
		}
	}

	[CompilerGenerated]
	private sealed class Class1363
	{
		public double double_0;

		public UnitPoint unitPoint_0;

		public void method_0(IDrawObject idrawObject_0)
		{
			idrawObject_0.RotateShape(double_0, unitPoint_0);
		}
	}

	[CompilerGenerated]
	private static Func<IDrawObject, bool> func_0;

	[CompilerGenerated]
	private static Func<IDrawObject, bool> func_1;

	[CompilerGenerated]
	private static Func<IDrawObject, UnitPoint[]> func_2;

	[CompilerGenerated]
	private static Func<IDrawObject, Entity> func_3;

	public override bool IsCloseShape => true;

	public override CommonEnums.eShape ObjectType => CommonEnums.eShape.Oval;

	public override int MaxDrawingPoints => 2;

	public RadiusSlotParameter RadiusSlotParameter => (RadiusSlotParameter)ShapeParam;

	public override List<EndPointsInfo> GetEndPointsInfo()
	{
		throw new NotImplementedException();
	}

	protected override IDrawObject CloneMembers()
	{
		return GetRadiusSlot(RadiusSlotParameter);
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
		RadiusSlotParameter.DrawingObjects.ForEach((IDrawObject idrawObject_0) =>
		{
			idrawObject_0.DrawShape(colorType, canvas);
		});
	}

	public override void DrawShapeDx(RenderTargetD2D target, ICanvas canvas, Avalonia.Media.IBrush lineBrush, Avalonia.Media.IDashStyle strokeStyle, float strokeWidth)
	{
		RadiusSlotParameter.DrawingObjects.ForEach((IDrawObject idrawObject_0) =>
		{
			idrawObject_0.DrawShapeDx(target, canvas, lineBrush, strokeStyle, strokeWidth);
		});
	}

	public override string GetInfoAsString()
	{
		return string.Empty;
	}

	public override RectangleF GetRectangle()
	{
		return RectangleHelper.GetBoundingRectangle(RadiusSlotParameter.DrawingObjects);
	}

	public override Envelope GetEnvelope()
	{
		return ScreenUtils.smethod_5(RadiusSlotParameter.DrawingObjects);
	}

	public override bool GetPointInShape(ICanvas canvas, UnitPoint point)
	{
		return RadiusSlotParameter.DrawingObjects.Any((IDrawObject idrawObject_0) => idrawObject_0.GetPointInShape(canvas, point));
	}

	public override int IsHitPoint(ICanvas canvas, UnitPoint pointToCheck)
	{
		PointToEdit = -1;
		foreach (LineTool item in RadiusSlotParameter.DrawingObjects.Where((IDrawObject idrawObject_0) => idrawObject_0.ObjectType == CommonEnums.eShape.Line))
		{
			int num = item.IsHitPoint(canvas, pointToCheck);
			if (num > 0)
			{
				PointToEdit = 4;
				return PointToEdit;
			}
		}
		foreach (ArcTool item2 in RadiusSlotParameter.DrawingObjects.Where((IDrawObject idrawObject_0) => idrawObject_0.ObjectType == CommonEnums.eShape.Arc))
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
		return RadiusSlotParameter.CenterPoint;
	}

	public override Entity GetDXFEntity()
	{
		List<UnitPoint[]> list = RadiusSlotParameter.DrawingObjects.Select((IDrawObject idrawObject_0) => idrawObject_0.GetPolylinePoints(isAllPoints: true)).ToList();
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
		return RadiusSlotParameter.DrawingObjects.Select((IDrawObject idrawObject_0) => idrawObject_0.GetDXFEntity()).ToList();
	}

	public override void GetGCodeEntity(StreamWriter sr, bool hasBevelLead = false, BevelCuttingType bevelCutting = BevelCuttingType.Side)
	{
		RadiusSlotParameter.DrawingObjects.ForEach((IDrawObject idrawObject_0) =>
		{
			idrawObject_0.GetGCodeEntity(sr, hasBevelLead);
		});
	}

	public override UnitPoint[] GetPolylinePoints(bool isAllPoints)
	{
		List<UnitPoint> list_0 = new List<UnitPoint>();
		RadiusSlotParameter.DrawingObjects.ForEach((IDrawObject idrawObject_0) =>
		{
			list_0.AddRange(idrawObject_0.GetPolylinePoints(isAllPoints));
		});
		return list_0.ToArray();
	}

	public override UnitPoint[] GetPolyLinePointsForDirection()
	{
		List<UnitPoint> list_0 = new List<UnitPoint>();
		RadiusSlotParameter.DrawingObjects.ForEach((IDrawObject idrawObject_0) =>
		{
			list_0.AddRange(idrawObject_0.GetPolyLinePointsForDirection());
		});
		return list_0.ToArray();
	}

	public override UnitPoint GetNearestPointOnShape(UnitPoint referencePoint, CommonEnums.eNearestPointType type)
	{
		double num = 0.0;
		UnitPoint[] points = RadiusSlotParameter.Points;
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
		return null;
	}

	public override void RotateShape(double degree, UnitPoint referencePoint)
	{
		RadiusSlotParameter.CenterPoint = PointHelper.GetRotatedPoint(RadiusSlotParameter.CenterPoint, referencePoint, degree);
		RadiusSlotParameter.StartAngle += degree;
		RadiusSlotParameter.EndAngle += degree;
		RadiusSlotParameter.DrawingObjects.ForEach((IDrawObject idrawObject_0) =>
		{
			idrawObject_0.RotateShape(degree, referencePoint);
		});
	}

	public static RadiusSlotTool GetRadiusSlot(RadiusSlotParameter radiusSlotParameter_0)
	{
		return new RadiusSlotTool(radiusSlotParameter_0);
	}

	private RadiusSlotTool(RadiusSlotParameter radiusSlotParameter_0)
	{
		ShapeParam = new RadiusSlotParameter(radiusSlotParameter_0);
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
