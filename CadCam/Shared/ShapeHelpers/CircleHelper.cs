using SteelsFab.CadCam.CAM.Bevel;
using SteelsFab.CadCam.Shared.Core;
using System;
using System.Collections.Generic;

namespace SteelsFab.CadCam.Shared.ShapeHelpers
{
    internal partial class CircleHelper
    {

        public static bool CircleHitPoint(UnitPoint firstUnitPoint, double pointRadius, UnitPoint secondUnitPoint)
        {
            double num = firstUnitPoint.X - pointRadius;
            double right = firstUnitPoint.X + pointRadius;
            if (!(secondUnitPoint.X < num) && secondUnitPoint.X <= right)
            {
                double top = firstUnitPoint.Y - pointRadius;
                double bottom = firstUnitPoint.Y + pointRadius;
                return secondUnitPoint.Y >= top && secondUnitPoint.Y <= bottom;
            }
            return false;
        }

        public static bool CircleHitPointFloating(UnitPoint firstUnitPoint, double pointTolerance, UnitPoint secondUnitPoint)
        {
            double num = firstUnitPoint.XWhole - pointTolerance;
            double right = firstUnitPoint.XWhole + pointTolerance;
            if (!(secondUnitPoint.XWhole < num) && secondUnitPoint.XWhole <= right)
            {
                double top = firstUnitPoint.YWhole - pointTolerance;
                double bottom = firstUnitPoint.YWhole + pointTolerance;
                return secondUnitPoint.YWhole >= top && secondUnitPoint.YWhole <= bottom;
            }
            return false;
        }

        public static bool CircleHitPointFloating(ref double centerX, ref double centerY, double tolerance, ref UnitPoint unitPoint)
        {
            double num = centerX - tolerance;
            double right = centerX + tolerance;
            if (!(unitPoint.XWhole < num) && unitPoint.XWhole <= right)
            {
                double top = centerY - tolerance;
                double bottom = centerY + tolerance;
                return unitPoint.YWhole >= top && unitPoint.YWhole <= bottom;
            }
            return false;
        }

        public static bool CircleHitPointFloating(ref double centerX, ref double centerY, double tolerance, ref double secondX, ref double secondY)
        {
            double num = centerX - tolerance;
            double right = centerX + tolerance;
            if (!(secondX < num) && secondX <= right)
            {
                double top = centerY - tolerance;
                double bottom = centerY + tolerance;
                return secondY >= top && secondY <= bottom;
            }
            return false;
        }

        public static bool IsPointInCircle(ref double firstXWhole, ref double firstYWhole, ref double radius, ref UnitPoint unitPoint, double tolerance)
        {
            double num = PointHelper.Distance(ref firstXWhole, ref firstYWhole, ref unitPoint);
            return num >= radius - tolerance && num <= radius + tolerance;
        }

        public static bool IsPointInCircle(UnitPoint firstUnitPoint, double radius, UnitPoint secondUnitPoint, double tolerance)
        {
            double num = PointHelper.Distance(firstUnitPoint, secondUnitPoint);
            return num >= radius - tolerance && num <= radius + tolerance;
        }

        public static bool IsPointInsideCircle(UnitPoint firstUnitPoint, double radius, UnitPoint secondUnitPoint)
        {
            double num = PointHelper.Distance(firstUnitPoint, secondUnitPoint);
            return num < radius;
        }

        public static bool IsPointInsideCircle(CircleParameter circle, UnitPoint testPoint)
        {
            ArgumentNullException.ThrowIfNull(circle);
            return IsPointInsideCircle(circle.CenterPoint, circle.Radius, testPoint);
        }

        public static bool IsPointInsideCircle(CircleParameter circle, ref double testPointX, ref double testPointY)
        {
            ArgumentNullException.ThrowIfNull(circle);
            double num = PointHelper.Distance(circle.CenterPoint.XWhole, circle.CenterPoint.YWhole, testPointX, testPointY);
            return num < circle.Radius;
        }

