using System;
using System.Collections.Generic;
using SteelsCAM.CadCam.Command;
using SteelsCAM.CadCam.WPFCanvas;
using SteelsCAM.DrawingGeometry;
using MessageBoxButtons = SteelsCAM.CadCam.CommonEnums.MessageBoxButtons;
using MessageBoxIcon = SteelsCAM.CadCam.CommonEnums.MessageBoxIcon;

namespace SteelsCAM.CadCam.ShapeHelpers;

public class OffsetHelper
{
	public enum DisconnectedPoints
	{
		S1S2,
		E1E2,
		S1E2,
		E1S2
	}

	public static void ProcessOffset_SharpCorner(WPFCommonCanvas wpfcommonCanvas_0, OffsetShape offsetShape_0)
	{
		if (offsetShape_0 == null)
		{
			return;
		}
		CAMShapeTool cAMShapeTool = wpfcommonCanvas_0.CreateCAMShape();
		if (cAMShapeTool == null)
		{
			Common.ShowMessage(CommonFunction.GetUIMessage("INVALID_SHAPE_FOR_OFFSET"), CommonFunction.GetUIMessage("CHECK_CLOSED_SHAPE"), MessageBoxButtons.Ok, MessageBoxIcon.Error);
			return;
		}
		CAMShapeTool cAMShapeTool2 = ShapeHelperExtended.OffsetCamShape_SharpCorner(cAMShapeTool, offsetShape_0.OffsetBy, offsetShape_0.OffsetInside, out var bool_);
		if (bool_)
		{
			wpfcommonCanvas_0.DataModel.AddObjects(wpfcommonCanvas_0.DataModel.ActiveLayer, cAMShapeTool2.GetDrawingObjects());
			if (!offsetShape_0.KeepOriginalShape)
			{
				wpfcommonCanvas_0.DataModel.DeleteObjects(wpfcommonCanvas_0.DataModel.SelectedObjects);
			}
		}
		else
		{
			Common.ShowMessage(CommonFunction.GetUIMessage("INVALID_SHAPE_FOR_OFFSET"), CommonFunction.GetUIMessage("Offset_Failure_Warning"));
		}
	}

	public static void ProcessOffset_SharpCorner(WPFCommonCanvas wpfcommonCanvas_0)
	{
		OffsetShape shapeOffset = WPFCommonCanvas.GetShapeOffset(5.0);
		if (shapeOffset != null)
		{
			shapeOffset.OffsetBy /= 2.0;
			ProcessOffset_SharpCorner(wpfcommonCanvas_0, shapeOffset);
		}
	}

	public static LineParameter OffsetLine(LineParameter lineParameter_0, double double_0, bool bool_0, CloseShapeTool closeShapeTool_0)
	{
		return OffsetLine(lineParameter_0.StartPoint, lineParameter_0.EndPoint, double_0, bool_0, closeShapeTool_0);
	}

