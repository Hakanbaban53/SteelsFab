using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using System.Windows;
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
public partial class EllipseTool : IDrawObject
{
	public EllipseParameter EllipseParam => (EllipseParameter)ShapeParam;

	public override CommonEnums.eShape ObjectType => CommonEnums.eShape.Ellipse;

	public override int MaxDrawingPoints => 4;

	public override bool IsCloseShape => EllipseParam.IsFullEllipse;

	public static EllipseTool GetEllipse(EllipseParameter ellipseParameter_0)
	{
		return new EllipseTool(ellipseParameter_0);
	}

	public static EllipseTool GetEllipse(UnitPoint unitPoint_0)
	{
		return new EllipseTool(unitPoint_0);
	}

	private EllipseTool(EllipseParameter ellipseParameter_0)
	{
		ShapeParam = new EllipseParameter(ellipseParameter_0);
		ellipseParameter_0.CloneExtraPropertiesTo(EllipseParam);
	}

	private EllipseTool(UnitPoint unitPoint_0)
	{
		ShapeParam = new EllipseParameter(unitPoint_0);
	}

	protected override IDrawObject CloneMembers()
	{
		return GetEllipse(EllipseParam);
	}

	public override CommonEnums.eDrawObjectMouseDown GetMouseDownDrawingStatus()
	{
		if (PointToDraw != 1 && PointToDraw != 2)
		{
			return CommonEnums.eDrawObjectMouseDown.DoneRepeatNew;
		}
		return CommonEnums.eDrawObjectMouseDown.Continue;
	}

	public override void DrawShape(CommonEnums.eDrawingColorType colorType, ICanvas canvas)
	{
		if (!EllipseParam.IsFullEllipse)
		{
			UnitPoint startPoint = EllipseParam.StartPoint;
			UnitPoint endPoint = EllipseParam.EndPoint;
			System.Windows.Point drawingPoint = EllipseParam.CenterPoint.DrawingPoint;
			SteelsCAM.CadCam.WPFCanvas.Display.DrawEllipticalArc(drawingPoint.X, drawingPoint.Y, EllipseParam.XRadius, EllipseParam.YRadius, startPoint.DrawingPoint, endPoint.DrawingPoint, EllipseParam.Angle, CommonEnums.eArc3PDirection.kCCW, EllipseParam.SweepAngleR, SteelsCAM.CadCam.WPFCanvas.Display.PenFromEnum(colorType));
		}
		else
		{
			SteelsCAM.CadCam.WPFCanvas.Display.DrawEllipse(EllipseParam.XRadius, EllipseParam.YRadius, EllipseParam.CenterPoint.DrawingPoint.X, EllipseParam.CenterPoint.DrawingPoint.Y, EllipseParam.Angle, colorType);
		}
	}

	public override void DrawShapeDx(RenderTargetD2D target, ICanvas canvas, Avalonia.Media.IBrush lineBrush, Avalonia.Media.IDashStyle strokeStyle, float strokeWidth)
	{
		UnitPoint centerPoint = EllipseParam.CenterPoint;
		if (!EllipseParam.IsFullEllipse)
		{
			UnitPoint startPoint = EllipseParam.StartPoint;
			UnitPoint endPoint = EllipseParam.EndPoint;
			SteelsCAM.CadCam.Directx2D.Display.Instance.DrawEllipticalArc(target, lineBrush, strokeStyle, strokeWidth, centerPoint, startPoint, endPoint, (float)EllipseParam.XRadius, (float)EllipseParam.YRadius, (float)EllipseParam.Angle, (float)EllipseParam.SweepAngleR, CommonEnums.eArc3PDirection.kCCW);
		}
		else
		{
			SteelsCAM.CadCam.Directx2D.Display.Instance.DrawEllipse(target, lineBrush, strokeStyle, strokeWidth, centerPoint, (float)EllipseParam.XRadius, (float)EllipseParam.YRadius, (float)EllipseParam.Angle);
		}
	}

	private double method_0(UnitPoint unitPoint_0)
	{
		UnitPoint centerPoint = EllipseParam.CenterPoint;
		double yRadius = EllipseParam.YRadius;
		double d = (unitPoint_0.YWhole - centerPoint.YWhole) / yRadius;
		double num = Math.Asin(d) * (180.0 / Math.PI);
		num = (360.0 + num) % 360.0;
		double num2 = 180.0 - num;
		num2 = (360.0 + num2) % 360.0;
		UnitPoint unitPoint_1 = CircleHelper.PointOnCircle(centerPoint, yRadius, num * (Math.PI / 180.0));
		UnitPoint unitPoint_2 = CircleHelper.PointOnCircle(centerPoint, yRadius, num2 * (Math.PI / 180.0));
		double num3 = PointHelper.Distance(unitPoint_0, unitPoint_1);
		double num4 = PointHelper.Distance(unitPoint_0, unitPoint_2);
		if (num3 < num4)
		{
			return num * (Math.PI / 180.0);
		}
		return num2 * (Math.PI / 180.0);
	}

