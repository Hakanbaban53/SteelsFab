using SteelsFab.CadCam.Shared.ShapeHelpers;
using System;
using System.Collections.Generic;

namespace SteelsFab.CadCam.Shared.Core
{
    internal static partial class HitUtil
    {
        /// <summary>The index of the first point under <paramref name="pointToCheck"/>, or -1.</summary>
        public static int IndexOfHitPoint(ICanvas canvas, IReadOnlyList<UnitPoint> points, UnitPoint pointToCheck)
        {
            ArgumentNullException.ThrowIfNull(points);
            ArgumentNullException.ThrowIfNull(canvas);
            for (int i = 0; i < points.Count; i++)
            {
                if (CircleHelper.CircleHitPoint(points[i], canvas.CoOrdinateSys.GetHitWidth(), pointToCheck))
                {
                    return i;
                }
            }
            return -1;
        }

        public enum IntersectionStatus
        {
            NonIntersecting,
            IsIntersecting,
            ShapeClosed
        }

        public static double Angle2D(double unitPointX, double unitPointY, double otherUnitPointX, double otherUnitPointY)
        {
            double num = Math.Atan2(unitPointY, unitPointX);
            double angleRadians = Math.Atan2(otherUnitPointY, otherUnitPointX);
            double twopi;
            for (twopi = angleRadians - num; twopi > Math.PI; twopi -= Common.TWOPI)
            {
            }
            for (; twopi < -Math.PI; twopi += Common.TWOPI)
            {
            }
            return twopi;
        }

        public static UnitPoint TangentPointOnCircle(UnitPoint firstUnitPoint, double radius, UnitPoint secondUnitPoint, bool bool0)
        {
            double deltaX = firstUnitPoint.X - secondUnitPoint.X;
            double deltaY = firstUnitPoint.Y - secondUnitPoint.Y;
            double num = Math.Sqrt((deltaX * deltaX) + (deltaY * deltaY));
            if (!double.IsFinite(num) || !double.IsFinite(radius) || num <= double.Epsilon || radius < 0.0 || radius > num)
            {
                return UnitPoint.Empty;
            }

            double num2 = LineHelper.LineAngleR(firstUnitPoint, secondUnitPoint, 0.0);
            double ratio = Math.Clamp(radius / num, -1.0, 1.0);
            double angleRadians = Math.Asin(ratio);
            double num4 = Math.Acos(ratio);
            double angle = (Math.PI / 2.0) + (num2 - angleRadians);
            if (bool0)
            {
                angle = num2 - num4;
            }
            return LineEndpointFloating(firstUnitPoint, angle, radius, roundToWhole: false);
        }

        public static UnitPoint LineEndpointFloatingNoRoundOff(double xWhole, double yWhole, double angle, double segmentLength)
        {
            double num = Math.Cos(angle) * segmentLength;
            double num2 = Math.Sin(angle) * segmentLength;
            return new UnitPoint(xWhole + num, yWhole + num2);
        }

        public static UnitPoint LineEndpoint(UnitPoint unitPoint, double direction, double offsetBy)
        {
            return LineEndpoint(unitPoint.XWhole, unitPoint.YWhole, direction, offsetBy);
        }

        public static UnitPoint LineEndpoint(UnitPoint unitPoint, double num, double offsetBy, bool bool0)
        {
            return LineEndpoint(unitPoint.XWhole, unitPoint.YWhole, num, offsetBy, bool0);
        }

        public static UnitPoint LineEndpoint(double xWhole, double yWhole, double direction, double offsetBy)
        {
            return LineEndpoint(xWhole, yWhole, direction, offsetBy, bool0: true);
        }

        public static void LineEndpoint(ref double double0, ref double double1, double double2, double double3, bool bool0, ref double double4, ref double double5)
        {
            if (bool0)
            {
                double num = Math.Round(Math.Cos(double2) * double3);
                double num2 = Math.Round(Math.Sin(double2) * double3);
                double4 = double0 + num;
                double5 = double1 + num2;
            }
            else
            {
                double num3 = Math.Round(Math.Cos(double2) * double3, 6);
                double num4 = Math.Round(Math.Sin(double2) * double3, 6);
                double4 = double0 + num3;
                double5 = double1 + num4;
            }
        }