	public static LineParameter OffsetLine(UnitPoint unitPoint_0, UnitPoint unitPoint_1, double double_0, bool bool_0, CloseShapeTool closeShapeTool_0)
	{
		UnitPoint unitPoint_2 = LineHelper.LineMidpointWhole(unitPoint_0, unitPoint_1);
		double num = LineHelper.LineAngleR(unitPoint_0, unitPoint_1, 0.0);
		PointHelper.Distance(unitPoint_0, unitPoint_1);
		double double_1 = num + Math.PI / 2.0;
		double double_2 = num + 4.71238898038469;
		UnitPoint unitPoint_3 = HitUtil.LineEndpoint(unitPoint_2, double_1, CommonConstants.InsideTestDistance, bool_0: false);
		UnitPoint unitPoint_4 = HitUtil.LineEndpoint(unitPoint_2, double_2, CommonConstants.InsideTestDistance, bool_0: false);
		UnitPoint p;
		UnitPoint p2;
		if (bool_0)
		{
			if (closeShapeTool_0.IsPointInside(unitPoint_3))
			{
				p = HitUtil.LineEndpoint(unitPoint_0, double_1, double_0, bool_0: false);
				p2 = HitUtil.LineEndpoint(unitPoint_1, double_1, double_0, bool_0: false);
			}
			else
			{
				p = HitUtil.LineEndpoint(unitPoint_0, double_2, double_0, bool_0: false);
				p2 = HitUtil.LineEndpoint(unitPoint_1, double_2, double_0, bool_0: false);
			}
		}
		else
		{
			bool flag = closeShapeTool_0.IsPointInside(unitPoint_3);
			bool flag2 = closeShapeTool_0.IsPointInside(unitPoint_4);
			if (flag && flag2)
			{
				unitPoint_3 = HitUtil.LineEndpoint(unitPoint_2, double_1, CommonConstants.InsideTestDistancePointFive, bool_0: false);
				unitPoint_4 = HitUtil.LineEndpoint(unitPoint_2, double_2, CommonConstants.InsideTestDistancePointFive, bool_0: false);
			}
			if (!closeShapeTool_0.IsPointInside(unitPoint_3))
			{
				p = HitUtil.LineEndpoint(unitPoint_0, double_1, double_0, bool_0: false);
				p2 = HitUtil.LineEndpoint(unitPoint_1, double_1, double_0, bool_0: false);
			}
			else
			{
				p = HitUtil.LineEndpoint(unitPoint_0, double_2, double_0, bool_0: false);
				p2 = HitUtil.LineEndpoint(unitPoint_1, double_2, double_0, bool_0: false);
			}
		}
		return new LineParameter(p, p2);
	}

	public static ArcParameter OffsetArc(ArcParameter arcParameter_0, double double_0, bool bool_0, CloseShapeTool closeShapeTool_0)
	{
		ArcParameter arcParameter = new ArcParameter(arcParameter_0.CenterPoint, arcParameter_0.Radius, arcParameter_0.StartAngle, arcParameter_0.EndAngle);
		ArcParameter arcParameter2 = new ArcParameter(arcParameter_0.CenterPoint, arcParameter_0.Radius, arcParameter_0.StartAngle, arcParameter_0.EndAngle);
		arcParameter.Radius += double_0;
		arcParameter2.Radius -= double_0;
		if (bool_0)
		{
			if (closeShapeTool_0.IsPointOnOrInside(arcParameter2.ArcCenter))
			{
				return arcParameter2;
			}
			return arcParameter;
		}
		if (!closeShapeTool_0.IsPointOnOrInside(arcParameter.ArcCenter))
		{
			return arcParameter;
		}
		return arcParameter2;
	}

	public static CurveParameter OffsetCurve(CurveParameter curveParameter_0, double double_0, bool bool_0, CloseShapeTool closeShapeTool_0, CommonEnums.eArc3PDirection eArc3PDirection_0)
	{
		CurveParameter curveParameter = new CurveParameter(curveParameter_0.CenterPoint, curveParameter_0.Radius, curveParameter_0.StartAngle, curveParameter_0.EndAngle);
		curveParameter.Direction = curveParameter_0.Direction;
		CurveParameter curveParameter2 = curveParameter;
		CurveParameter curveParameter3 = new CurveParameter(curveParameter_0.CenterPoint, curveParameter_0.Radius, curveParameter_0.StartAngle, curveParameter_0.EndAngle);
		curveParameter3.Direction = curveParameter_0.Direction;
		CurveParameter curveParameter4 = curveParameter3;
		curveParameter2.Radius += double_0;
		curveParameter2.UpdatePointFromRAndPoints();
		curveParameter4.Radius -= double_0;
		curveParameter4.UpdatePointFromRAndPoints();
		bool flag = eArc3PDirection_0 == curveParameter_0.Direction;
		if (bool_0)
		{
			if (flag)
			{
				return curveParameter4;
			}
			return curveParameter2;
		}
		if (flag)
		{
			return curveParameter2;
		}
		return curveParameter4;
	}

