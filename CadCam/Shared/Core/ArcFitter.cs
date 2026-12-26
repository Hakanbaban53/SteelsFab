using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using System;
using System.Collections.Generic;
using System.Linq;

internal class ArcFitter
{
    internal static List<IDrawObject> FitShapes(List<IDrawObject> drawObjects)
    {
        List<IDrawObject> list = [];
        List<UnitPoint> unitPoints = [];
        List<IDrawObject> otherDrawObjects = [];
        foreach (IDrawObject item in drawObjects)
        {
            if (item.ObjectType is not CommonEnums.EShape.PolyLine and not CommonEnums.EShape.Spline and not CommonEnums.EShape.Ellipse)
            {
                unitPoints.AddRange(item.GetPolylinePoints(isAllPoints: false));
            }
            else
            {
                otherDrawObjects.Add(item);
            }
        }
        list.AddRange(FitPoints(unitPoints));
        foreach (IDrawObject drawObject in otherDrawObjects)
        {
            unitPoints = [.. drawObject.GetPolylinePoints(isAllPoints: false)];
            list.AddRange(FitPoints(unitPoints));
        }
        return list;
    }

    internal static List<IDrawObject> FitPoints(List<UnitPoint> unitPoints)
    {
        List<IDrawObject> list = FitSegments(unitPoints);
        return list.IsNullOrEmpty() ? list : MergeAdjacentSegments(list);
    }

    internal static List<IDrawObject> FitPoints(bool merge, List<UnitPoint> unitPoints)
    {
        List<IDrawObject> list = FitSegments(unitPoints);
        return list.IsNullOrEmpty() || !merge ? list : MergeAdjacentSegments(list);
    }

    internal static List<IDrawObject> MergeSegments(List<IDrawObject> drawObjects)
    {
        return MergeAdjacentSegments(drawObjects);
    }

    private static List<IDrawObject> FitSegments(List<UnitPoint> unitPoints)
    {
        List<IDrawObject> list = [];
        if (unitPoints.Count < 2)
        {
            return list;
        }
        int num;
        for (num = 0; num < unitPoints.Count - 1; num++)
        {
            int i = num + 1;
            UnitPoint unitPoint = unitPoints[num];
            UnitPoint otherUnitPoint = unitPoints[i];
            while (i < unitPoints.Count - 1 && unitPoint.EqualsInPrecision4(otherUnitPoint))
            {
                i++;
                otherUnitPoint = unitPoints[i];
            }
            int nextIndex = i + 1;
            UnitPoint empty;
            if (nextIndex < unitPoints.Count)
            {
                empty = unitPoints[nextIndex];
                while (nextIndex < unitPoints.Count && otherUnitPoint.EqualsInPrecision4(empty))
                {
                    nextIndex++;
                    if (nextIndex == unitPoints.Count)
                    {
                        break;
                    }
                    empty = unitPoints[nextIndex];
                }
                ArcParameter? validArcParamFromThreePoints = GetValidArcParamFromThreePoints(unitPoint, otherUnitPoint, empty, checkStraightLine: true);
                if (validArcParamFromThreePoints != null)
                {
                    IDrawObject item = ShapeFactory.CreateShape(CommonEnums.EShape.Arc, validArcParamFromThreePoints);
                    list.Add(item);
                    num = nextIndex - 1;
                }
                else
                {
                    int index = (num > 0) ? (num - 1) : 0;
                    UnitPoint thirdUnitPoint = unitPoints[index];
                    empty = otherUnitPoint;
                    otherUnitPoint = unitPoint;
                    unitPoint = thirdUnitPoint;
                    validArcParamFromThreePoints = GetValidArcParamFromPreviousPoints(unitPoint, otherUnitPoint, empty);
                    if (validArcParamFromThreePoints != null)
                    {
                        IDrawObject shape = ShapeFactory.CreateShape(CommonEnums.EShape.Arc, validArcParamFromThreePoints);
                        list.Add(shape);
                        num = i - 1;
                    }
                    else
                    {
                        list.Add(ShapeFactory.CreateShape(CommonEnums.EShape.Line, new LineParameter(otherUnitPoint, empty)));
                        if (nextIndex == unitPoints.Count - 1)
                        {
                            for (; i < nextIndex; i++)
                            {
                                list.Add(ShapeFactory.CreateShape(CommonEnums.EShape.Line, new LineParameter(unitPoints[i], unitPoints[i + 1])));
                            }
                        }
                        num = i - 1;
                    }
                }
            }
            else
            {
                nextIndex = unitPoints.Count - 1;
                i = num--;
                if (num < 0)
                {
                    num = 0;
                }
                unitPoint = unitPoints[num];
                otherUnitPoint = unitPoints[i];
                empty = unitPoints[nextIndex];
                ArcParameter? validArcParamFromPreviousPoints = GetValidArcParamFromPreviousPoints(unitPoint, otherUnitPoint, empty);
                if (validArcParamFromPreviousPoints != null)
                {
                    IDrawObject drawObject = ShapeFactory.CreateShape(CommonEnums.EShape.Arc, validArcParamFromPreviousPoints);
                    list.Add(drawObject);
                }
                else
                {
                    list.Add(ShapeFactory.CreateShape(CommonEnums.EShape.Line, new LineParameter(otherUnitPoint, empty)));
                }
                num = nextIndex - 1;
            }
        }
        return list;
    }