        public static UnitPoint LineEndpoint(double xWhole, double yWhole, double direction, double offsetBy, bool bool0)
        {
            direction %= Math.PI * 2.0;
            if (bool0)
            {
                double num = Math.Round(Math.Cos(direction) * offsetBy);
                double num2 = Math.Round(Math.Sin(direction) * offsetBy);
                return new UnitPoint(xWhole + num, yWhole + num2);
            }
            double num3 = Math.Round(Math.Cos(direction) * offsetBy, 6);
            double num4 = Math.Round(Math.Sin(direction) * offsetBy, 6);
            return new UnitPoint(xWhole + num3, yWhole + num4);
        }

        public static bool IsPointOnBezierCurve(UnitPoint startPoint, UnitPoint firstUnitPoint, UnitPoint secondUnitPoint, UnitPoint endPoint, UnitPoint point, double hitWidth)
        {
            double x = startPoint.X;
            double y = startPoint.Y;
            double x2 = firstUnitPoint.X;
            double y2 = firstUnitPoint.Y;
            double x3 = secondUnitPoint.X;
            double num = 0.0 - secondUnitPoint.Y;
            double x4 = endPoint.X;
            double y3 = endPoint.Y;
            double num2 = 1.0;
            double num3 = 0.0;
            double num4 = 0.0;
            while (true)
            {
                if (num4 <= 30.0)
                {
                    double value6 = (x * num2 * num2 * num2) + (x2 * 3.0 * num2 * num2 * num3) + (x3 * 3.0 * num2 * num3 * num3) + (x4 * num3 * num3 * num3);
                    double value7 = (y * num2 * num2 * num2) + (y2 * 3.0 * num2 * num2 * num3) + (num * 3.0 * num2 * num3 * num3) + (y3 * num3 * num3 * num3);
                    if (CircleHelper.PointInPoint(new UnitPoint(value6, value7), point, hitWidth))
                    {
                        break;
                    }
                    num2 -= 0.0333;
                    num3 = 1.0 - num2;
                    num4++;
                    continue;
                }
                return false;
            }
            return true;
        }


        public static bool IsShapeSelfIntersectsForAll(IReadOnlyList<IDrawObject> firstDrawObjects, double tolerance, ref List<IDrawObject> secondDrawObjects)
        {
            ArgumentNullException.ThrowIfNull(firstDrawObjects);
            ArgumentNullException.ThrowIfNull(secondDrawObjects);
            for (int i = 1; i < firstDrawObjects.Count; i++)
            {
                IDrawObject drawObject = firstDrawObjects[i - 1];
                for (int j = i; j < firstDrawObjects.Count; j++)
                {
                    IDrawObject otherDrawObject = firstDrawObjects[j];
                    if (drawObject.ObjectType == CommonEnums.EShape.Line)
                    {
                        if (otherDrawObject.ObjectType == CommonEnums.EShape.Arc)
                        {
                            if (!ShapeIntersectionHelper.IsValidLineCurveIntersetion((LineParameter)drawObject.ShapeParam, ((ArcParameter)otherDrawObject.ShapeParam).GetCurveParameter(), tolerance))
                            {
                                if (!secondDrawObjects.Contains(otherDrawObject))
                                {
                                    secondDrawObjects.Add(otherDrawObject);
                                }
                                if (!secondDrawObjects.Contains(drawObject))
                                {
                                    secondDrawObjects.Add(drawObject);
                                }
                            }
                        }
                        else if (otherDrawObject.ObjectType == CommonEnums.EShape.Line && !ShapeIntersectionHelper.IsValidLineLineIntersection((LineParameter)drawObject.ShapeParam, (LineParameter)otherDrawObject.ShapeParam, tolerance))
                        {
                            if (!secondDrawObjects.Contains(otherDrawObject))
                            {
                                secondDrawObjects.Add(otherDrawObject);
                            }
                            if (!secondDrawObjects.Contains(drawObject))
                            {
                                secondDrawObjects.Add(drawObject);
                            }
                        }
                    }
                    else
                    {
                        if (drawObject.ObjectType != CommonEnums.EShape.Arc)
                        {
                            continue;
                        }
                        if (otherDrawObject.ObjectType == CommonEnums.EShape.Arc)
                        {
                            if (!ShapeIntersectionHelper.IsValidCurveCurveIntersection(((ArcParameter)drawObject.ShapeParam).GetCurveParameter(), ((ArcParameter)otherDrawObject.ShapeParam).GetCurveParameter(), tolerance))
                            {
                                if (!secondDrawObjects.Contains(otherDrawObject))
                                {
                                    secondDrawObjects.Add(otherDrawObject);
                                }
                                if (!secondDrawObjects.Contains(drawObject))
                                {
                                    secondDrawObjects.Add(drawObject);
                                }
                            }
                        }
                        else if (otherDrawObject.ObjectType == CommonEnums.EShape.Line && !ShapeIntersectionHelper.IsValidLineCurveIntersetion((LineParameter)otherDrawObject.ShapeParam, ((ArcParameter)drawObject.ShapeParam).GetCurveParameter(), tolerance))
                        {
                            if (!secondDrawObjects.Contains(otherDrawObject))
                            {
                                secondDrawObjects.Add(otherDrawObject);
                            }
                            if (!secondDrawObjects.Contains(drawObject))
                            {
                                secondDrawObjects.Add(drawObject);
                            }
                        }
                    }
                }
            }
            return secondDrawObjects.Count > 0;
        }

