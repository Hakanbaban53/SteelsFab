using System;
using SteelsCAM.DrawingGeometry;

namespace SteelsCAM.CadCam.ShapeHelpers
{
    public class OffsetHelper
    {
        public enum DisconnectedPoints
        {
            S1S2,
            E1E2,
            S1E2,
            E1S2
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
                    HitUtil.LineEndpoint(unitPoint_2, double_2, CommonConstants.InsideTestDistancePointFive, bool_0: false);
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
            ArcParameter arcParameter = new(arcParameter_0.CenterPoint, arcParameter_0.Radius, arcParameter_0.StartAngle, arcParameter_0.EndAngle);
            ArcParameter arcParameter2 = new(arcParameter_0.CenterPoint, arcParameter_0.Radius, arcParameter_0.StartAngle, arcParameter_0.EndAngle);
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

        public static CurveParameter OffsetCurve(CurveParameter curveParameter_0, double double_0, bool bool_0, CommonEnums.eArc3PDirection eArc3PDirection_0)
        {
            CurveParameter curveParameter = new(curveParameter_0.CenterPoint, curveParameter_0.Radius, curveParameter_0.StartAngle, curveParameter_0.EndAngle);
            curveParameter.Direction = curveParameter_0.Direction;
            CurveParameter curveParameter2 = curveParameter;
            CurveParameter curveParameter3 = new(curveParameter_0.CenterPoint, curveParameter_0.Radius, curveParameter_0.StartAngle, curveParameter_0.EndAngle);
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
            CurveParameter curveParameter = new(curveParameter_0.CenterPoint, curveParameter_0.Radius, curveParameter_0.StartAngle, curveParameter_0.EndAngle);
            curveParameter.Direction = curveParameter_0.Direction;
            CurveParameter curveParameter2 = curveParameter;
            CurveParameter curveParameter3 = new(curveParameter_0.CenterPoint, curveParameter_0.Radius, curveParameter_0.StartAngle, curveParameter_0.EndAngle);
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
            CircleParameter circleParameter = new(circleParam.CenterPoint, circleParam.Radius);
            circleParameter.Radius += isInsideOffset ? (0.0 - offsetBy) : offsetBy;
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
            PolygonParameter polygonParameter = new(polygonParam.Points, polygonParam.CenterPoint, polygonParam.Radius, polygonParam.Sides, polygonParam.InclinedAngle);
            polygonParameter.Radius += isInsideOffset ? (0.0 - offsetBy) : offsetBy;
            int num2 = 360 / polygonParameter.Sides;
            UnitPoint[] array = new UnitPoint[polygonParameter.Sides];
            for (int i = 0; i < polygonParameter.Sides; i++)
            {
                double double_ = polygonParameter.InclinedAngle + i * num2;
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
            EllipseParameter ellipseParameter = new(ellipseParam.CenterPoint, ellipseParam.XRadius, ellipseParam.YRadius, ellipseParam.Angle);
            ellipseParameter.XRadius += isInsideOffset ? (0.0 - offsetBy) : offsetBy;
            ellipseParameter.YRadius += isInsideOffset ? (0.0 - offsetBy) : offsetBy;
            return ellipseParameter;
        }

        public static RectangleParameter OffsetRectangle(RectangleParameter rectParam, double offsetBy, bool isInsideOffset)
        {
            double minX = Utils.GetMinX(rectParam.Points);
            double minY = Utils.GetMinY(rectParam.Points);
            double maxX = Utils.GetMaxX(rectParam.Points);
            double maxY = Utils.GetMaxY(rectParam.Points);
            offsetBy *= 2.0;
            RectangleF rectangleF = new(new PointF(minX, minY), new SizeF(maxX - minX, maxY - minY));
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
            UnitPoint startPoint = new(0.0, 0.0);
            OvalParameter ovalParameter = new(startPoint, width, height, angle);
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
            LineParameter lineParameter = new(line1.StartPoint, line1.EndPoint);
            LineParameter lineParameter2 = new(line2.StartPoint, line2.EndPoint);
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
    }
}