	public static CurveParameter OffsetCurve(CurveParameter curveParameter_0, double double_0, bool bool_0, CloseShapeTool closeShapeTool_0)
	{
		CurveParameter curveParameter = new CurveParameter(curveParameter_0.CenterPoint, curveParameter_0.Radius, curveParameter_0.StartAngle, curveParameter_0.EndAngle);
		curveParameter.Direction = curveParameter_0.Direction;
		CurveParameter curveParameter2 = curveParameter;
		CurveParameter curveParameter3 = new CurveParameter(curveParameter_0.CenterPoint, curveParameter_0.Radius, curveParameter_0.StartAngle, curveParameter_0.EndAngle);
		curveParameter3.Direction = curveParameter_0.Direction;
		CurveParameter curveParameter4 = curveParameter3;
		curveParameter2.Radius += double_0;
		curveParameter2.UpdatePointFromRAndPoints();
		curveParameter4.Radius -= double_0;
		curveParameter4.UpdatePointFromRAndPoints();
		if (bool_0)
		{
			if (closeShapeTool_0.IsPointOnOrInside(curveParameter4.ArcCenter))
			{
				return curveParameter4;
			}
			return curveParameter2;
		}
		if (!closeShapeTool_0.IsPointOnOrInside(curveParameter2.ArcCenter))
		{
			return curveParameter2;
		}
		return curveParameter4;
	}

	public static CircleParameter OffsetCircle(CircleParameter circleParam, double offsetBy, bool isInsideOffset)
	{
		CircleParameter circleParameter = new CircleParameter(circleParam.CenterPoint, circleParam.Radius);
		circleParameter.Radius += (isInsideOffset ? (0.0 - offsetBy) : offsetBy);
		return circleParameter;
	}

	public static PolygonParameter OffsetPolygon(PolygonParameter polygonParam, double offsetBy, bool isInsideOffset)
	{
		UnitPoint unitPoint = polygonParam.Points[0];
		UnitPoint unitPoint_ = polygonParam.Points[1];
		double num = LineHelper.LineAngleR(unitPoint, unitPoint_, 0.0);
		UnitPoint unitPoint_2 = LineHelper.LineMidpointWhole(unitPoint, unitPoint_);
		UnitPoint unitPoint2 = HitUtil.LineEndpointFloating(unitPoint_2, num + Math.PI / 2.0, offsetBy, bool_0: false);
		UnitPoint unitPoint_3 = HitUtil.LineEndpointFloating(unitPoint2, num, 1.0, bool_0: false);
		UnitPoint unitPoint_4 = LineHelper.LinesIntersectPoint(polygonParam.CenterPoint, unitPoint, unitPoint2, unitPoint_3, bool_0: true, bool_1: true);
		offsetBy = PointHelper.Distance(unitPoint_4, unitPoint);
		PolygonParameter polygonParameter = new PolygonParameter(polygonParam.Points, polygonParam.CenterPoint, polygonParam.Radius, polygonParam.Sides, polygonParam.InclinedAngle);
		polygonParameter.Radius += (isInsideOffset ? (0.0 - offsetBy) : offsetBy);
		int num2 = 360 / polygonParameter.Sides;
		UnitPoint[] array = new UnitPoint[polygonParameter.Sides];
		for (int i = 0; i < polygonParameter.Sides; i++)
		{
			double double_ = polygonParameter.InclinedAngle + (double)(i * num2);
			double double_2 = polygonParameter.CenterPoint.XWhole + polygonParameter.Radius * Math.Cos(ConversionHelper.DegressToRadians(double_));
			double double_3 = polygonParameter.CenterPoint.YWhole + polygonParameter.Radius * Math.Sin(ConversionHelper.DegressToRadians(double_));
			ref UnitPoint reference = ref array[i];
			reference = new UnitPoint(double_2, double_3);
		}
		polygonParameter.PolygonPoints = array.ToList();
		polygonParameter.PolygonPoints.Add(polygonParameter.CenterPoint);
		return polygonParameter;
	}