        public static bool PointInPoint(UnitPoint firstUnitPoint, UnitPoint secondUnitPoint, double tolerance)
        {
            return !firstUnitPoint.IsEmpty && !secondUnitPoint.IsEmpty && firstUnitPoint.X >= secondUnitPoint.X - tolerance && firstUnitPoint.X <= secondUnitPoint.X + tolerance && firstUnitPoint.Y >= secondUnitPoint.Y - tolerance && firstUnitPoint.Y <= secondUnitPoint.Y + tolerance;
        }

        public static UnitPoint NearestPointOnCircle(UnitPoint firstUnitPoint, double radius, UnitPoint secondUnitPoint, double angleOffset)
        {
            double num = LineHelper.LineAngleR(firstUnitPoint, secondUnitPoint, ConversionHelper.DegressToRadians(angleOffset));
            double offsetX = Math.Cos(num) * radius;
            double offsetY = Math.Sin(num) * radius;
            return new UnitPoint(firstUnitPoint.XWhole + offsetX, firstUnitPoint.YWhole + offsetY);
        }

        public static int CircleCirlceIntersects(double centerPointX, double centerPointY, double firstRadius, double xWhole, double yWhole, double secondRadius, ref double firstX, ref double firstY, ref double secondX, ref double secondY)
        {
            centerPointX = centerPointX.RoundToSmallPrecision();
            centerPointY = centerPointY.RoundToSmallPrecision();
            firstRadius = firstRadius.RoundToSmallPrecision();
            xWhole = xWhole.RoundToSmallPrecision();
            yWhole = yWhole.RoundToSmallPrecision();
            secondRadius = secondRadius.RoundToSmallPrecision();
            double num = xWhole - centerPointX;
            double deltaY = yWhole - centerPointY;
            double centerDistance = Math.Sqrt(Math.Pow(deltaY, 2.0) + Math.Pow(num, 2.0));
            if (centerDistance == 0.0)
            {
                return firstRadius == secondRadius ? 2 : centerDistance.RoundToThreePrecision() < Math.Abs(firstRadius - secondRadius).RoundToThreePrecision() ? -1 : 0;
            }
            if (centerDistance > firstRadius + secondRadius)
            {
                return 0;
            }
            if (centerDistance < Math.Abs(firstRadius - secondRadius))
            {
                return -1;
            }
            double alongDistance = ((firstRadius * firstRadius) - (secondRadius * secondRadius) + (centerDistance * centerDistance)) / (2.0 * centerDistance);
            double middleX = centerPointX + (num * alongDistance / centerDistance);
            double middleY = centerPointY + (deltaY * alongDistance / centerDistance);
            double halfChord = Math.Sqrt(Math.Pow(firstRadius, 2.0) - Math.Pow(alongDistance, 2.0));
            double offsetX = (0.0 - deltaY) * (halfChord / centerDistance);
            double offsetY = num * (halfChord / centerDistance);
            firstX = middleX + offsetX;
            secondX = middleX - offsetX;
            firstY = middleY + offsetY;
            secondY = middleY - offsetY;
            return 1;
        }

        public static int CircleLineIntersects(double xWhole, double yWhole, double radius, double double3, double double4, double double5, double double6, ref double double7, ref double double8, ref double secondX, ref double secondY)
        {
            double num = double5 - double3;
            double num2 = double6 - double4;
            double num3 = double3 - xWhole;
            double num4 = double4 - yWhole;
            double num5 = (num * num) + (num2 * num2);
            double num6 = 2.0 * ((num * num3) + (num2 * num4));
            double num7 = (num3 * num3) + (num4 * num4) - (radius * radius);
            double num8 = (num6 * num6) - (4.0 * num5 * num7);
            if ((num5 <= 0.0001) | (num8 < 0.0))
            {
                return 0;
            }
            if (num8 == 0.0)
            {
                double num9 = (0.0 - num6) / (2.0 * num5);
                double7 = double3 + (num9 * num);
                double8 = double4 + (num9 * num2);
                return 1;
            }
            double num10 = Math.Sqrt(num8);
            double num11 = 2.0 * num5;
            double num12 = (0.0 - num6 + num10) / num11;
            double7 = double3 + (num12 * num);
            double8 = double4 + (num12 * num2);
            double num13 = (0.0 - num6 - num10) / num11;
            if (num12 == num13)
            {
                return 1;
            }
            secondX = double3 + (num13 * num);
            secondY = double4 + (num13 * num2);
            return 2;
        }