        public static bool IsShapeSelfIntersectsForAllExtended(IReadOnlyList<IShapeParameter> firstShapeParameters, ref List<IShapeParameter> secondShapeParameters, double tolerance)
        {
            ArgumentNullException.ThrowIfNull(firstShapeParameters);
            ArgumentNullException.ThrowIfNull(secondShapeParameters);
            for (int i = 1; i < firstShapeParameters.Count; i++)
            {
                IShapeParameter shapeParameter = firstShapeParameters[i - 1];
                for (int j = i; j < firstShapeParameters.Count; j++)
                {
                    IShapeParameter shapeParameter2 = firstShapeParameters[j];
                    if (shapeParameter is LightLineParameter)
                    {
                        if (shapeParameter2 is LightCurveParameter)
                        {
                            if (!ShapeIntersectionHelper.IsValidLineCurveIntersetionExtended((LightLineParameter)shapeParameter, (LightCurveParameter)shapeParameter2, tolerance))
                            {
                                if (!secondShapeParameters.Contains(shapeParameter2))
                                {
                                    secondShapeParameters.Add(shapeParameter2);
                                }
                                if (!secondShapeParameters.Contains(shapeParameter))
                                {
                                    secondShapeParameters.Add(shapeParameter);
                                }
                            }
                        }
                        else if (shapeParameter2 is LightLineParameter && !ShapeIntersectionHelper.IsValidLineLineIntersectionExtended((LightLineParameter)shapeParameter, (LightLineParameter)shapeParameter2, tolerance))
                        {
                            if (!secondShapeParameters.Contains(shapeParameter2))
                            {
                                secondShapeParameters.Add(shapeParameter2);
                            }
                            if (!secondShapeParameters.Contains(shapeParameter))
                            {
                                secondShapeParameters.Add(shapeParameter);
                            }
                        }
                    }
                    else
                    {
                        if (shapeParameter is not LightCurveParameter)
                        {
                            continue;
                        }
                        if (shapeParameter2 is LightCurveParameter)
                        {
                            if (!ShapeIntersectionHelper.IsValidCurveCurveIntersectionExtended((LightCurveParameter)shapeParameter, (LightCurveParameter)shapeParameter2, tolerance))
                            {
                                if (!secondShapeParameters.Contains(shapeParameter2))
                                {
                                    secondShapeParameters.Add(shapeParameter2);
                                }
                                if (!secondShapeParameters.Contains(shapeParameter))
                                {
                                    secondShapeParameters.Add(shapeParameter);
                                }
                            }
                        }
                        else if (shapeParameter2 is LightLineParameter && !ShapeIntersectionHelper.IsValidLineCurveIntersetionExtended((LightLineParameter)shapeParameter2, (LightCurveParameter)shapeParameter, tolerance))
                        {
                            if (!secondShapeParameters.Contains(shapeParameter2))
                            {
                                secondShapeParameters.Add(shapeParameter2);
                            }
                            if (!secondShapeParameters.Contains(shapeParameter))
                            {
                                secondShapeParameters.Add(shapeParameter);
                            }
                        }
                    }
                }
            }
            return secondShapeParameters.Count > 0;
        }