	public static EllipseParameter OffsetEllipse(EllipseParameter ellipseParam, double offsetBy, bool isInsideOffset)
	{
		EllipseParameter ellipseParameter = new EllipseParameter(ellipseParam.CenterPoint, ellipseParam.XRadius, ellipseParam.YRadius, ellipseParam.Angle);
		ellipseParameter.XRadius += (isInsideOffset ? (0.0 - offsetBy) : offsetBy);
		ellipseParameter.YRadius += (isInsideOffset ? (0.0 - offsetBy) : offsetBy);
		return ellipseParameter;
	}

	public static RectangleParameter OffsetRectangle(RectangleParameter rectParam, double offsetBy, bool isInsideOffset)
	{
		double minX = Utils.GetMinX(rectParam.Points);
		double minY = Utils.GetMinY(rectParam.Points);
		double maxX = Utils.GetMaxX(rectParam.Points);
		double maxY = Utils.GetMaxY(rectParam.Points);
		offsetBy *= 2.0;
		RectangleF rectangleF = new RectangleF(new PointF(minX, minY), new SizeF(maxX - minX, maxY - minY));
		if (isInsideOffset)
		{
			rectangleF.Inflate(0.0 - offsetBy, 0.0 - offsetBy);
		}
		else
		{
			rectangleF.Inflate(offsetBy, offsetBy);
		}
		if (!(rectangleF.Height <= 0.0) && rectangleF.Width > 0.0)
		{
			return new RectangleParameter(new UnitPoint(rectangleF.X, rectangleF.Y), new UnitPoint(rectangleF.Right, rectangleF.Bottom));
		}
		return null;
	}

	public static OvalParameter OffsetOval(OvalParameter ovalParam, double offsetBy, bool isInsideOffset)
	{
		double angle = ovalParam.Angle;
		if (isInsideOffset)
		{
			offsetBy *= -1.0;
		}
		double height = ovalParam.Height + offsetBy;
		double width = ovalParam.Width + offsetBy;
		UnitPoint startPoint = new UnitPoint(0.0, 0.0);
		OvalParameter ovalParameter = new OvalParameter(startPoint, width, height, angle);
		RectangleF boundingRectangle = RectangleHelper.GetBoundingRectangle(ovalParam.DrawingObjects);
		RectangleF boundingRectangle2 = RectangleHelper.GetBoundingRectangle(ovalParameter.DrawingObjects);
		UnitPoint unitPoint = RectangleHelper.RectangleCenterPoint(boundingRectangle);
		UnitPoint unitPoint2 = RectangleHelper.RectangleCenterPoint(boundingRectangle2);
		UnitPoint offset = unitPoint - unitPoint2;
		ovalParameter.AddOffset(offset);
		return ovalParameter;
	}

	public static void MeetLines(ref LineParameter line1, ref LineParameter line2, bool changeLine1StartPoint, bool changeLine2StartPoint)
	{
		LineParameter lineParameter = new LineParameter(line1.StartPoint, line1.EndPoint);
		LineParameter lineParameter2 = new LineParameter(line2.StartPoint, line2.EndPoint);
		UnitPoint unitPoint = LineHelper.LinesIntersectPoint(lineParameter.StartPoint, lineParameter.EndPoint, lineParameter2.StartPoint, lineParameter2.EndPoint);
		if (unitPoint == UnitPoint.Empty)
		{
			UnitPoint unitPoint2 = LineHelper.FindApparentIntersectPoint(lineParameter.StartPoint, lineParameter.EndPoint, lineParameter2.StartPoint, lineParameter2.EndPoint, bool_0: true, bool_1: true);
			if (unitPoint2 == UnitPoint.Empty)
			{
				return;
			}
			lineParameter.ExtendLineToPoint(unitPoint2, changeLine1StartPoint);
			lineParameter2.ExtendLineToPoint(unitPoint2, changeLine2StartPoint);
		}
		else
		{
			if (changeLine1StartPoint)
			{
				lineParameter.StartPoint = unitPoint;
			}
			else
			{
				lineParameter.EndPoint = unitPoint;
			}
			if (changeLine2StartPoint)
			{
				lineParameter2.StartPoint = unitPoint;
			}
			else
			{
				lineParameter2.EndPoint = unitPoint;
			}
		}
		line1.StartPoint = lineParameter.StartPoint;
		line1.EndPoint = lineParameter.EndPoint;
		line2.StartPoint = lineParameter2.StartPoint;
		line2.EndPoint = lineParameter2.EndPoint;
	}