	public override void QuickDrawShape(ICanvas canvas)
	{
		SteelsCAM.CadCam.WPFCanvas.Display.QuickDrawEllipse(EllipseParam.XRadius, EllipseParam.YRadius, EllipseParam.CenterPoint.X, EllipseParam.CenterPoint.Y, EllipseParam.Angle);
	}

	public override string GetInfoAsString()
	{
		EllipseParam.AnglePoint(Angle, EllipseParam.XRadius);
		EllipseParam.AnglePoint(90 + Angle, EllipseParam.YRadius);
		EllipseParam.AnglePoint(180 + Angle, EllipseParam.XRadius);
		EllipseParam.AnglePoint(270 + Angle, EllipseParam.YRadius);
		return string.Format(CustomResourceManager.GetUIMessage("ELLIPSE") + " : " + CustomResourceManager.GetUIMessage("CENTER_POINT") + "={0} : {1} | " + CustomResourceManager.GetUIMessage("RADIUS") + "={2} : {3} ", EllipseParam.CenterPoint.X.RoundToThreePrecision().ToString(Thread.CurrentThread.CurrentUICulture), EllipseParam.CenterPoint.Y.RoundToThreePrecision().ToString(Thread.CurrentThread.CurrentUICulture), EllipseParam.XRadius.RoundToThreePrecision().ToString(Thread.CurrentThread.CurrentUICulture), EllipseParam.YRadius.RoundToThreePrecision().ToString(Thread.CurrentThread.CurrentUICulture));
	}

	public override RectangleF GetRectangle()
	{
		return ScreenUtils.GetRect(GetPolylinePoints(isAllPoints: true));
	}

	public override Envelope GetEnvelope()
	{
		return ScreenUtils.smethod_4(GetPolylinePoints(isAllPoints: true));
	}

	public override bool GetPointInShape(ICanvas canvas, UnitPoint point)
	{
		if (!GetBoundingRect().Contains(new PointF(point.XWhole, point.YWhole)))
		{
			return false;
		}
		if (CircleHelper.PointInPoint(EllipseParam.CenterPoint, point, canvas.CoOrdinateSys.GetHitWidth()))
		{
			return true;
		}
		return EllipseHelper.IsPointOnEllipse(EllipseParam, point, canvas.CoOrdinateSys.GetHitWidth());
	}

	public override int IsHitPoint(ICanvas canvas, UnitPoint pointtocheck)
	{
		PointToEdit = -1;
		int num = 1;
		while (true)
		{
			if (num < ShapeParam.Points.Length)
			{
				if (num != 1 && num != 3)
				{
					if (CircleHelper.CircleHitPoint(ShapeParam.Points[num], canvas.CoOrdinateSys.GetHitWidth(), pointtocheck))
					{
						PointToEdit = 4;
						return PointToEdit;
					}
				}
				else if (CircleHelper.CircleHitPoint(ShapeParam.Points[num], canvas.CoOrdinateSys.GetHitWidth(), pointtocheck))
				{
					break;
				}
				num++;
				continue;
			}
			return PointToEdit;
		}
		PointToEdit = 2;
		return PointToEdit;
	}

	public override UnitPoint GetCenterPoint()
	{
		return EllipseParam.CenterPoint;
	}

	public Entity GetDXFEntity_1()
	{
		double double_;
		double double_2;
		double double_3;
		if (EllipseParam.XRadius < EllipseParam.YRadius)
		{
			double_ = EllipseParam.XRadius / EllipseParam.YRadius;
			double yRadius = EllipseParam.YRadius;
			double_2 = yRadius * Math.Cos(-Math.PI / 180.0 * EllipseParam.Angle);
			double_3 = yRadius * Math.Sin(-Math.PI / 180.0 * EllipseParam.Angle);
		}
		else
		{
			double_ = EllipseParam.YRadius / EllipseParam.XRadius;
			double yRadius = EllipseParam.XRadius;
			double_2 = yRadius * Math.Sin(Math.PI / 180.0 * EllipseParam.Angle);
			double_3 = yRadius * Math.Cos(Math.PI / 180.0 * EllipseParam.Angle);
		}
		return new DXFLibrary.Ellipse(EllipseParam.CenterPoint.X, EllipseParam.CenterPoint.Y, double_3, double_2, double_, 0.0, Convert.ToSingle(Math.PI * 2.0), "0", OperationMode.ToColorCode());
	}