        internal static ResolveIntersectionStatus GetContourIntersection(IDrawObject first, IDrawObject second,
            ref UnitPoint intersection, ref UnitPoint otherIntersection)
        {
            return first switch
            {
                LineTool { ObjectType: CommonEnums.EShape.Line } line =>
                    IsIntersectsWithLine(line, second, ref intersection, ref otherIntersection, CommonConstants.ResolveTolerance),
                CurveTool { ObjectType: CommonEnums.EShape.Curve } curve when
                    second.ObjectType is CommonEnums.EShape.Line or CommonEnums.EShape.Curve =>
                    IsIntersectsWithCurve(curve, second, ref intersection, ref otherIntersection, CommonConstants.ResolveTolerance),
                _ => ResolveIntersectionStatus.NonIntersecting
            };
        }

        public static ResolveIntersectionStatus IsIntersectsWithLine(LineTool? line, IDrawObject drawObject, ref UnitPoint firstUnitPoint, ref UnitPoint secondUnitPoint, double resolveTolerance)
        {
            ArgumentNullException.ThrowIfNull(drawObject);
            if (drawObject.ObjectType == CommonEnums.EShape.Arc)
            {
                ArcParameter arcParameter = (ArcParameter)drawObject.ShapeParam;
                ArgumentNullException.ThrowIfNull(line);
                switch (IntersectionHelper.ArcLineIntersection(arcParameter, line.LineParam, ref firstUnitPoint, ref secondUnitPoint))
                {
                    case 0:
                        return ResolveIntersectionStatus.NonIntersecting;
                    case 1:
                        if ((!line.LineParam.StartPoint.IsEqual(firstUnitPoint) && !line.LineParam.StartPoint.IsConnected(firstUnitPoint, resolveTolerance) && !line.LineParam.EndPoint.IsEqual(firstUnitPoint) && !line.LineParam.EndPoint.IsConnected(firstUnitPoint, resolveTolerance)) || (!arcParameter.StartPoint.IsEqual(firstUnitPoint) && !arcParameter.StartPoint.IsConnected(firstUnitPoint, resolveTolerance) && !arcParameter.EndPoint.IsEqual(firstUnitPoint) && !arcParameter.EndPoint.IsConnected(firstUnitPoint, resolveTolerance)))
                        {
                            return ResolveIntersectionStatus.IsIntersecting;
                        }
                        return ResolveIntersectionStatus.NonIntersecting;
                    default:
                        if ((!line.LineParam.StartPoint.IsEqual(firstUnitPoint) && !line.LineParam.StartPoint.IsConnected(firstUnitPoint, resolveTolerance) && !line.LineParam.EndPoint.IsEqual(firstUnitPoint) && !line.LineParam.EndPoint.IsConnected(firstUnitPoint, resolveTolerance)) || (!arcParameter.StartPoint.IsEqual(firstUnitPoint) && !arcParameter.StartPoint.IsConnected(firstUnitPoint, resolveTolerance) && !arcParameter.EndPoint.IsEqual(firstUnitPoint) && !arcParameter.EndPoint.IsConnected(firstUnitPoint, resolveTolerance)))
                        {
                            return ResolveIntersectionStatus.IsIntersecting;
                        }
                        if ((!line.LineParam.StartPoint.IsEqual(secondUnitPoint) && !line.LineParam.StartPoint.IsConnected(secondUnitPoint, resolveTolerance) && !line.LineParam.EndPoint.IsEqual(secondUnitPoint) && !line.LineParam.EndPoint.IsConnected(secondUnitPoint, resolveTolerance)) || (!arcParameter.StartPoint.IsEqual(secondUnitPoint) && !arcParameter.StartPoint.IsConnected(secondUnitPoint, resolveTolerance) && !arcParameter.EndPoint.IsEqual(secondUnitPoint) && !arcParameter.EndPoint.IsConnected(secondUnitPoint, resolveTolerance)))
                        {
                            return ResolveIntersectionStatus.IsIntersecting;
                        }
                        return ResolveIntersectionStatus.ShapeClosed;
                }
            }
            if (drawObject.ObjectType == CommonEnums.EShape.Line)
            {
                LineParameter lineParameter = (LineParameter)drawObject.ShapeParam;
                ArgumentNullException.ThrowIfNull(line);
                ResolveIntersectionStatus resolveIntersectionStatus = LineHelper.LinesIntersect(line.LineParam.StartPoint, line.LineParam.EndPoint, lineParameter.StartPoint, lineParameter.EndPoint, ref firstUnitPoint, bool0: true, bool1: false, bool2: false);
                switch (resolveIntersectionStatus)
                {
                    case ResolveIntersectionStatus.IsIntersecting:
                        if ((!line.LineParam.StartPoint.IsEqual(firstUnitPoint) && !line.LineParam.StartPoint.IsConnected(firstUnitPoint, resolveTolerance) && !line.LineParam.EndPoint.IsEqual(firstUnitPoint) && !line.LineParam.EndPoint.IsConnected(firstUnitPoint, resolveTolerance)) || (!lineParameter.StartPoint.IsEqual(firstUnitPoint) && !lineParameter.StartPoint.IsConnected(firstUnitPoint, resolveTolerance) && !lineParameter.EndPoint.IsEqual(firstUnitPoint) && !lineParameter.EndPoint.IsConnected(firstUnitPoint, resolveTolerance)))
                        {
                            return ResolveIntersectionStatus.IsIntersecting;
                        }
                        return ResolveIntersectionStatus.NonIntersecting;
                    case ResolveIntersectionStatus.Parallel:
                        resolveIntersectionStatus = LineHelper.GetParallelLinesIntersectionType(line.LineParam, lineParameter, resolveTolerance, ref firstUnitPoint);
                        break;
                    case ResolveIntersectionStatus.NonIntersecting:
                    case ResolveIntersectionStatus.Shape1InsideShape2:
                    case ResolveIntersectionStatus.Shape2InsideShape1:
                    case ResolveIntersectionStatus.ShapeClosed:
                    case ResolveIntersectionStatus.Overlaps:
                    default:
                        break;
                }
                return resolveIntersectionStatus;
            }
            if (drawObject.ObjectType == CommonEnums.EShape.Curve)
            {
                CurveParameter curveParameter = (CurveParameter)drawObject.ShapeParam;
                ArgumentNullException.ThrowIfNull(line);
                switch (IntersectionHelper.CurveLineIntersection(curveParameter, line.LineParam, resolveTolerance, ref firstUnitPoint, ref secondUnitPoint))
                {
                    case 0:
                        return ResolveIntersectionStatus.NonIntersecting;
                    case 1:
                        if ((!line.LineParam.StartPoint.IsEqual(firstUnitPoint) && !line.LineParam.StartPoint.IsConnected(firstUnitPoint, resolveTolerance) && !line.LineParam.EndPoint.IsEqual(firstUnitPoint) && !line.LineParam.EndPoint.IsConnected(firstUnitPoint, resolveTolerance)) || (!curveParameter.StartPoint.IsEqual(firstUnitPoint) && !curveParameter.StartPoint.IsConnected(firstUnitPoint, resolveTolerance) && !curveParameter.EndPoint.IsEqual(firstUnitPoint) && !curveParameter.EndPoint.IsConnected(firstUnitPoint, resolveTolerance)))
                        {
                            return ResolveIntersectionStatus.IsIntersecting;
                        }
                        return ResolveIntersectionStatus.NonIntersecting;
                    default:
                        if ((!line.LineParam.StartPoint.IsEqual(firstUnitPoint) && !line.LineParam.StartPoint.IsConnected(firstUnitPoint, resolveTolerance) && !line.LineParam.EndPoint.IsEqual(firstUnitPoint) && !line.LineParam.EndPoint.IsConnected(firstUnitPoint, resolveTolerance)) || (!curveParameter.StartPoint.IsEqual(firstUnitPoint) && !curveParameter.StartPoint.IsConnected(firstUnitPoint, resolveTolerance) && !curveParameter.EndPoint.IsEqual(firstUnitPoint) && !curveParameter.EndPoint.IsConnected(firstUnitPoint, resolveTolerance)))
                        {
                            return ResolveIntersectionStatus.IsIntersecting;
                        }
                        if ((!line.LineParam.StartPoint.IsEqual(secondUnitPoint) && !line.LineParam.StartPoint.IsConnected(secondUnitPoint, resolveTolerance) && !line.LineParam.EndPoint.IsEqual(secondUnitPoint) && !line.LineParam.EndPoint.IsConnected(secondUnitPoint, resolveTolerance)) || (!curveParameter.StartPoint.IsEqual(secondUnitPoint) && !curveParameter.StartPoint.IsConnected(secondUnitPoint, resolveTolerance) && !curveParameter.EndPoint.IsEqual(secondUnitPoint) && !curveParameter.EndPoint.IsConnected(secondUnitPoint, resolveTolerance)))
                        {
                            firstUnitPoint = secondUnitPoint;
                            return ResolveIntersectionStatus.IsIntersecting;
                        }
                        return ResolveIntersectionStatus.ShapeClosed;
                }
            }
            return ResolveIntersectionStatus.NonIntersecting;
        }