	public static void MeetShapes(List<IDrawObject> list_0, bool bool_0)
	{
		int num = list_0.Count - 1;
		if (bool_0)
		{
			for (int i = 0; i < num; i++)
			{
				smethod_0(list_0[i], list_0[i + 1]);
			}
			smethod_0(list_0[num], list_0[0]);
			return;
		}
		for (int num2 = num; num2 > 0; num2--)
		{
			smethod_0(list_0[num2], list_0[num2 - 1]);
		}
		smethod_0(list_0[0], list_0[num]);
	}

	private static bool smethod_0(IDrawObject idrawObject_0, IDrawObject idrawObject_1)
	{
		if (idrawObject_0.ObjectType == CommonEnums.eShape.Line && idrawObject_1.ObjectType == CommonEnums.eShape.Line)
		{
			return smethod_4(idrawObject_0, idrawObject_1, bool_0: false, bool_1: true);
		}
		if (idrawObject_0.ObjectType == CommonEnums.eShape.PolyLine && idrawObject_1.ObjectType == CommonEnums.eShape.PolyLine)
		{
			return smethod_5(idrawObject_0, idrawObject_1, bool_0: false, bool_1: true);
		}
		if (idrawObject_0.ObjectType == CommonEnums.eShape.Line && idrawObject_1.ObjectType == CommonEnums.eShape.PolyLine)
		{
			return smethod_6(idrawObject_0, idrawObject_1, bool_0: false, bool_1: true);
		}
		if (idrawObject_1.ObjectType == CommonEnums.eShape.Line && idrawObject_0.ObjectType == CommonEnums.eShape.PolyLine)
		{
			return smethod_6(idrawObject_1, idrawObject_0, bool_0: true, bool_1: false);
		}
		if (idrawObject_0.ObjectType == CommonEnums.eShape.Line && idrawObject_1.ObjectType == CommonEnums.eShape.Arc)
		{
			return smethod_2(idrawObject_0, idrawObject_1, bool_0: false, bool_1: true);
		}
		if (idrawObject_0.ObjectType == CommonEnums.eShape.Arc && idrawObject_1.ObjectType == CommonEnums.eShape.Line)
		{
			return smethod_2(idrawObject_1, idrawObject_0, bool_0: true, bool_1: false);
		}
		if (idrawObject_0.ObjectType == CommonEnums.eShape.PolyLine && idrawObject_1.ObjectType == CommonEnums.eShape.Arc)
		{
			return smethod_3(idrawObject_0, idrawObject_1, bool_0: false, bool_1: true);
		}
		if (idrawObject_0.ObjectType == CommonEnums.eShape.Arc && idrawObject_1.ObjectType == CommonEnums.eShape.PolyLine)
		{
			return smethod_3(idrawObject_1, idrawObject_0, bool_0: true, bool_1: false);
		}
		if (idrawObject_0.ObjectType == CommonEnums.eShape.Arc && idrawObject_1.ObjectType == CommonEnums.eShape.Arc)
		{
			return smethod_1(idrawObject_0, idrawObject_1, bool_0: false, bool_1: true);
		}
		return false;
	}

