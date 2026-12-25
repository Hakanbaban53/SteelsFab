using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.Graphics.Geometry;
using System;

namespace SteelsFab.CadCam.Shared.ShapeHelpers
{
    internal static class OffsetHelper
    {
        public enum DisconnectedPoints
        {
            S1S2,
            E1E2,
            S1E2,
            E1S2
        }

        public static LineParameter OffsetLine(LineParameter lineParameter0, double double0, bool bool0, CloseShapeTool closeShapeTool0)
        {
            ArgumentNullException.ThrowIfNull(lineParameter0);
            return OffsetLine(lineParameter0.StartPoint, lineParameter0.EndPoint, double0, bool0, closeShapeTool0);
        }

        public static LineParameter OffsetLine(UnitPoint unitPoint0, UnitPoint unitPoint1, double double0, bool bool0, CloseShapeTool closeShapeTool0)
        {
            UnitPoint unitPoint_2 = LineHelper.LineMidpointWhole(unitPoint0, unitPoint1);
            double num = LineHelper.LineAngleR(unitPoint0, unitPoint1, 0.0);
            _ = PointHelper.Distance(unitPoint0, unitPoint1);
            double double_1 = num + (Math.PI / 2.0);
            double double_2 = num + 4.71238898038469;
            UnitPoint unitPoint_3 = HitUtil.LineEndpoint(unitPoint_2, double_1, CommonConstants.InsideTestDistance, bool0: false);
            UnitPoint unitPoint_4 = HitUtil.LineEndpoint(unitPoint_2, double_2, CommonConstants.InsideTestDistance, bool0: false);
            UnitPoint p;
            UnitPoint p2;
            if (bool0)
            {
                ArgumentNullException.ThrowIfNull(closeShapeTool0);
                if (closeShapeTool0.IsPointInside(unitPoint_3))
                {
                    p = HitUtil.LineEndpoint(unitPoint0, double_1, double0, bool0: false);
                    p2 = HitUtil.LineEndpoint(unitPoint1, double_1, double0, bool0: false);
                }
                else
                {
                    p = HitUtil.LineEndpoint(unitPoint0, double_2, double0, bool0: false);
                    p2 = HitUtil.LineEndpoint(unitPoint1, double_2, double0, bool0: false);
                }
            }
            else
            {
                ArgumentNullException.ThrowIfNull(closeShapeTool0);
                bool flag = closeShapeTool0.IsPointInside(unitPoint_3);
                bool flag2 = closeShapeTool0.IsPointInside(unitPoint_4);
                if (flag && flag2)
                {
                    unitPoint_3 = HitUtil.LineEndpoint(unitPoint_2, double_1, CommonConstants.InsideTestDistancePointFive, bool0: false);
                    _ = HitUtil.LineEndpoint(unitPoint_2, double_2, CommonConstants.InsideTestDistancePointFive, bool0: false);
                }
                if (!closeShapeTool0.IsPointInside(unitPoint_3))
                {
                    p = HitUtil.LineEndpoint(unitPoint0, double_1, double0, bool0: false);
                    p2 = HitUtil.LineEndpoint(unitPoint1, double_1, double0, bool0: false);
                }
                else
                {
                    p = HitUtil.LineEndpoint(unitPoint0, double_2, double0, bool0: false);
                    p2 = HitUtil.LineEndpoint(unitPoint1, double_2, double0, bool0: false);
                }
            }
            return new LineParameter(p, p2);
        }

        public static ArcParameter OffsetArc(ArcParameter arcParameter0, double double0, bool bool0, CloseShapeTool closeShapeTool0)
        {
            ArgumentNullException.ThrowIfNull(arcParameter0);
            ArgumentNullException.ThrowIfNull(closeShapeTool0);
            ArcParameter arcParameter = new(arcParameter0.CenterPoint, arcParameter0.Radius, arcParameter0.StartAngle, arcParameter0.EndAngle);
            ArcParameter arcParameter2 = new(arcParameter0.CenterPoint, arcParameter0.Radius, arcParameter0.StartAngle, arcParameter0.EndAngle);
            arcParameter.Radius += double0;
            arcParameter2.Radius -= double0;
            return bool0
                ? closeShapeTool0.IsPointOnOrInside(arcParameter2.ArcCenter) ? arcParameter2 : arcParameter
                : !closeShapeTool0.IsPointOnOrInside(arcParameter.ArcCenter) ? arcParameter : arcParameter2;
        }