	public override void GetGCodeEntity(StreamWriter sr, bool isCircle = false, BevelCuttingType bevelCutting = BevelCuttingType.Side)
	{
		UnitPoint[] polylinePoints = GetPolylinePoints(isAllPoints: false);
		for (int i = 1; i < polylinePoints.Length; i++)
		{
			sr.WriteGcodeLine("G00 X" + polylinePoints[i - 1].X + " Y" + polylinePoints[i - 1].Y);
			sr.WriteGcodeLine("G01 X" + polylinePoints[i].X + " Y" + polylinePoints[i].Y);
		}
	}

	protected UnitPoint AngleStartPoint(double double_0)
	{
		return CircleHelper.PointOnCircle(EllipseParam.CenterPoint, EllipseParam.YRadius, ConversionHelper.DegressToRadians(double_0));
	}

	protected UnitPoint AngleEndPoint(double double_0)
	{
		return CircleHelper.PointOnCircle(EllipseParam.CenterPoint, EllipseParam.XRadius, ConversionHelper.DegressToRadians(double_0));
	}

	public override void ScaleShape(SizeF scaleSize, UnitPoint referencePoint)
	{
		UnitPoint[] array = new UnitPoint[ShapeParam.Points.Length];
		for (int i = 1; i <= ShapeParam.Points.Length; i++)
		{
			ref UnitPoint reference = ref array[i - 1];
			reference = PointHelper.GetScallingOffset(ShapeParam.Points[i - 1], scaleSize, referencePoint);
		}
		EllipseParam.XRadius = PointHelper.Distance(array[0], array[1]);
		EllipseParam.YRadius = PointHelper.Distance(array[0], array[2]);
		ShapeParam.Points = array;
	}

	public override UnitPoint[] GetPolylinePoints(bool isAllPoints)
	{
		double num = 0.0;
		double num2 = 360.0;
		double num3 = 360.0;
		int num4 = (isAllPoints ? 1 : 5);
		int num5 = num4;
		if (!EllipseParam.IsFullEllipse)
		{
			num = EllipseParam.StartAngleR * (180.0 / Math.PI);
			num2 = EllipseParam.SweepAngleR * (180.0 / Math.PI);
			num3 = num + num2;
			num5 = Convert.ToInt32(num + ((double)num4 - num % (double)num4));
		}
		List<UnitPoint> list = new List<UnitPoint>();
		list.Add(EllipseHelper.GetPointOnEllipse(this, num));
		for (double num6 = num5; num6 < num3; num6 += (double)num4)
		{
			list.Add(EllipseHelper.GetPointOnEllipse(this, num6));
		}
		list.Add(EllipseHelper.GetPointOnEllipse(this, num3));
		return list.ToArray();
	}

	public override UnitPoint[] GetPolyLinePointsForDirection()
	{
		double num = 0.0;
		double num2 = 360.0;
		double num3 = 360.0;
		double num4 = 90.0;
		double num5 = num4;
		if (!EllipseParam.IsFullEllipse)
		{
			num4 *= 180.0 / Math.PI;
			num = EllipseParam.StartAngleR * (180.0 / Math.PI);
			num2 = EllipseParam.SweepAngleR * (180.0 / Math.PI);
			num3 = num + num2;
			num5 = Convert.ToInt32(num + (num4 - num % num4));
		}
		List<UnitPoint> list = new List<UnitPoint>();
		list.Add(EllipseHelper.GetPointOnEllipse(this, num));
		for (double num6 = num5; num6 < num3; num6 += num4)
		{
			list.Add(EllipseHelper.GetPointOnEllipse(this, num6));
		}
		list.Add(EllipseHelper.GetPointOnEllipse(this, num3));
		return list.ToArray();
	}

	public override IDrawObject Offset(double offsetBy, bool isInsideOffset, CloseShapeTool closeShape, bool canResolveLoops = true)
	{
		EllipseParameter ellipseParameter = OffsetHelper.OffsetEllipse(EllipseParam, offsetBy, isInsideOffset);
		if (!(ellipseParameter.XRadius <= 0.0) && ellipseParameter.YRadius > 0.0)
		{
			return ShapeFactory.CreateShape(CommonEnums.eShape.Ellipse, ellipseParameter);
		}
		return null;
	}