	private static bool smethod_1(IDrawObject idrawObject_0, IDrawObject idrawObject_1, bool bool_0, bool bool_1)
	{
		ArcParameter arcParameter = idrawObject_0.ShapeParam as ArcParameter;
		ArcParameter arcParameter2 = idrawObject_1.ShapeParam as ArcParameter;
		double double_ = 0.0;
		double double_2 = 0.0;
		double double_3 = 0.0;
		double double_4 = 0.0;
		int num = CircleHelper.CircleCirlceIntersection(arcParameter.CenterPoint.X, arcParameter.CenterPoint.Y, arcParameter.Radius, arcParameter2.CenterPoint.X, arcParameter2.CenterPoint.Y, arcParameter2.Radius, ref double_, ref double_2, ref double_3, ref double_4);
		if (num == 1)
		{
			UnitPoint unitPoint = new UnitPoint(double_, double_2);
			UnitPoint unitPoint2 = new UnitPoint(double_3, double_4);
			if (!unitPoint.IsEmpty && !unitPoint2.IsEmpty)
			{
				UnitPoint unitPoint_ = (bool_0 ? arcParameter.StartPoint : arcParameter.EndPoint);
				double num2 = PointHelper.Distance(unitPoint_, unitPoint);
				double num3 = PointHelper.Distance(unitPoint_, unitPoint2);
				unitPoint_ = ((!(num2 < num3)) ? unitPoint2 : unitPoint);
				if (bool_0)
				{
					arcParameter.StartPoint = unitPoint_;
				}
				else
				{
					arcParameter.EndPoint = unitPoint_;
				}
				arcParameter.UpdatePointFromRAndPoints();
				if (bool_1)
				{
					arcParameter2.StartPoint = unitPoint_;
				}
				else
				{
					arcParameter2.EndPoint = unitPoint_;
				}
				arcParameter2.UpdatePointFromRAndPoints();
				return true;
			}
			return false;
		}
		return false;
	}

	private static bool smethod_2(IDrawObject idrawObject_0, IDrawObject idrawObject_1, bool bool_0, bool bool_1)
	{
		LineParameter lineParameter = idrawObject_0.ShapeParam as LineParameter;
		ArcParameter arcParameter = idrawObject_1.ShapeParam as ArcParameter;
		double double_ = 0.0;
		double double_2 = 0.0;
		double double_3 = 0.0;
		double double_4 = 0.0;
		switch (CircleHelper.FindLineCircleIntersections(arcParameter.CenterPoint.X, arcParameter.CenterPoint.Y, arcParameter.Radius, lineParameter.StartPoint.X, lineParameter.StartPoint.Y, lineParameter.EndPoint.X, lineParameter.EndPoint.Y, ref double_, ref double_2, ref double_3, ref double_4))
		{
		case 0:
			return false;
		case 1:
			if (bool_0)
			{
				lineParameter.StartPoint = new UnitPoint(double_, double_2);
			}
			else
			{
				lineParameter.EndPoint = new UnitPoint(double_, double_2);
			}
			if (bool_1)
			{
				arcParameter.StartPoint = new UnitPoint(double_, double_2);
			}
			else
			{
				arcParameter.EndPoint = new UnitPoint(double_, double_2);
			}
			arcParameter.UpdatePointFromRAndPoints();
			break;
		case 2:
		{
			UnitPoint unitPoint_ = (bool_0 ? lineParameter.StartPoint : lineParameter.EndPoint);
			UnitPoint unitPoint = new UnitPoint(double_, double_2);
			UnitPoint unitPoint2 = new UnitPoint(double_3, double_4);
			double num = PointHelper.Distance(unitPoint, unitPoint_);
			double num2 = PointHelper.Distance(unitPoint2, unitPoint_);
			unitPoint_ = ((!(num < num2)) ? unitPoint2 : unitPoint);
			if (bool_0)
			{
				lineParameter.StartPoint = unitPoint_;
			}
			else
			{
				lineParameter.EndPoint = unitPoint_;
			}
			if (bool_1)
			{
				arcParameter.StartPoint = unitPoint_;
			}
			else
			{
				arcParameter.EndPoint = unitPoint_;
			}
			arcParameter.UpdatePointFromRAndPoints();
			break;
		}
		}
		return true;
	}