    private static List<IDrawObject> MergeAdjacentSegments(List<IDrawObject> drawObjects)
    {
        List<IDrawObject> list = [];
        IDrawObject? drawObject = null;
        foreach (IDrawObject item in drawObjects)
        {
            if (drawObject == null)
            {
                drawObject = item;
                list.Add(item);
            }
            else if (item.ObjectType == CommonEnums.EShape.Line)
            {
                if (drawObject.ObjectType is not CommonEnums.EShape.Line and not CommonEnums.EShape.PolyLine)
                {
                    drawObject = item;
                    list.Add(item);
                    continue;
                }
                PolyLineTool polyLine = drawObject.GetPolyLine();
                PolyLineTool otherPolyLine = item.GetPolyLine();
                polyLine.IsSelected = false;
                polyLine.PolyLineParam.PolylinePoints.AddRange([.. otherPolyLine.PolyLineParam.PolylinePoints.Skip(1)]);
                drawObject = polyLine;
                list[^1] = drawObject;
            }
            else if (item.ObjectType == CommonEnums.EShape.Arc && drawObject.ObjectType == CommonEnums.EShape.Arc)
            {
                ArcParameter arcParam = ((ArcTool)item).ArcParam;
                ArcParameter otherArcParam = ((ArcTool)drawObject).ArcParam;
                bool flag = false;
                if (arcParam.Radius.EqualsInPrecision4(otherArcParam.Radius) && arcParam.CenterPoint.IsConnected(otherArcParam.CenterPoint))
                {
                    if (otherArcParam.EndPoint.IsConnected(arcParam.StartPoint))
                    {
                        otherArcParam.EndPoint = arcParam.EndPoint;
                        flag = true;
                    }
                    else if (otherArcParam.EndPoint.IsConnected(arcParam.EndPoint))
                    {
                        otherArcParam.EndPoint = arcParam.StartPoint;
                        flag = true;
                    }
                    else if (otherArcParam.StartPoint.IsConnected(arcParam.EndPoint))
                    {
                        otherArcParam.StartPoint = arcParam.StartPoint;
                        flag = true;
                    }
                    else if (otherArcParam.StartPoint.IsConnected(arcParam.StartPoint))
                    {
                        otherArcParam.StartPoint = arcParam.EndPoint;
                        flag = true;
                    }
                }
                if (!flag)
                {
                    drawObject = item;
                    list.Add(item);
                }
            }
            else
            {
                list.Add(item);
                drawObject = item;
            }
        }
        return list;
    }