        public static CurveParameter OffsetCurve(CurveParameter curveParameter0, double double0, bool bool0, CommonEnums.EArc3PDirection eArc3PDirection0)
        {
            ArgumentNullException.ThrowIfNull(curveParameter0);
            CurveParameter curveParameter = new(curveParameter0.CenterPoint, curveParameter0.Radius, curveParameter0.StartAngle, curveParameter0.EndAngle)
            {
                Direction = curveParameter0.Direction
            };
            CurveParameter curveParameter2 = curveParameter;
            CurveParameter curveParameter3 = new(curveParameter0.CenterPoint, curveParameter0.Radius, curveParameter0.StartAngle, curveParameter0.EndAngle)
            {
                Direction = curveParameter0.Direction
            };
            CurveParameter curveParameter4 = curveParameter3;
            curveParameter2.Radius += double0;
            curveParameter2.UpdatePointFromRAndPoints();
            curveParameter4.Radius -= double0;
            curveParameter4.UpdatePointFromRAndPoints();
            bool flag = eArc3PDirection0 == curveParameter0.Direction;
            return bool0 ? flag ? curveParameter4 : curveParameter2 : flag ? curveParameter2 : curveParameter4;
        }

        public static CurveParameter OffsetCurve(CurveParameter curveParameter0, double double0, bool bool0, CloseShapeTool closeShapeTool0)
        {
            ArgumentNullException.ThrowIfNull(curveParameter0);
            ArgumentNullException.ThrowIfNull(closeShapeTool0);
            CurveParameter curveParameter = new(curveParameter0.CenterPoint, curveParameter0.Radius, curveParameter0.StartAngle, curveParameter0.EndAngle)
            {
                Direction = curveParameter0.Direction
            };
            CurveParameter curveParameter2 = curveParameter;
            CurveParameter curveParameter3 = new(curveParameter0.CenterPoint, curveParameter0.Radius, curveParameter0.StartAngle, curveParameter0.EndAngle)
            {
                Direction = curveParameter0.Direction
            };
            CurveParameter curveParameter4 = curveParameter3;
            curveParameter2.Radius += double0;
            curveParameter2.UpdatePointFromRAndPoints();
            curveParameter4.Radius -= double0;
            curveParameter4.UpdatePointFromRAndPoints();
            return bool0
                ? closeShapeTool0.IsPointOnOrInside(curveParameter4.ArcCenter) ? curveParameter4 : curveParameter2
                : !closeShapeTool0.IsPointOnOrInside(curveParameter2.ArcCenter) ? curveParameter2 : curveParameter4;
        }

        public static CircleParameter OffsetCircle(CircleParameter circleParam, double offsetBy, bool isInsideOffset)
        {
            ArgumentNullException.ThrowIfNull(circleParam);
            CircleParameter circleParameter = new(circleParam.CenterPoint, circleParam.Radius);
            circleParameter.Radius += isInsideOffset ? (0.0 - offsetBy) : offsetBy;
            return circleParameter;
        }