	private static bool smethod_3(IDrawObject idrawObject_0, IDrawObject idrawObject_1, bool bool_0, bool bool_1)
	{
		PolyLineParameter polyLineParameter = idrawObject_0.ShapeParam as PolyLineParameter;
		ArcParameter arcParameter = idrawObject_1.ShapeParam as ArcParameter;
		UnitPoint[] points = polyLineParameter.Points;
		LineParameter lineParameter = ((!bool_0) ? new LineParameter(polyLineParameter.Points[polyLineParameter.Points.Length - 2], polyLineParameter.Points[polyLineParameter.Points.Length - 1]) : new LineParameter(polyLineParameter.Points[0], polyLineParameter.Points[1]));
		double double_ = 0.0;
		double double_2 = 0.0;
		double double_3 = 0.0;
		double double_4 = 0.0;
		switch (CircleHelper.FindLineCircleIntersections(arcParameter.CenterPoint.X, arcParameter.CenterPoint.Y, arcParameter.Radius, lineParameter.StartPoint.X, lineParameter.StartPoint.Y, lineParameter.EndPoint.X, lineParameter.EndPoint.Y, ref double_, ref double_2, ref double_3, ref double_4))
		{
		case 0:
			return false;
		case 1:
			if (bool_0)
			{
				ref UnitPoint reference = ref points[0];
				reference = new UnitPoint(double_, double_2);
			}
			else
			{
				ref UnitPoint reference2 = ref points[points.Length - 1];
				reference2 = new UnitPoint(double_, double_2);
			}
			polyLineParameter.Points = points;
			if (bool_1)
			{
				arcParameter.StartPoint = new UnitPoint(double_, double_2);
			}
			else
			{
				arcParameter.EndPoint = new UnitPoint(double_, double_2);
			}
			arcParameter.UpdatePointFromRAndPoints();
			break;
		case 2:
		{
			UnitPoint unitPoint_ = (bool_0 ? lineParameter.StartPoint : lineParameter.EndPoint);
			UnitPoint unitPoint = new UnitPoint(double_, double_2);
			UnitPoint unitPoint2 = new UnitPoint(double_3, double_4);
			double num = PointHelper.Distance(unitPoint, unitPoint_);
			double num2 = PointHelper.Distance(unitPoint2, unitPoint_);
			unitPoint_ = ((!(num < num2)) ? unitPoint2 : unitPoint);
			if (bool_0)
			{
				points[0] = unitPoint_;
			}
			else
			{
				points[points.Length - 1] = unitPoint_;
			}
			polyLineParameter.Points = points;
			if (bool_1)
			{
				arcParameter.StartPoint = unitPoint_;
			}
			else
			{
				arcParameter.EndPoint = unitPoint_;
			}
			arcParameter.UpdatePointFromRAndPoints();
			break;
		}
		}
		return true;
	}

	private static bool smethod_4(IDrawObject idrawObject_0, IDrawObject idrawObject_1, bool bool_0, bool bool_1)
	{
		LineParameter line = idrawObject_0.ShapeParam as LineParameter;
		LineParameter line2 = idrawObject_1.ShapeParam as LineParameter;
		return MeetLineToLine(ref line, ref line2, bool_0, bool_1);
	}

	private static bool MeetLineToLine(ref LineParameter line1, ref LineParameter line2, bool changeLine1StartPoint, bool changeLine2StartPoint)
	{
		UnitPoint unitPoint = LineHelper.LinesIntersectPoint(line1.StartPoint, line1.EndPoint, line2.StartPoint, line2.EndPoint);
		if (unitPoint == UnitPoint.Empty)
		{
			UnitPoint unitPoint2 = LineHelper.FindApparentIntersectPoint(line1.StartPoint, line1.EndPoint, line2.StartPoint, line2.EndPoint, bool_0: true, bool_1: true);
			if (unitPoint2 == UnitPoint.Empty)
			{
				return false;
			}
			line1.ExtendLineToPoint(unitPoint2, changeLine1StartPoint);
			line2.ExtendLineToPoint(unitPoint2, changeLine2StartPoint);
		}
		else
		{
			if (changeLine1StartPoint)
			{
				line1.StartPoint = unitPoint;
			}
			else
			{
				line1.EndPoint = unitPoint;
			}
			if (changeLine2StartPoint)
			{
				line2.StartPoint = unitPoint;
			}
			else
			{
				line2.EndPoint = unitPoint;
			}
		}
		return true;
	}

