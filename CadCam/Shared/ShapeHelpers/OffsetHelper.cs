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

        public static LineParameter OffsetLine(LineParameter lineParameter, double offsetBy, bool isInsideOffset, CloseShapeTool closeShape)
        {
            ArgumentNullException.ThrowIfNull(lineParameter);
            return OffsetLine(lineParameter.StartPoint, lineParameter.EndPoint, offsetBy, isInsideOffset, closeShape);
        }

        public static LineParameter OffsetLine(UnitPoint firstUnitPoint, UnitPoint secondUnitPoint, double offsetBy, bool isInsideOffset, CloseShapeTool closeShape)
        {
            UnitPoint unitPoint = LineHelper.LineMidpointWhole(firstUnitPoint, secondUnitPoint);
            double num = LineHelper.LineAngleR(firstUnitPoint, secondUnitPoint, 0.0);
            _ = PointHelper.Distance(firstUnitPoint, secondUnitPoint);
            double num2 = num + (Math.PI / 2.0);
            double num3 = num + 4.71238898038469;
            UnitPoint otherUnitPoint = HitUtil.LineEndpoint(unitPoint, num2, CommonConstants.InsideTestDistance, isRounded: false);
            UnitPoint thirdUnitPoint = HitUtil.LineEndpoint(unitPoint, num3, CommonConstants.InsideTestDistance, isRounded: false);
            UnitPoint p;
            UnitPoint p2;
            if (isInsideOffset)
            {
                ArgumentNullException.ThrowIfNull(closeShape);
                if (closeShape.IsPointInside(otherUnitPoint))
                {
                    p = HitUtil.LineEndpoint(firstUnitPoint, num2, offsetBy, isRounded: false);
                    p2 = HitUtil.LineEndpoint(secondUnitPoint, num2, offsetBy, isRounded: false);
                }
                else
                {
                    p = HitUtil.LineEndpoint(firstUnitPoint, num3, offsetBy, isRounded: false);
                    p2 = HitUtil.LineEndpoint(secondUnitPoint, num3, offsetBy, isRounded: false);
                }
            }
            else
            {
                ArgumentNullException.ThrowIfNull(closeShape);
                bool flag = closeShape.IsPointInside(otherUnitPoint);
                bool isPointInside = closeShape.IsPointInside(thirdUnitPoint);
                if (flag && isPointInside)
                {
                    otherUnitPoint = HitUtil.LineEndpoint(unitPoint, num2, CommonConstants.InsideTestDistancePointFive, isRounded: false);
                    _ = HitUtil.LineEndpoint(unitPoint, num3, CommonConstants.InsideTestDistancePointFive, isRounded: false);
                }
                if (!closeShape.IsPointInside(otherUnitPoint))
                {
                    p = HitUtil.LineEndpoint(firstUnitPoint, num2, offsetBy, isRounded: false);
                    p2 = HitUtil.LineEndpoint(secondUnitPoint, num2, offsetBy, isRounded: false);
                }
                else
                {
                    p = HitUtil.LineEndpoint(firstUnitPoint, num3, offsetBy, isRounded: false);
                    p2 = HitUtil.LineEndpoint(secondUnitPoint, num3, offsetBy, isRounded: false);
                }
            }
            return new LineParameter(p, p2);
        }

        public static ArcParameter OffsetArc(ArcParameter arcParameter0, double offsetBy, bool isInsideOffset, CloseShapeTool closeShape)
        {
            ArgumentNullException.ThrowIfNull(arcParameter0);
            ArgumentNullException.ThrowIfNull(closeShape);
            ArcParameter arcParameter = new(arcParameter0.CenterPoint, arcParameter0.Radius, arcParameter0.StartAngle, arcParameter0.EndAngle);
            ArcParameter arcParameter2 = new(arcParameter0.CenterPoint, arcParameter0.Radius, arcParameter0.StartAngle, arcParameter0.EndAngle);
            arcParameter.Radius += offsetBy;
            arcParameter2.Radius -= offsetBy;
            return isInsideOffset
                ? closeShape.IsPointOnOrInside(arcParameter2.ArcCenter) ? arcParameter2 : arcParameter
                : !closeShape.IsPointOnOrInside(arcParameter.ArcCenter) ? arcParameter : arcParameter2;
        }

        public static CurveParameter OffsetCurve(CurveParameter curveParameter0, double offsetBy, bool bool0, CommonEnums.EArc3PDirection eArc3PDirection0)
        {
            ArgumentNullException.ThrowIfNull(curveParameter0);
            CurveParameter curveParameter = new(curveParameter0.CenterPoint, curveParameter0.Radius, curveParameter0.StartAngle, curveParameter0.EndAngle)
            {
                Direction = curveParameter0.Direction
            };
            CurveParameter otherCurveParameter = curveParameter;
            CurveParameter thirdCurveParameter = new(curveParameter0.CenterPoint, curveParameter0.Radius, curveParameter0.StartAngle, curveParameter0.EndAngle)
            {
                Direction = curveParameter0.Direction
            };
            CurveParameter fourthCurveParameter = thirdCurveParameter;
            otherCurveParameter.Radius += offsetBy;
            otherCurveParameter.UpdatePointFromRAndPoints();
            fourthCurveParameter.Radius -= offsetBy;
            fourthCurveParameter.UpdatePointFromRAndPoints();
            bool flag = eArc3PDirection0 == curveParameter0.Direction;
            return bool0 ? flag ? fourthCurveParameter : otherCurveParameter : flag ? otherCurveParameter : fourthCurveParameter;
        }

        public static CurveParameter OffsetCurve(CurveParameter curveParameter0, double offsetBy, bool isInsideOffset, CloseShapeTool closeShape)
        {
            ArgumentNullException.ThrowIfNull(curveParameter0);
            ArgumentNullException.ThrowIfNull(closeShape);
            CurveParameter curveParameter = new(curveParameter0.CenterPoint, curveParameter0.Radius, curveParameter0.StartAngle, curveParameter0.EndAngle)
            {
                Direction = curveParameter0.Direction
            };
            CurveParameter otherCurveParameter = curveParameter;
            CurveParameter thirdCurveParameter = new(curveParameter0.CenterPoint, curveParameter0.Radius, curveParameter0.StartAngle, curveParameter0.EndAngle)
            {
                Direction = curveParameter0.Direction
            };
            CurveParameter fourthCurveParameter = thirdCurveParameter;
            otherCurveParameter.Radius += offsetBy;
            otherCurveParameter.UpdatePointFromRAndPoints();
            fourthCurveParameter.Radius -= offsetBy;
            fourthCurveParameter.UpdatePointFromRAndPoints();
            return isInsideOffset
                ? closeShape.IsPointOnOrInside(fourthCurveParameter.ArcCenter) ? fourthCurveParameter : otherCurveParameter
                : !closeShape.IsPointOnOrInside(otherCurveParameter.ArcCenter) ? otherCurveParameter : fourthCurveParameter;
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
            UnitPoint secondUnitPoint2 = polygonParam.Points[1];
            double num = LineHelper.LineAngleR(unitPoint, secondUnitPoint2, 0.0);
            UnitPoint start = LineHelper.LineMidpointWhole(unitPoint, secondUnitPoint2);
            UnitPoint otherUnitPoint = HitUtil.LineEndpointFloating(start, num + (Math.PI / 2.0), offsetBy, roundToWhole: false);
            UnitPoint secondUnitPoint = HitUtil.LineEndpointFloating(otherUnitPoint, num, 1.0, roundToWhole: false);
            UnitPoint firstUnitPoint = LineHelper.LinesIntersectPoint(polygonParam.CenterPoint, unitPoint, otherUnitPoint, secondUnitPoint, bool0: true, bool1: true);
            offsetBy = PointHelper.Distance(firstUnitPoint, unitPoint);
            PolygonParameter polygonParameter = new(polygonParam.Points, polygonParam.CenterPoint, polygonParam.Radius, polygonParam.Sides, polygonParam.InclinedAngle);
            polygonParameter.Radius += isInsideOffset ? (0.0 - offsetBy) : offsetBy;
            int num2 = 360 / polygonParameter.Sides;
            UnitPoint[] array = new UnitPoint[polygonParameter.Sides];
            for (int i = 0; i < polygonParameter.Sides; i++)
            {
                double value6 = polygonParameter.InclinedAngle + (i * num2);
                double value7 = polygonParameter.CenterPoint.XWhole + (polygonParameter.Radius * Math.Cos(ConversionHelper.DegressToRadians(value6)));
                double value8 = polygonParameter.CenterPoint.YWhole + (polygonParameter.Radius * Math.Sin(ConversionHelper.DegressToRadians(value6)));
                ref UnitPoint reference = ref array[i];
                reference = new UnitPoint(value7, value8);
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
            UnitPoint otherUnitPoint = RectangleHelper.RectangleCenterPoint(boundingRectangle2);
            UnitPoint offset = unitPoint - otherUnitPoint;
            ovalParameter.AddOffset(offset);
            return ovalParameter;
        }

        public static void MeetLines(ref LineParameter line1, ref LineParameter line2, bool changeLine1StartPoint, bool changeLine2StartPoint)
        {
            ArgumentNullException.ThrowIfNull(line1);
            LineParameter lineParameter = new(line1.StartPoint, line1.EndPoint);
            ArgumentNullException.ThrowIfNull(line2);
            LineParameter otherLineParameter = new(line2.StartPoint, line2.EndPoint);
            UnitPoint unitPoint = LineHelper.LinesIntersectPoint(lineParameter.StartPoint, lineParameter.EndPoint, otherLineParameter.StartPoint, otherLineParameter.EndPoint);
            if (unitPoint == UnitPoint.Empty)
            {
                UnitPoint apparentIntersectPoint = LineHelper.FindApparentIntersectPoint(lineParameter.StartPoint, lineParameter.EndPoint, otherLineParameter.StartPoint, otherLineParameter.EndPoint, bool0: true, bool1: true);
                if (apparentIntersectPoint == UnitPoint.Empty)
                {
                    return;
                }
                lineParameter.ExtendLineToPoint(apparentIntersectPoint, changeLine1StartPoint);
                otherLineParameter.ExtendLineToPoint(apparentIntersectPoint, changeLine2StartPoint);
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
                    otherLineParameter.StartPoint = unitPoint;
                }
                else
                {
                    otherLineParameter.EndPoint = unitPoint;
                }
            }
            line1.StartPoint = lineParameter.StartPoint;
            line1.EndPoint = lineParameter.EndPoint;
            line2.StartPoint = otherLineParameter.StartPoint;
            line2.EndPoint = otherLineParameter.EndPoint;
        }
    }
}