        public static PolygonParameter OffsetPolygon(PolygonParameter polygonParam, double offsetBy, bool isInsideOffset)
        {
            ArgumentNullException.ThrowIfNull(polygonParam);
            UnitPoint unitPoint = polygonParam.Points[0];
            UnitPoint unitPoint_ = polygonParam.Points[1];
            double num = LineHelper.LineAngleR(unitPoint, unitPoint_, 0.0);
            UnitPoint unitPoint_2 = LineHelper.LineMidpointWhole(unitPoint, unitPoint_);
            UnitPoint unitPoint2 = HitUtil.LineEndpointFloating(unitPoint_2, num + (Math.PI / 2.0), offsetBy, roundToWhole: false);
            UnitPoint unitPoint_3 = HitUtil.LineEndpointFloating(unitPoint2, num, 1.0, roundToWhole: false);
            UnitPoint unitPoint_4 = LineHelper.LinesIntersectPoint(polygonParam.CenterPoint, unitPoint, unitPoint2, unitPoint_3, bool0: true, bool1: true);
            offsetBy = PointHelper.Distance(unitPoint_4, unitPoint);
            PolygonParameter polygonParameter = new(polygonParam.Points, polygonParam.CenterPoint, polygonParam.Radius, polygonParam.Sides, polygonParam.InclinedAngle);
            polygonParameter.Radius += isInsideOffset ? (0.0 - offsetBy) : offsetBy;
            int num2 = 360 / polygonParameter.Sides;
            UnitPoint[] array = new UnitPoint[polygonParameter.Sides];
            for (int i = 0; i < polygonParameter.Sides; i++)
            {
                double double_ = polygonParameter.InclinedAngle + (i * num2);
                double double_2 = polygonParameter.CenterPoint.XWhole + (polygonParameter.Radius * Math.Cos(ConversionHelper.DegressToRadians(double_)));
                double double_3 = polygonParameter.CenterPoint.YWhole + (polygonParameter.Radius * Math.Sin(ConversionHelper.DegressToRadians(double_)));
                ref UnitPoint reference = ref array[i];
                reference = new UnitPoint(double_2, double_3);
            }
            polygonParameter.PolygonPoints = [.. array];
            polygonParameter.PolygonPoints.Add(polygonParameter.CenterPoint);
            return polygonParameter;
        }

        public static EllipseParameter OffsetEllipse(EllipseParameter ellipseParam, double offsetBy, bool isInsideOffset)
        {
            ArgumentNullException.ThrowIfNull(ellipseParam);
            EllipseParameter ellipseParameter = new(ellipseParam.CenterPoint, ellipseParam.XRadius, ellipseParam.YRadius, ellipseParam.Angle);
            ellipseParameter.XRadius += isInsideOffset ? (0.0 - offsetBy) : offsetBy;
            ellipseParameter.YRadius += isInsideOffset ? (0.0 - offsetBy) : offsetBy;
            return ellipseParameter;
        }

        public static RectangleParameter? OffsetRectangle(RectangleParameter rectParam, double offsetBy, bool isInsideOffset)
        {
            ArgumentNullException.ThrowIfNull(rectParam);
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
            return !(rectangleF.Height <= 0.0) && rectangleF.Width > 0.0
                ? new RectangleParameter(new UnitPoint(rectangleF.X, rectangleF.Y), new UnitPoint(rectangleF.Right, rectangleF.Bottom))
                : null;
        }

        public static OvalParameter OffsetOval(OvalParameter ovalParam, double offsetBy, bool isInsideOffset)
        {
            ArgumentNullException.ThrowIfNull(ovalParam);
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
            ArgumentNullException.ThrowIfNull(line1);
            LineParameter lineParameter = new(line1.StartPoint, line1.EndPoint);
            ArgumentNullException.ThrowIfNull(line2);
            LineParameter lineParameter2 = new(line2.StartPoint, line2.EndPoint);
            UnitPoint unitPoint = LineHelper.LinesIntersectPoint(lineParameter.StartPoint, lineParameter.EndPoint, lineParameter2.StartPoint, lineParameter2.EndPoint);
            if (unitPoint == UnitPoint.Empty)
            {
                UnitPoint unitPoint2 = LineHelper.FindApparentIntersectPoint(lineParameter.StartPoint, lineParameter.EndPoint, lineParameter2.StartPoint, lineParameter2.EndPoint, bool0: true, bool1: true);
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