        public static int FindLineCircleIntersections(double centerPointX, double centerPointY, double radius, double double3, double double4, double double5, double double6, ref double firstX, ref double firstY, ref double secondX, ref double secondY)
        {
            double num = double5 - double3;
            double num2 = double6 - double4;
            double num3 = (num * num) + (num2 * num2);
            double num4 = 2.0 * ((num * (double3 - centerPointX)) + (num2 * (double4 - centerPointY)));
            double num5 = ((double3 - centerPointX) * (double3 - centerPointX)) + ((double4 - centerPointY) * (double4 - centerPointY)) - (radius * radius);
            double value = (num4 * num4) - (4.0 * num3 * num5);
            value = Math.Round(value, 6);
            if ((num3 <= 1E-07) | (value < 0.0))
            {
                return 0;
            }
            double num6;
            if (value == 0.0)
            {
                num6 = (0.0 - num4) / (2.0 * num3);
                firstX = double3 + (num6 * num);
                firstY = double4 + (num6 * num2);
                return 1;
            }
            num6 = (0.0 - num4 + Math.Sqrt(value)) / (2.0 * num3);
            firstX = double3 + (num6 * num);
            firstY = double4 + (num6 * num2);
            num6 = (0.0 - num4 - Math.Sqrt(value)) / (2.0 * num3);
            secondX = double3 + (num6 * num);
            secondY = double4 + (num6 * num2);
            return 2;
        }

        public static UnitPoint PointOnCircleAtAngle(UnitPoint unitPoint, double radius, double angle)
        {
            double num = ConversionHelper.DegressToRadians(angle);
            return new UnitPoint
            {
                X = (Math.Cos(num) * radius) + unitPoint.X,
                Y = (Math.Sin(num) * radius) + unitPoint.Y
            };
        }

        public static IReadOnlyList<IDrawObject>? ConvertCircleToArcs(CircleTool? circle, bool isOuterShape, int int0)
        {
            if (circle != null && !(circle.CircleParam.Radius <= 0.0) && int0 != 0)
            {
                List<IDrawObject> list = [];
                CommonEnums.EArc3PDirection eArc3PDirection = (!isOuterShape) ? CommonEnums.EArc3PDirection.kCCW : CommonEnums.EArc3PDirection.kCW;
                int num = 360 / int0;
                if (num <= 0)
                {
                    return null;
                }
                double num2 = 0.0;
                double value6 = num2 + num;
                UnitPoint a = PointOnCircle(circle.CircleParam.CenterPoint, circle.CircleParam.Radius, ConversionHelper.DegressToRadians(num2));
                for (int i = 0; i < int0; i++)
                {
                    UnitPoint unitPoint = PointOnCircle(circle.CircleParam.CenterPoint, circle.CircleParam.Radius, ConversionHelper.DegressToRadians(value6));
                    ArcParameter arcParameter = new(circle.CircleParam.CenterPoint, circle.CircleParam.Radius, a, unitPoint, CommonEnums.EArc3PDirection.kCCW)
                    {
                        Bevel = BevelShapeHelper.CloneBevelParameters(circle.CircleParam.Bevel),
                        IsLastCut = circle.CircleParam.IsLastCut,
                        CutEdgeNotCutEdgeInfo = circle.CircleParam.CutEdgeNotCutEdgeInfo.Clone()
                    };
                    ArcTool arc = ArcTool.GetArc(arcParameter);
                    arc.BevelOperationMode = circle.BevelOperationMode;
                    ShapeHelper.CopyFamilyId(circle, arc);
                    list.Add(arc);
                    num2 += num;
                    value6 = num2 + num;
                    a = unitPoint;
                }
                return ShapeHelper.ArrangeShapesInContinuousOrder(list, eArc3PDirection);
            }
            return null;
        }