	private static bool smethod_5(IDrawObject idrawObject_0, IDrawObject idrawObject_1, bool bool_0, bool bool_1)
	{
		PolyLineParameter polyLineParameter = idrawObject_0.ShapeParam as PolyLineParameter;
		LineParameter line = ((!bool_0) ? new LineParameter(polyLineParameter.Points[polyLineParameter.Points.Length - 1], polyLineParameter.Points[polyLineParameter.Points.Length - 2]) : new LineParameter(polyLineParameter.Points[0], polyLineParameter.Points[1]));
		PolyLineParameter polyLineParameter2 = idrawObject_1.ShapeParam as PolyLineParameter;
		LineParameter line2 = ((!bool_1) ? new LineParameter(polyLineParameter2.Points[polyLineParameter2.Points.Length - 1], polyLineParameter2.Points[polyLineParameter2.Points.Length - 2]) : new LineParameter(polyLineParameter2.Points[0], polyLineParameter2.Points[1]));
		MeetLineToLine(ref line, ref line2, bool_0, bool_1);
		UnitPoint[] points = polyLineParameter.Points;
		if (bool_0)
		{
			ref UnitPoint reference = ref points[0];
			reference = line.StartPoint;
		}
		else
		{
			ref UnitPoint reference2 = ref points[points.Length - 1];
			reference2 = line.EndPoint;
		}
		polyLineParameter.Points = points;
		UnitPoint[] points2 = polyLineParameter2.Points;
		if (bool_1)
		{
			ref UnitPoint reference3 = ref points2[0];
			reference3 = line2.StartPoint;
		}
		else
		{
			ref UnitPoint reference4 = ref points2[points2.Length - 1];
			reference4 = line2.EndPoint;
		}
		polyLineParameter2.Points = points2;
		return true;
	}

	private static bool smethod_6(IDrawObject idrawObject_0, IDrawObject idrawObject_1, bool bool_0, bool bool_1)
	{
		LineParameter line = idrawObject_0.ShapeParam as LineParameter;
		PolyLineParameter polyLineParameter = idrawObject_1.ShapeParam as PolyLineParameter;
		LineParameter line2 = ((!bool_1) ? new LineParameter(polyLineParameter.Points[polyLineParameter.Points.Length - 1], polyLineParameter.Points[polyLineParameter.Points.Length - 2]) : new LineParameter(polyLineParameter.Points[0], polyLineParameter.Points[1]));
		MeetLineToLine(ref line, ref line2, bool_0, bool_1);
		if (bool_0)
		{
			line.StartPoint = line.StartPoint;
		}
		else
		{
			line.EndPoint = line.EndPoint;
		}
		UnitPoint[] points = polyLineParameter.Points;
		if (bool_1)
		{
			ref UnitPoint reference = ref points[0];
			reference = line2.StartPoint;
		}
		else
		{
			ref UnitPoint reference2 = ref points[points.Length - 1];
			reference2 = line2.EndPoint;
		}
		polyLineParameter.Points = points;
		return true;
	}

	public static DisconnectedPoints FindConnectedPoints(IDrawObject idrawObject_0, IDrawObject idrawObject_1, double double_0)
	{
		UnitPoint unitPoint = idrawObject_0.ShapeParam.Points[0];
		UnitPoint unitPoint_ = idrawObject_1.ShapeParam.Points[0];
		UnitPoint unitPoint2 = idrawObject_0.ShapeParam.Points[idrawObject_0.ShapeParam.Points.Length - 1];
		UnitPoint unitPoint_2 = idrawObject_1.ShapeParam.Points[idrawObject_1.ShapeParam.Points.Length - 1];
		if (unitPoint2.IsConnected(unitPoint_, double_0))
		{
			return DisconnectedPoints.E1S2;
		}
		if (unitPoint.IsConnected(unitPoint_2, double_0))
		{
			return DisconnectedPoints.S1E2;
		}
		if (unitPoint.IsConnected(unitPoint_, double_0))
		{
			return DisconnectedPoints.S1S2;
		}
		return DisconnectedPoints.E1E2;
	}
}