        public static ResolveIntersectionStatus IsIntersectsWithCurve(CurveTool? curve, IDrawObject drawObject, ref UnitPoint firstUnitPoint, ref UnitPoint secondUnitPoint, double resolveTolerance)
        {
            ArgumentNullException.ThrowIfNull(drawObject);
            if (drawObject.ObjectType == CommonEnums.EShape.Curve)
            {
                CurveParameter curveParameter = (CurveParameter)drawObject.ShapeParam;
                ArgumentNullException.ThrowIfNull(curve);
                switch (IntersectionHelper.CurveCurveIntersection(curve.CurveParam, curveParameter, resolveTolerance, ref firstUnitPoint, ref secondUnitPoint))
                {
                    case 0:
                        return ResolveIntersectionStatus.NonIntersecting;
                    case 1:
                        if ((!curve.CurveParam.StartPoint.IsEqual(firstUnitPoint) && !curve.CurveParam.StartPoint.IsConnected(firstUnitPoint, resolveTolerance) && !curve.CurveParam.EndPoint.IsEqual(firstUnitPoint) && !curve.CurveParam.EndPoint.IsConnected(firstUnitPoint, resolveTolerance)) || (!curveParameter.StartPoint.IsEqual(firstUnitPoint) && !curveParameter.StartPoint.IsConnected(firstUnitPoint, resolveTolerance) && !curveParameter.EndPoint.IsEqual(firstUnitPoint) && !curveParameter.EndPoint.IsConnected(firstUnitPoint, resolveTolerance)))
                        {
                            return ResolveIntersectionStatus.IsIntersecting;
                        }
                        return ResolveIntersectionStatus.NonIntersecting;
                    default:
                        if ((!curve.CurveParam.StartPoint.IsEqual(firstUnitPoint) && !curve.CurveParam.StartPoint.IsConnected(firstUnitPoint, resolveTolerance) && !curve.CurveParam.EndPoint.IsEqual(firstUnitPoint) && !curve.CurveParam.EndPoint.IsConnected(firstUnitPoint, resolveTolerance)) || (!curveParameter.StartPoint.IsEqual(firstUnitPoint) && !curveParameter.StartPoint.IsConnected(firstUnitPoint, resolveTolerance) && !curveParameter.EndPoint.IsEqual(firstUnitPoint) && !curveParameter.EndPoint.IsConnected(firstUnitPoint, resolveTolerance)))
                        {
                            return ResolveIntersectionStatus.IsIntersecting;
                        }
                        if ((!curve.CurveParam.StartPoint.IsEqual(secondUnitPoint) && !curve.CurveParam.StartPoint.IsConnected(secondUnitPoint, resolveTolerance) && !curve.CurveParam.EndPoint.IsEqual(secondUnitPoint) && !curve.CurveParam.EndPoint.IsConnected(secondUnitPoint, resolveTolerance)) || (!curveParameter.StartPoint.IsEqual(secondUnitPoint) && !curveParameter.StartPoint.IsConnected(secondUnitPoint, resolveTolerance) && !curveParameter.EndPoint.IsEqual(secondUnitPoint) && !curveParameter.EndPoint.IsConnected(secondUnitPoint, resolveTolerance)))
                        {
                            firstUnitPoint = secondUnitPoint;
                            return ResolveIntersectionStatus.IsIntersecting;
                        }
                        return ResolveIntersectionStatus.ShapeClosed;
                }
            }
            LineParameter lineParameter = (LineParameter)drawObject.ShapeParam;
            ArgumentNullException.ThrowIfNull(curve);
            switch (IntersectionHelper.CurveLineIntersection(curve.CurveParam, lineParameter, resolveTolerance, ref firstUnitPoint, ref secondUnitPoint))
            {
                case 0:
                    return ResolveIntersectionStatus.NonIntersecting;
                case 1:
                    if ((!curve.CurveParam.StartPoint.IsEqual(firstUnitPoint) && !curve.CurveParam.StartPoint.IsConnected(firstUnitPoint, resolveTolerance) && !curve.CurveParam.EndPoint.IsEqual(firstUnitPoint) && !curve.CurveParam.EndPoint.IsConnected(firstUnitPoint, resolveTolerance)) || (!lineParameter.StartPoint.IsEqual(firstUnitPoint) && !lineParameter.StartPoint.IsConnected(firstUnitPoint, resolveTolerance) && !lineParameter.EndPoint.IsEqual(firstUnitPoint) && !lineParameter.EndPoint.IsConnected(firstUnitPoint, resolveTolerance)))
                    {
                        return ResolveIntersectionStatus.IsIntersecting;
                    }
                    return ResolveIntersectionStatus.NonIntersecting;
                default:
                    if ((!curve.CurveParam.StartPoint.IsEqual(firstUnitPoint) && !curve.CurveParam.StartPoint.IsConnected(firstUnitPoint, resolveTolerance) && !curve.CurveParam.EndPoint.IsEqual(firstUnitPoint) && !curve.CurveParam.EndPoint.IsConnected(firstUnitPoint, resolveTolerance)) || (!lineParameter.StartPoint.IsEqual(firstUnitPoint) && !lineParameter.StartPoint.IsConnected(firstUnitPoint, resolveTolerance) && !lineParameter.EndPoint.IsEqual(firstUnitPoint) && !lineParameter.EndPoint.IsConnected(firstUnitPoint, resolveTolerance)))
                    {
                        return ResolveIntersectionStatus.IsIntersecting;
                    }
                    if ((!curve.CurveParam.StartPoint.IsEqual(secondUnitPoint) && !curve.CurveParam.StartPoint.IsConnected(secondUnitPoint, resolveTolerance) && !curve.CurveParam.EndPoint.IsEqual(secondUnitPoint) && !curve.CurveParam.EndPoint.IsConnected(secondUnitPoint, resolveTolerance)) || (!lineParameter.StartPoint.IsEqual(secondUnitPoint) && !lineParameter.StartPoint.IsConnected(secondUnitPoint, resolveTolerance) && !lineParameter.EndPoint.IsEqual(secondUnitPoint) && !lineParameter.EndPoint.IsConnected(secondUnitPoint, resolveTolerance)))
                    {
                        return ResolveIntersectionStatus.IsIntersecting;
                    }
                    return ResolveIntersectionStatus.ShapeClosed;
            }
        }
    }
}