	public override UnitPoint GetNearestPointOnShape(UnitPoint referencePoint, CommonEnums.eNearestPointType type)
	{
		double num = 0.0;
		UnitPoint[] points = EllipseParam.Points;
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

	public override List<EndPointsInfo> GetEndPointsInfo()
	{
		throw new NotImplementedException();
	}

	public override UnitPoint CenterOfGravity()
	{
		return EllipseParam.CenterPoint;
	}

	public override double Area()
	{
		return Math.PI * EllipseParam.XRadius * EllipseParam.YRadius;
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

	public override Entity GetDXFEntity()
	{
		UnitPoint unitPoint = HitUtil.LineEndpointFloating(new UnitPoint(0.0, 0.0), ConversionHelper.DegressToRadians(EllipseParam.Angle), EllipseParam.XRadius, bool_0: false);
		double xWhole = unitPoint.XWhole;
		double yWhole = unitPoint.YWhole;
		double double_ = 0.0;
		double double_2 = Math.PI * 2.0;
		if (!EllipseParam.IsFullEllipse)
		{
			double_ = method_0(EllipseParam.StartPoint);
			double_2 = method_0(EllipseParam.EndPoint);
		}
		return new DXFLibrary.Ellipse(EllipseParam.CenterPoint.XWhole, EllipseParam.CenterPoint.YWhole, xWhole, yWhole, EllipseParam.YRadius / EllipseParam.XRadius, double_, double_2, "0", OperationMode.ToColorCode());
	}

	public override EntityObject GetNetDXFEntity()
	{
		bool flag;
		double num = ((flag = EllipseParam.XRadius < EllipseParam.YRadius) ? EllipseParam.YRadius : EllipseParam.XRadius);
		double num2 = (flag ? EllipseParam.XRadius : EllipseParam.YRadius);
		double num3 = EllipseParam.Angle;
		if (flag)
		{
			num3 += 90.0;
		}
		netDxf.Entities.Ellipse ellipse = new netDxf.Entities.Ellipse(new Vector2(EllipseParam.CenterPoint.XWhole, EllipseParam.CenterPoint.YWhole), num * 2.0, num2 * 2.0);
		ellipse.Color = new AciColor(OperationMode.ToColorCode());
		netDxf.Entities.Ellipse ellipse2 = ellipse;
		if (!EllipseParam.IsFullEllipse)
		{
			ellipse2.StartAngle = LineHelper.LineAngle(EllipseParam.CenterPoint, EllipseParam.StartPoint);
			ellipse2.EndAngle = LineHelper.LineAngle(EllipseParam.CenterPoint, EllipseParam.EndPoint);
		}
		ellipse2.Rotation = num3;
		return ellipse2;
	}

	protected override List<ISnapPoint> CalculateSnapPoints(CommonEnums.SnapPointMode snapPointMode, ICanvas canvas, SnapPointSettings snapPointSettings, UnitPoint mousePoint, IDrawObject newDrawingObject)
	{
		List<ISnapPoint> list = new List<ISnapPoint>();
		UnitPoint unitPoint_ = EllipseParam.Points[1];
		double num = LineHelper.LineAngle(EllipseParam.CenterPoint, unitPoint_);
		double num2 = num + 359.0;
		if (!EllipseParam.IsFullEllipse)
		{
			num *= 180.0 / Math.PI;
			num2 *= 180.0 / Math.PI;
			if (num2 < num)
			{
				num2 += 360.0;
			}
		}
		int num3 = 0;
		if (snapPointSettings.QuadrantSnapPointEnable)
		{
			num3 = 90;
		}
		if (snapPointSettings.DivisionSnapPointEnable)
		{
			num3 = 45;
		}
		if (num3 > 0)
		{
			int num4 = 0;
			while (num < num2)
			{
				UnitPoint pointOnEllipseUsingLinearEqn = EllipseHelper.GetPointOnEllipseUsingLinearEqn(EllipseParam, ConversionHelper.DegressToRadians(num4));
				if (EllipseHelper.IsPointOnEllipse(EllipseParam, pointOnEllipseUsingLinearEqn))
				{
					ISnapPoint snapPoint = null;
					snapPoint = ((snapPointMode != CommonEnums.SnapPointMode.Calculative) ? ((SnapPointBase)new VertextSnapPoint(canvas, this, pointOnEllipseUsingLinearEqn)) : ((SnapPointBase)new QuadrantSnapPoint(canvas, this, pointOnEllipseUsingLinearEqn)));
					list.Add(snapPoint);
				}
				num += (double)num3;
				num4 += num3;
			}
		}
		if (!EllipseParam.IsFullEllipse && (snapPointSettings.QuadrantSnapPointEnable || snapPointSettings.DivisionSnapPointEnable))
		{
			UnitPoint pointOnEllipseUsingLinearEqn2 = EllipseHelper.GetPointOnEllipseUsingLinearEqn(EllipseParam, ConversionHelper.DegressToRadians(num));
			VertextSnapPoint item = new VertextSnapPoint(canvas, this, pointOnEllipseUsingLinearEqn2);
			list.Add(item);
			pointOnEllipseUsingLinearEqn2 = EllipseHelper.GetPointOnEllipseUsingLinearEqn(EllipseParam, ConversionHelper.DegressToRadians(num2));
			item = new VertextSnapPoint(canvas, this, pointOnEllipseUsingLinearEqn2);
			list.Add(item);
		}
		if (snapPointSettings.CenterSnapPointEnable)
		{
			CenterSnapPoint item2 = new CenterSnapPoint(canvas, this, EllipseParam.CenterPoint);
			list.Add(item2);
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
			if (snapPointSettings.TangentSnapPointEnable)
			{
				UnitPoint unitPoint2 = SnapPointHelper.smethod_3(canvas, newDrawingObject, this, mousePoint);
				if (unitPoint2 != UnitPoint.Empty)
				{
					list.Add(new TangentSnapPoint(canvas, this, unitPoint2));
				}
			}
			if (snapPointSettings.IntersectSnapPointEnable && canvas.DataModel.ActiveDrawingObjects.Count >= 2)
			{
				list.AddRange(CalculateIntersectingSnapPoints(canvas, mousePoint));
			}
			if (snapPointSettings.NearestSnapPointEnable)
			{
				UnitPoint unitPoint3 = SnapPointHelper.smethod_4(canvas, newDrawingObject, this, mousePoint);
				if (unitPoint3 != UnitPoint.Empty)
				{
					list.Add(new NearestSnapPoint(canvas, this, unitPoint3));
				}
			}
		}
		return list;
	}

	protected override void NonCalculativeSnapPoints(ICanvas canvas, SnapPointSettings snapPointSettings, UnitPoint mousePoint, IDrawObject newDrawingObject)
	{
		List<ISnapPoint> list = new List<ISnapPoint>();
		UnitPoint unitPoint_ = EllipseParam.Points[1];
		double num = LineHelper.LineAngle(EllipseParam.CenterPoint, unitPoint_);
		double num2 = num + 359.0;
		if (!EllipseParam.IsFullEllipse)
		{
			num *= 180.0 / Math.PI;
			num2 *= 180.0 / Math.PI;
			if (num2 < num)
			{
				num2 += 360.0;
			}
		}
		int num3 = 45;
		int num4 = 0;
		while (num < num2)
		{
			UnitPoint pointOnEllipseUsingLinearEqn = EllipseHelper.GetPointOnEllipseUsingLinearEqn(EllipseParam, ConversionHelper.DegressToRadians(num4));
			if (EllipseHelper.IsPointOnEllipse(EllipseParam, pointOnEllipseUsingLinearEqn))
			{
				VertextSnapPoint item = new VertextSnapPoint(canvas, this, pointOnEllipseUsingLinearEqn);
				list.Add(item);
			}
			num += (double)num3;
			num4 += num3;
		}
		if (!EllipseParam.IsFullEllipse)
		{
			list = new List<ISnapPoint>();
			UnitPoint pointOnEllipseUsingLinearEqn2 = EllipseHelper.GetPointOnEllipseUsingLinearEqn(EllipseParam, ConversionHelper.DegressToRadians(num));
			VertextSnapPoint item2 = new VertextSnapPoint(canvas, this, pointOnEllipseUsingLinearEqn2);
			list.Add(item2);
			pointOnEllipseUsingLinearEqn2 = EllipseHelper.GetPointOnEllipseUsingLinearEqn(EllipseParam, ConversionHelper.DegressToRadians(num2));
			item2 = new VertextSnapPoint(canvas, this, pointOnEllipseUsingLinearEqn2);
			list.Add(item2);
		}
		ShapeParam.AddNonCalculativeSnapPoints(CommonEnums.SnapPointType.VertexSnapPoint, list);
		list = new List<ISnapPoint>();
		CenterSnapPoint item3 = new CenterSnapPoint(canvas, this, EllipseParam.CenterPoint);
		list.Add(item3);
		ShapeParam.AddNonCalculativeSnapPoints(CommonEnums.SnapPointType.CenterSnapPoint, list);
	}
}