    internal static ArcParameter? CreateArcParamFromThreePoints(UnitPoint p1, UnitPoint p2, UnitPoint p3)
    {
        UnitPoint firstMidpoint = LineHelper.LineMidpointWhole(p1, p2);
        double num = LineHelper.LineAngle(p1, p2);
        double firstPerpendicular = ConversionHelper.DegressToRadians(num - 90.0);
        UnitPoint secondUnitPoint = HitUtil.LineEndpointFloating(firstMidpoint, firstPerpendicular, 1.0, roundToWhole: false);
        UnitPoint unitPoint = LineHelper.LineMidpointWhole(p1, p3);
        double lineAngle = LineHelper.LineAngle(p1, p3);
        double angle = ConversionHelper.DegressToRadians(lineAngle - 90.0);
        UnitPoint endPoint = HitUtil.LineEndpointFloating(unitPoint, angle, 1.0, roundToWhole: false);
        UnitPoint apparentIntersectPoint = LineHelper.FindApparentIntersectPoint(firstMidpoint, secondUnitPoint, unitPoint, endPoint, requireOnFirst: true, requireOnSecond: true);
        ArcParameter? result = null;
        if (apparentIntersectPoint.IsNaN)
        {
            return result;
        }
        double r = PointHelper.Distance(apparentIntersectPoint, p3);
        double sAngle = LineHelper.LineAngle(apparentIntersectPoint, p1);
        double eAngle = LineHelper.LineAngle(apparentIntersectPoint, p3);
        List<UnitPoint> closedPoints = [p1, p2, p3, apparentIntersectPoint, p1];
        if (ShapeHelper.GetDirection(closedPoints) == CommonEnums.EArc3PDirection.kCW)
        {
            sAngle = LineHelper.LineAngle(apparentIntersectPoint, p3);
            eAngle = LineHelper.LineAngle(apparentIntersectPoint, p1);
        }
        return new ArcParameter(apparentIntersectPoint, r, sAngle, eAngle);
    }

    private static bool IsNearlyAxisAligned(UnitPoint firstUnitPoint, UnitPoint secondUnitPoint)
    {
        const double toleranceDegrees = 0.45;
        double remainder = LineHelper.LineAngle(firstUnitPoint, secondUnitPoint) % 90.0;
        return Math.Abs((90.0 - remainder) % 90.0) <= toleranceDegrees;
    }

    private static ArcParameter? GetValidArcParamFromThreePoints(UnitPoint p1, UnitPoint p2, UnitPoint p3, bool checkStraightLine)
    {
        double firstDistance = PointHelper.Distance(p1, p2);
        double secondDistance = PointHelper.Distance(p3, p2);
        if (Math.Abs(firstDistance - secondDistance) > Math.Min(firstDistance, secondDistance))
        {
            return null;
        }
        if ((checkStraightLine && IsNearlyAxisAligned(p1, p2)) || IsNearlyAxisAligned(p2, p3))
        {
            return null;
        }
        double maxDeviation = 0.1555;
        double shortestSide = Math.Min(firstDistance, secondDistance);
        if (shortestSide <= maxDeviation)
        {
            maxDeviation = shortestSide / 2.0;
        }
        ArcParameter? arcParameter = CreateArcParamFromThreePoints(p1, p2, p3);
        if (arcParameter == null)
        {
            return arcParameter;
        }
        UnitPoint arcCenter = arcParameter.ArcCenter;
        UnitPoint centerPoint = arcParameter.CenterPoint;
        double radius = arcParameter.Radius;
        UnitPoint intersection = LineHelper.FindApparentIntersectPoint(centerPoint, arcCenter, p2, p3, requireOnFirst: true, requireOnSecond: true);
        if (PointHelper.Distance(intersection, centerPoint).Round(3) > radius.Round(3))
        {
            intersection = LineHelper.FindApparentIntersectPoint(centerPoint, arcCenter, p1, p2, requireOnFirst: true, requireOnSecond: true);
        }
        return !(Math.Abs(arcParameter.SweepAngle.Round() % 360.0) >= 90.0) && !PointHelper.Distance(intersection, arcCenter).GreaterThanInP4(maxDeviation)
            ? arcParameter
            : null;
    }

    private static ArcParameter? GetValidArcParamFromPreviousPoints(UnitPoint p1, UnitPoint p2, UnitPoint p3)
    {
        ArcParameter? validArcParamFromThreePoints = GetValidArcParamFromThreePoints(p1, p2, p3, checkStraightLine: false);
        if (validArcParamFromThreePoints != null && ArcHelper.IsPointOnArc(validArcParamFromThreePoints, p2))
        {
            List<UnitPoint> closedPoints = [p1, p2, p3, validArcParamFromThreePoints.CenterPoint, p1];
            if (ShapeHelper.GetDirection(closedPoints) == CommonEnums.EArc3PDirection.kCW)
            {
                validArcParamFromThreePoints.EndPoint = p2;
            }
            else
            {
                validArcParamFromThreePoints.StartPoint = p2;
            }
            if (!IsNearlyAxisAligned(validArcParamFromThreePoints.StartPoint, validArcParamFromThreePoints.EndPoint))
            {
                return validArcParamFromThreePoints;
            }
        }
        return null;
    }
}
