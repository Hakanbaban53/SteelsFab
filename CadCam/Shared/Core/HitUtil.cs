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

        public static double Angle2D(double double0, double double1, double double2, double double3)
        {
            double num = Math.Atan2(double1, double0);
            double num2 = Math.Atan2(double3, double2);
            double num3;
            for (num3 = num2 - num; num3 > Math.PI; num3 -= Common.TWOPI)
            {
            }
            for (; num3 < -Math.PI; num3 += Common.TWOPI)
            {
            }
            return num3;
        }

        public static UnitPoint TangentPointOnCircle(UnitPoint firstUnitPoint, double double0, UnitPoint secondUnitPoint, bool bool0)
        {
            double deltaX = firstUnitPoint.X - secondUnitPoint.X;
            double deltaY = firstUnitPoint.Y - secondUnitPoint.Y;
            double num = Math.Sqrt((deltaX * deltaX) + (deltaY * deltaY));
            if (!double.IsFinite(num) || !double.IsFinite(double0) || num <= double.Epsilon || double0 < 0.0 || double0 > num)
            {
                return UnitPoint.Empty;
            }

            double num2 = LineHelper.LineAngleR(firstUnitPoint, secondUnitPoint, 0.0);
            double ratio = Math.Clamp(double0 / num, -1.0, 1.0);
            double num3 = Math.Asin(ratio);
            double num4 = Math.Acos(ratio);
            double double_1 = (Math.PI / 2.0) + (num2 - num3);
            if (bool0)
            {
                double_1 = num2 - num4;
            }
            return LineEndpointFloating(firstUnitPoint, double_1, double0, roundToWhole: false);
        }

        public static UnitPoint LineEndpointFloatingNoRoundOff(double double0, double double1, double double2, double double3)
        {
            double num = Math.Cos(double2) * double3;
            double num2 = Math.Sin(double2) * double3;
            return new UnitPoint(double0 + num, double1 + num2);
        }

        public static UnitPoint LineEndpoint(UnitPoint unitPoint, double double0, double double1)
        {
            return LineEndpoint(unitPoint.XWhole, unitPoint.YWhole, double0, double1);
        }

        public static UnitPoint LineEndpoint(UnitPoint unitPoint, double double0, double double1, bool bool0)
        {
            return LineEndpoint(unitPoint.XWhole, unitPoint.YWhole, double0, double1, bool0);
        }

        public static UnitPoint LineEndpoint(double double0, double double1, double double2, double double3)
        {
            return LineEndpoint(double0, double1, double2, double3, bool0: true);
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

        public static UnitPoint LineEndpoint(double double0, double double1, double double2, double double3, bool bool0)
        {
            double2 %= Math.PI * 2.0;
            if (bool0)
            {
                double num = Math.Round(Math.Cos(double2) * double3);
                double num2 = Math.Round(Math.Sin(double2) * double3);
                return new UnitPoint(double0 + num, double1 + num2);
            }
            double num3 = Math.Round(Math.Cos(double2) * double3, 6);
            double num4 = Math.Round(Math.Sin(double2) * double3, 6);
            return new UnitPoint(double0 + num3, double1 + num4);
        }

        public static bool IsPointOnBezierCurve(UnitPoint unitPoint0, UnitPoint unitPoint1, UnitPoint unitPoint2, UnitPoint unitPoint3, UnitPoint unitPoint4, double double0)
        {
            double x = unitPoint0.X;
            double y = unitPoint0.Y;
            double x2 = unitPoint1.X;
            double y2 = unitPoint1.Y;
            double x3 = unitPoint2.X;
            double num = 0.0 - unitPoint2.Y;
            double x4 = unitPoint3.X;
            double y3 = unitPoint3.Y;
            double num2 = 1.0;
            double num3 = 0.0;
            double num4 = 0.0;
            while (true)
            {
                if (num4 <= 30.0)
                {
                    double double_1 = (x * num2 * num2 * num2) + (x2 * 3.0 * num2 * num2 * num3) + (x3 * 3.0 * num2 * num3 * num3) + (x4 * num3 * num3 * num3);
                    double double_2 = (y * num2 * num2 * num2) + (y2 * 3.0 * num2 * num2 * num3) + (num * 3.0 * num2 * num3 * num3) + (y3 * num3 * num3 * num3);
                    if (CircleHelper.PointInPoint(new UnitPoint(double_1, double_2), unitPoint4, double0))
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


        public static bool IsShapeSelfIntersectsForAll(IReadOnlyList<IDrawObject> firstDrawObjects, double double0, ref List<IDrawObject> secondDrawObjects)
        {
            ArgumentNullException.ThrowIfNull(firstDrawObjects);
            ArgumentNullException.ThrowIfNull(secondDrawObjects);
            for (int i = 1; i < firstDrawObjects.Count; i++)
            {
                IDrawObject drawObject = firstDrawObjects[i - 1];
                for (int j = i; j < firstDrawObjects.Count; j++)
                {
                    IDrawObject drawObject2 = firstDrawObjects[j];
                    if (drawObject.ObjectType == CommonEnums.EShape.Line)
                    {
                        if (drawObject2.ObjectType == CommonEnums.EShape.Arc)
                        {
                            if (!ShapeIntersectionHelper.IsValidLineCurveIntersetion((LineParameter)drawObject.ShapeParam, ((ArcParameter)drawObject2.ShapeParam).GetCurveParameter(), double0))
                            {
                                if (!secondDrawObjects.Contains(drawObject2))
                                {
                                    secondDrawObjects.Add(drawObject2);
                                }
                                if (!secondDrawObjects.Contains(drawObject))
                                {
                                    secondDrawObjects.Add(drawObject);
                                }
                            }
                        }
                        else if (drawObject2.ObjectType == CommonEnums.EShape.Line && !ShapeIntersectionHelper.IsValidLineLineIntersection((LineParameter)drawObject.ShapeParam, (LineParameter)drawObject2.ShapeParam, double0))
                        {
                            if (!secondDrawObjects.Contains(drawObject2))
                            {
                                secondDrawObjects.Add(drawObject2);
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
                        if (drawObject2.ObjectType == CommonEnums.EShape.Arc)
                        {
                            if (!ShapeIntersectionHelper.IsValidCurveCurveIntersection(((ArcParameter)drawObject.ShapeParam).GetCurveParameter(), ((ArcParameter)drawObject2.ShapeParam).GetCurveParameter(), double0))
                            {
                                if (!secondDrawObjects.Contains(drawObject2))
                                {
                                    secondDrawObjects.Add(drawObject2);
                                }
                                if (!secondDrawObjects.Contains(drawObject))
                                {
                                    secondDrawObjects.Add(drawObject);
                                }
                            }
                        }
                        else if (drawObject2.ObjectType == CommonEnums.EShape.Line && !ShapeIntersectionHelper.IsValidLineCurveIntersetion((LineParameter)drawObject2.ShapeParam, ((ArcParameter)drawObject.ShapeParam).GetCurveParameter(), double0))
                        {
                            if (!secondDrawObjects.Contains(drawObject2))
                            {
                                secondDrawObjects.Add(drawObject2);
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

        public static bool IsShapeSelfIntersectsForAllExtended(IReadOnlyList<IShapeParameter> firstShapeParameters, ref List<IShapeParameter> secondShapeParameters, double double0)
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
                            if (!ShapeIntersectionHelper.IsValidLineCurveIntersetionExtended((LightLineParameter)shapeParameter, (LightCurveParameter)shapeParameter2, double0))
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
                        else if (shapeParameter2 is LightLineParameter && !ShapeIntersectionHelper.IsValidLineLineIntersectionExtended((LightLineParameter)shapeParameter, (LightLineParameter)shapeParameter2, double0))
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
                            if (!ShapeIntersectionHelper.IsValidCurveCurveIntersectionExtended((LightCurveParameter)shapeParameter, (LightCurveParameter)shapeParameter2, double0))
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
                        else if (shapeParameter2 is LightLineParameter && !ShapeIntersectionHelper.IsValidLineCurveIntersetionExtended((LightLineParameter)shapeParameter2, (LightCurveParameter)shapeParameter, double0))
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

        public static ResolveIntersectionStatus IsIntersectsWithLine(LineTool? line, IDrawObject drawObject, ref UnitPoint firstUnitPoint, ref UnitPoint secondUnitPoint, double double0)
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
                        if ((!line.LineParam.StartPoint.IsEqual(firstUnitPoint) && !line.LineParam.StartPoint.IsConnected(firstUnitPoint, double0) && !line.LineParam.EndPoint.IsEqual(firstUnitPoint) && !line.LineParam.EndPoint.IsConnected(firstUnitPoint, double0)) || (!arcParameter.StartPoint.IsEqual(firstUnitPoint) && !arcParameter.StartPoint.IsConnected(firstUnitPoint, double0) && !arcParameter.EndPoint.IsEqual(firstUnitPoint) && !arcParameter.EndPoint.IsConnected(firstUnitPoint, double0)))
                        {
                            return ResolveIntersectionStatus.IsIntersecting;
                        }
                        return ResolveIntersectionStatus.NonIntersecting;
                    default:
                        if ((!line.LineParam.StartPoint.IsEqual(firstUnitPoint) && !line.LineParam.StartPoint.IsConnected(firstUnitPoint, double0) && !line.LineParam.EndPoint.IsEqual(firstUnitPoint) && !line.LineParam.EndPoint.IsConnected(firstUnitPoint, double0)) || (!arcParameter.StartPoint.IsEqual(firstUnitPoint) && !arcParameter.StartPoint.IsConnected(firstUnitPoint, double0) && !arcParameter.EndPoint.IsEqual(firstUnitPoint) && !arcParameter.EndPoint.IsConnected(firstUnitPoint, double0)))
                        {
                            return ResolveIntersectionStatus.IsIntersecting;
                        }
                        if ((!line.LineParam.StartPoint.IsEqual(secondUnitPoint) && !line.LineParam.StartPoint.IsConnected(secondUnitPoint, double0) && !line.LineParam.EndPoint.IsEqual(secondUnitPoint) && !line.LineParam.EndPoint.IsConnected(secondUnitPoint, double0)) || (!arcParameter.StartPoint.IsEqual(secondUnitPoint) && !arcParameter.StartPoint.IsConnected(secondUnitPoint, double0) && !arcParameter.EndPoint.IsEqual(secondUnitPoint) && !arcParameter.EndPoint.IsConnected(secondUnitPoint, double0)))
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
                        if ((!line.LineParam.StartPoint.IsEqual(firstUnitPoint) && !line.LineParam.StartPoint.IsConnected(firstUnitPoint, double0) && !line.LineParam.EndPoint.IsEqual(firstUnitPoint) && !line.LineParam.EndPoint.IsConnected(firstUnitPoint, double0)) || (!lineParameter.StartPoint.IsEqual(firstUnitPoint) && !lineParameter.StartPoint.IsConnected(firstUnitPoint, double0) && !lineParameter.EndPoint.IsEqual(firstUnitPoint) && !lineParameter.EndPoint.IsConnected(firstUnitPoint, double0)))
                        {
                            return ResolveIntersectionStatus.IsIntersecting;
                        }
                        return ResolveIntersectionStatus.NonIntersecting;
                    case ResolveIntersectionStatus.Parallel:
                        resolveIntersectionStatus = LineHelper.GetParallelLinesIntersectionType(line.LineParam, lineParameter, double0, ref firstUnitPoint);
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
                switch (IntersectionHelper.CurveLineIntersection(curveParameter, line.LineParam, double0, ref firstUnitPoint, ref secondUnitPoint))
                {
                    case 0:
                        return ResolveIntersectionStatus.NonIntersecting;
                    case 1:
                        if ((!line.LineParam.StartPoint.IsEqual(firstUnitPoint) && !line.LineParam.StartPoint.IsConnected(firstUnitPoint, double0) && !line.LineParam.EndPoint.IsEqual(firstUnitPoint) && !line.LineParam.EndPoint.IsConnected(firstUnitPoint, double0)) || (!curveParameter.StartPoint.IsEqual(firstUnitPoint) && !curveParameter.StartPoint.IsConnected(firstUnitPoint, double0) && !curveParameter.EndPoint.IsEqual(firstUnitPoint) && !curveParameter.EndPoint.IsConnected(firstUnitPoint, double0)))
                        {
                            return ResolveIntersectionStatus.IsIntersecting;
                        }
                        return ResolveIntersectionStatus.NonIntersecting;
                    default:
                        if ((!line.LineParam.StartPoint.IsEqual(firstUnitPoint) && !line.LineParam.StartPoint.IsConnected(firstUnitPoint, double0) && !line.LineParam.EndPoint.IsEqual(firstUnitPoint) && !line.LineParam.EndPoint.IsConnected(firstUnitPoint, double0)) || (!curveParameter.StartPoint.IsEqual(firstUnitPoint) && !curveParameter.StartPoint.IsConnected(firstUnitPoint, double0) && !curveParameter.EndPoint.IsEqual(firstUnitPoint) && !curveParameter.EndPoint.IsConnected(firstUnitPoint, double0)))
                        {
                            return ResolveIntersectionStatus.IsIntersecting;
                        }
                        if ((!line.LineParam.StartPoint.IsEqual(secondUnitPoint) && !line.LineParam.StartPoint.IsConnected(secondUnitPoint, double0) && !line.LineParam.EndPoint.IsEqual(secondUnitPoint) && !line.LineParam.EndPoint.IsConnected(secondUnitPoint, double0)) || (!curveParameter.StartPoint.IsEqual(secondUnitPoint) && !curveParameter.StartPoint.IsConnected(secondUnitPoint, double0) && !curveParameter.EndPoint.IsEqual(secondUnitPoint) && !curveParameter.EndPoint.IsConnected(secondUnitPoint, double0)))
                        {
                            firstUnitPoint = secondUnitPoint;
                            return ResolveIntersectionStatus.IsIntersecting;
                        }
                        return ResolveIntersectionStatus.ShapeClosed;
                }
            }
            return ResolveIntersectionStatus.NonIntersecting;
        }

        public static ResolveIntersectionStatus IsIntersectsWithCurve(CurveTool? curve, IDrawObject drawObject, ref UnitPoint firstUnitPoint, ref UnitPoint secondUnitPoint, double double0)
        {
            ArgumentNullException.ThrowIfNull(drawObject);
            if (drawObject.ObjectType == CommonEnums.EShape.Curve)
            {
                CurveParameter curveParameter = (CurveParameter)drawObject.ShapeParam;
                ArgumentNullException.ThrowIfNull(curve);
                switch (IntersectionHelper.CurveCurveIntersection(curve.CurveParam, curveParameter, double0, ref firstUnitPoint, ref secondUnitPoint))
                {
                    case 0:
                        return ResolveIntersectionStatus.NonIntersecting;
                    case 1:
                        if ((!curve.CurveParam.StartPoint.IsEqual(firstUnitPoint) && !curve.CurveParam.StartPoint.IsConnected(firstUnitPoint, double0) && !curve.CurveParam.EndPoint.IsEqual(firstUnitPoint) && !curve.CurveParam.EndPoint.IsConnected(firstUnitPoint, double0)) || (!curveParameter.StartPoint.IsEqual(firstUnitPoint) && !curveParameter.StartPoint.IsConnected(firstUnitPoint, double0) && !curveParameter.EndPoint.IsEqual(firstUnitPoint) && !curveParameter.EndPoint.IsConnected(firstUnitPoint, double0)))
                        {
                            return ResolveIntersectionStatus.IsIntersecting;
                        }
                        return ResolveIntersectionStatus.NonIntersecting;
                    default:
                        if ((!curve.CurveParam.StartPoint.IsEqual(firstUnitPoint) && !curve.CurveParam.StartPoint.IsConnected(firstUnitPoint, double0) && !curve.CurveParam.EndPoint.IsEqual(firstUnitPoint) && !curve.CurveParam.EndPoint.IsConnected(firstUnitPoint, double0)) || (!curveParameter.StartPoint.IsEqual(firstUnitPoint) && !curveParameter.StartPoint.IsConnected(firstUnitPoint, double0) && !curveParameter.EndPoint.IsEqual(firstUnitPoint) && !curveParameter.EndPoint.IsConnected(firstUnitPoint, double0)))
                        {
                            return ResolveIntersectionStatus.IsIntersecting;
                        }
                        if ((!curve.CurveParam.StartPoint.IsEqual(secondUnitPoint) && !curve.CurveParam.StartPoint.IsConnected(secondUnitPoint, double0) && !curve.CurveParam.EndPoint.IsEqual(secondUnitPoint) && !curve.CurveParam.EndPoint.IsConnected(secondUnitPoint, double0)) || (!curveParameter.StartPoint.IsEqual(secondUnitPoint) && !curveParameter.StartPoint.IsConnected(secondUnitPoint, double0) && !curveParameter.EndPoint.IsEqual(secondUnitPoint) && !curveParameter.EndPoint.IsConnected(secondUnitPoint, double0)))
                        {
                            firstUnitPoint = secondUnitPoint;
                            return ResolveIntersectionStatus.IsIntersecting;
                        }
                        return ResolveIntersectionStatus.ShapeClosed;
                }
            }
            LineParameter lineParameter = (LineParameter)drawObject.ShapeParam;
            ArgumentNullException.ThrowIfNull(curve);
            switch (IntersectionHelper.CurveLineIntersection(curve.CurveParam, lineParameter, double0, ref firstUnitPoint, ref secondUnitPoint))
            {
                case 0:
                    return ResolveIntersectionStatus.NonIntersecting;
                case 1:
                    if ((!curve.CurveParam.StartPoint.IsEqual(firstUnitPoint) && !curve.CurveParam.StartPoint.IsConnected(firstUnitPoint, double0) && !curve.CurveParam.EndPoint.IsEqual(firstUnitPoint) && !curve.CurveParam.EndPoint.IsConnected(firstUnitPoint, double0)) || (!lineParameter.StartPoint.IsEqual(firstUnitPoint) && !lineParameter.StartPoint.IsConnected(firstUnitPoint, double0) && !lineParameter.EndPoint.IsEqual(firstUnitPoint) && !lineParameter.EndPoint.IsConnected(firstUnitPoint, double0)))
                    {
                        return ResolveIntersectionStatus.IsIntersecting;
                    }
                    return ResolveIntersectionStatus.NonIntersecting;
                default:
                    if ((!curve.CurveParam.StartPoint.IsEqual(firstUnitPoint) && !curve.CurveParam.StartPoint.IsConnected(firstUnitPoint, double0) && !curve.CurveParam.EndPoint.IsEqual(firstUnitPoint) && !curve.CurveParam.EndPoint.IsConnected(firstUnitPoint, double0)) || (!lineParameter.StartPoint.IsEqual(firstUnitPoint) && !lineParameter.StartPoint.IsConnected(firstUnitPoint, double0) && !lineParameter.EndPoint.IsEqual(firstUnitPoint) && !lineParameter.EndPoint.IsConnected(firstUnitPoint, double0)))
                    {
                        return ResolveIntersectionStatus.IsIntersecting;
                    }
                    if ((!curve.CurveParam.StartPoint.IsEqual(secondUnitPoint) && !curve.CurveParam.StartPoint.IsConnected(secondUnitPoint, double0) && !curve.CurveParam.EndPoint.IsEqual(secondUnitPoint) && !curve.CurveParam.EndPoint.IsConnected(secondUnitPoint, double0)) || (!lineParameter.StartPoint.IsEqual(secondUnitPoint) && !lineParameter.StartPoint.IsConnected(secondUnitPoint, double0) && !lineParameter.EndPoint.IsEqual(secondUnitPoint) && !lineParameter.EndPoint.IsConnected(secondUnitPoint, double0)))
                    {
                        return ResolveIntersectionStatus.IsIntersecting;
                    }
                    return ResolveIntersectionStatus.ShapeClosed;
            }
        }
    }
}