        public static List<IDrawObject>? ConvertCircleToCurves(CircleTool? circle, bool isOuterShape, int int0)
        {
            if (circle != null && !(circle.CircleParam.Radius <= 0.0) && int0 != 0)
            {
                List<IDrawObject> list = [];
                CommonEnums.EArc3PDirection eArc3PDirection = (!isOuterShape) ? CommonEnums.EArc3PDirection.kCCW : CommonEnums.EArc3PDirection.kCW;
                int num = 360 / int0;
                if (num <= 0)
                {
                    return null;
                }
                double num2 = 0.0;
                double num3 = num2 + num;
                UnitPoint startPoint = PointOnCircle(circle.CircleParam.CenterPoint, circle.CircleParam.Radius, ConversionHelper.DegressToRadians(num2));
                for (int i = 0; i < int0; i++)
                {
                    UnitPoint unitPoint = PointOnCircle(circle.CircleParam.CenterPoint, circle.CircleParam.Radius, ConversionHelper.DegressToRadians(num3));
                    CurveParameter curveParameter = new(circle.CircleParam.CenterPoint, circle.CircleParam.Radius, startPoint, unitPoint, CommonEnums.EArc3PDirection.kCCW)
                    {
                        IsGenerated = circle.CircleParam.IsGenerated,
                        Bevel = BevelShapeHelper.CloneBevelParameters(circle.CircleParam.Bevel),
                        IsLastCut = circle.CircleParam.IsLastCut,
                        CutEdgeNotCutEdgeInfo = circle.CircleParam.CutEdgeNotCutEdgeInfo.Clone()
                    };
                    CurveTool curve = CurveTool.GetCurve(curveParameter);
                    curve.BevelOperationMode = circle.BevelOperationMode;
                    ShapeHelper.CopyFamilyId(circle, curve);
                    list.Add(curve);
                    num2 = (num2 + num) % 360.0;
                    num3 = (num3 + num) % 360.0;
                    startPoint = unitPoint;
                }
                return ShapeHelper.ArrangeShapesInContinuousOrder(list, eArc3PDirection);
            }
            return null;
        }

        public static List<IDrawObject>? ConvertCircleToCurves(CircleTool circle, bool isOuterLead, int int0, double lineAngle)
        {
            if (circle != null && !(circle.CircleParam.Radius <= 0.0) && int0 != 0)
            {
                List<IDrawObject> list = [];
                CommonEnums.EArc3PDirection eArc3PDirection = (!isOuterLead) ? CommonEnums.EArc3PDirection.kCCW : CommonEnums.EArc3PDirection.kCW;
                int num = 360 / int0;
                if (num <= 0)
                {
                    return null;
                }
                double num2 = lineAngle;
                double num3 = num2 + num;
                UnitPoint startPoint = PointOnCircle(circle.CircleParam.CenterPoint, circle.CircleParam.Radius, ConversionHelper.DegressToRadians(num2));
                for (int i = 0; i < int0; i++)
                {
                    UnitPoint unitPoint = PointOnCircle(circle.CircleParam.CenterPoint, circle.CircleParam.Radius, ConversionHelper.DegressToRadians(num3));
                    CurveParameter curveParameter = new(circle.CircleParam.CenterPoint, circle.CircleParam.Radius, startPoint, unitPoint, CommonEnums.EArc3PDirection.kCCW)
                    {
                        IsGenerated = circle.CircleParam.IsGenerated,
                        Bevel = BevelShapeHelper.CloneBevelParameters(circle.CircleParam.Bevel),
                        IsLastCut = circle.CircleParam.IsLastCut,
                        CutEdgeNotCutEdgeInfo = circle.CircleParam.CutEdgeNotCutEdgeInfo.Clone()
                    };
                    CurveTool curve = CurveTool.GetCurve(curveParameter);
                    curve.BevelOperationMode = circle.BevelOperationMode;
                    ShapeHelper.CopyFamilyId(circle, curve);
                    list.Add(curve);
                    num2 = (num2 + num) % 360.0;
                    num3 = (num3 + num) % 360.0;
                    startPoint = unitPoint;
                }
                return ShapeHelper.ArrangeShapesInContinuousOrder(list, eArc3PDirection);
            }
            return null;
        }

        public static UnitPoint[] GetPolylinePoints(CircleTool circle, int samplePoints)
        {
            ArgumentNullException.ThrowIfNull(circle);
            return SampleCircle(circle.CircleParam.CenterPoint, circle.CircleParam.Radius, samplePoints);
        }
    }
}
