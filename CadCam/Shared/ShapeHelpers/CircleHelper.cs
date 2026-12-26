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

        public static int CircleLineIntersects(double xWhole, double yWhole, double radius, double lineStartX, double lineStartY, double lineEndX, double lineEndY, ref double hitX, ref double hitY, ref double secondX, ref double secondY)
        {
            double num = lineEndX - lineStartX;
            double deltaY = lineEndY - lineStartY;
            double offsetX = lineStartX - xWhole;
            double offsetY = lineStartY - yWhole;
            double quadraticA = (num * num) + (deltaY * deltaY);
            double quadraticB = 2.0 * ((num * offsetX) + (deltaY * offsetY));
            double quadraticC = (offsetX * offsetX) + (offsetY * offsetY) - (radius * radius);
            double discriminant = (quadraticB * quadraticB) - (4.0 * quadraticA * quadraticC);
            if ((quadraticA <= 0.0001) | (discriminant < 0.0))
            {
                return 0;
            }
            if (discriminant == 0.0)
            {
                double singleRoot = (0.0 - quadraticB) / (2.0 * quadraticA);
                hitX = lineStartX + (singleRoot * num);
                hitY = lineStartY + (singleRoot * deltaY);
                return 1;
            }
            double discriminantRoot = Math.Sqrt(discriminant);
            double twiceA = 2.0 * quadraticA;
            double firstRoot = (0.0 - quadraticB + discriminantRoot) / twiceA;
            hitX = lineStartX + (firstRoot * num);
            hitY = lineStartY + (firstRoot * deltaY);
            double secondRoot = (0.0 - quadraticB - discriminantRoot) / twiceA;
            if (firstRoot == secondRoot)
            {
                return 1;
            }
            secondX = lineStartX + (secondRoot * num);
            secondY = lineStartY + (secondRoot * deltaY);
            return 2;
        }

        public static int FindLineCircleIntersections(double centerPointX, double centerPointY, double radius, double lineStartX, double lineStartY, double lineEndX, double lineEndY, ref double firstX, ref double firstY, ref double secondX, ref double secondY)
        {
            double num = lineEndX - lineStartX;
            double deltaY = lineEndY - lineStartY;
            double quadraticA = (num * num) + (deltaY * deltaY);
            double quadraticB = 2.0 * ((num * (lineStartX - centerPointX)) + (deltaY * (lineStartY - centerPointY)));
            double quadraticC = ((lineStartX - centerPointX) * (lineStartX - centerPointX)) + ((lineStartY - centerPointY) * (lineStartY - centerPointY)) - (radius * radius);
            double value = (quadraticB * quadraticB) - (4.0 * quadraticA * quadraticC);
            value = Math.Round(value, 6);
            if ((quadraticA <= 1E-07) | (value < 0.0))
            {
                return 0;
            }
            double root;
            if (value == 0.0)
            {
                root = (0.0 - quadraticB) / (2.0 * quadraticA);
                firstX = lineStartX + (root * num);
                firstY = lineStartY + (root * deltaY);
                return 1;
            }
            root = (0.0 - quadraticB + Math.Sqrt(value)) / (2.0 * quadraticA);
            firstX = lineStartX + (root * num);
            firstY = lineStartY + (root * deltaY);
            root = (0.0 - quadraticB - Math.Sqrt(value)) / (2.0 * quadraticA);
            secondX = lineStartX + (root * num);
            secondY = lineStartY + (root * deltaY);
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

        public static IReadOnlyList<IDrawObject>? ConvertCircleToArcs(CircleTool? circle, bool isOuterShape, int angleStep)
        {
            if (circle != null && !(circle.CircleParam.Radius <= 0.0) && angleStep != 0)
            {
                List<IDrawObject> list = [];
                CommonEnums.EArc3PDirection eArc3PDirection = (!isOuterShape) ? CommonEnums.EArc3PDirection.kCCW : CommonEnums.EArc3PDirection.kCW;
                int num = 360 / angleStep;
                if (num <= 0)
                {
                    return null;
                }
                double startAngle = 0.0;
                double nextAngle = startAngle + num;
                UnitPoint a = PointOnCircle(circle.CircleParam.CenterPoint, circle.CircleParam.Radius, ConversionHelper.DegressToRadians(startAngle));
                for (int i = 0; i < angleStep; i++)
                {
                    UnitPoint unitPoint = PointOnCircle(circle.CircleParam.CenterPoint, circle.CircleParam.Radius, ConversionHelper.DegressToRadians(nextAngle));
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
                    startAngle += num;
                    nextAngle = startAngle + num;
                    a = unitPoint;
                }
                return ShapeHelper.ArrangeShapesInContinuousOrder(list, eArc3PDirection);
            }
            return null;
        }

        public static List<IDrawObject>? ConvertCircleToCurves(CircleTool? circle, bool isOuterShape, int angleStep)
        {
            if (circle != null && !(circle.CircleParam.Radius <= 0.0) && angleStep != 0)
            {
                List<IDrawObject> list = [];
                CommonEnums.EArc3PDirection eArc3PDirection = (!isOuterShape) ? CommonEnums.EArc3PDirection.kCCW : CommonEnums.EArc3PDirection.kCW;
                int num = 360 / angleStep;
                if (num <= 0)
                {
                    return null;
                }
                double startAngle = 0.0;
                double endAngle = startAngle + num;
                UnitPoint startPoint = PointOnCircle(circle.CircleParam.CenterPoint, circle.CircleParam.Radius, ConversionHelper.DegressToRadians(startAngle));
                for (int i = 0; i < angleStep; i++)
                {
                    UnitPoint unitPoint = PointOnCircle(circle.CircleParam.CenterPoint, circle.CircleParam.Radius, ConversionHelper.DegressToRadians(endAngle));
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
                    startAngle = (startAngle + num) % 360.0;
                    endAngle = (endAngle + num) % 360.0;
                    startPoint = unitPoint;
                }
                return ShapeHelper.ArrangeShapesInContinuousOrder(list, eArc3PDirection);
            }
            return null;
        }

        public static List<IDrawObject>? ConvertCircleToCurves(CircleTool circle, bool isOuterLead, int angleStep, double lineAngle)
        {
            if (circle != null && !(circle.CircleParam.Radius <= 0.0) && angleStep != 0)
            {
                List<IDrawObject> list = [];
                CommonEnums.EArc3PDirection eArc3PDirection = (!isOuterLead) ? CommonEnums.EArc3PDirection.kCCW : CommonEnums.EArc3PDirection.kCW;
                int num = 360 / angleStep;
                if (num <= 0)
                {
                    return null;
                }
                double startAngle = lineAngle;
                double endAngle = startAngle + num;
                UnitPoint startPoint = PointOnCircle(circle.CircleParam.CenterPoint, circle.CircleParam.Radius, ConversionHelper.DegressToRadians(startAngle));
                for (int i = 0; i < angleStep; i++)
                {
                    UnitPoint unitPoint = PointOnCircle(circle.CircleParam.CenterPoint, circle.CircleParam.Radius, ConversionHelper.DegressToRadians(endAngle));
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
                    startAngle = (startAngle + num) % 360.0;
                    endAngle = (endAngle + num) % 360.0;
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
