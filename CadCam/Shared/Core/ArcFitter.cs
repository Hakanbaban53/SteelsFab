using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using System;
using System.Collections.Generic;
using System.Linq;

internal class ArcFitter
{
    internal static List<IDrawObject> Smethod_0(List<IDrawObject> drawObjects)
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
        list.AddRange(Smethod1(unitPoints));
        foreach (IDrawObject drawObject in otherDrawObjects)
        {
            unitPoints = [.. drawObject.GetPolylinePoints(isAllPoints: false)];
            list.AddRange(Smethod1(unitPoints));
        }
        return list;
    }

    internal static List<IDrawObject> Smethod1(List<UnitPoint> unitPoints)
    {
        List<IDrawObject> list = Smethod4(unitPoints);
        return list.IsNullOrEmpty() ? list : Smethod5(list);
    }

    internal static List<IDrawObject> Smethod2(bool bool_0, List<UnitPoint> unitPoints)
    {
        List<IDrawObject> list = Smethod4(unitPoints);
        return list.IsNullOrEmpty() ? list : !bool_0 ? list : Smethod5(list);
    }

    internal static List<IDrawObject> Smethod_3(List<IDrawObject> drawObjects)
    {
        return Smethod5(drawObjects);
    }

    private static List<IDrawObject> Smethod4(List<UnitPoint> unitPoints)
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
            int num2 = i + 1;
            UnitPoint empty;
            if (num2 < unitPoints.Count)
            {
                empty = unitPoints[num2];
                while (num2 < unitPoints.Count && otherUnitPoint.EqualsInPrecision4(empty))
                {
                    num2++;
                    if (num2 == unitPoints.Count)
                    {
                        break;
                    }
                    empty = unitPoints[num2];
                }
                ArcParameter? validArcParamFromThreePoints = GetValidArcParamFromThreePoints(unitPoint, otherUnitPoint, empty, checkStraightLine: true);
                if (validArcParamFromThreePoints != null)
                {
                    IDrawObject item = ShapeFactory.CreateShape(CommonEnums.EShape.Arc, validArcParamFromThreePoints);
                    list.Add(item);
                    num = num2 - 1;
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
                        if (num2 == unitPoints.Count - 1)
                        {
                            for (; i < num2; i++)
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
                num2 = unitPoints.Count - 1;
                i = num--;
                if (num < 0)
                {
                    num = 0;
                }
                unitPoint = unitPoints[num];
                otherUnitPoint = unitPoints[i];
                empty = unitPoints[num2];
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
                num = num2 - 1;
            }
        }
        return list;
    }

    private static List<IDrawObject> Smethod5(List<IDrawObject> drawObjects)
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
                PolyLineTool polyLine2 = item.GetPolyLine();
                polyLine.IsSelected = false;
                polyLine.PolyLineParam.PolylinePoints.AddRange([.. polyLine2.PolyLineParam.PolylinePoints.Skip(1)]);
                drawObject = polyLine;
                list[^1] = drawObject;
            }
            else if (item.ObjectType == CommonEnums.EShape.Arc && drawObject.ObjectType == CommonEnums.EShape.Arc)
            {
                ArcParameter arcParam = ((ArcTool)item).ArcParam;
                ArcParameter arcParam2 = ((ArcTool)drawObject).ArcParam;
                bool flag = false;
                if (arcParam.Radius.EqualsInPrecision4(arcParam2.Radius) && arcParam.CenterPoint.IsConnected(arcParam2.CenterPoint))
                {
                    if (arcParam2.EndPoint.IsConnected(arcParam.StartPoint))
                    {
                        arcParam2.EndPoint = arcParam.EndPoint;
                        flag = true;
                    }
                    else if (arcParam2.EndPoint.IsConnected(arcParam.EndPoint))
                    {
                        arcParam2.EndPoint = arcParam.StartPoint;
                        flag = true;
                    }
                    else if (arcParam2.StartPoint.IsConnected(arcParam.EndPoint))
                    {
                        arcParam2.StartPoint = arcParam.StartPoint;
                        flag = true;
                    }
                    else if (arcParam2.StartPoint.IsConnected(arcParam.StartPoint))
                    {
                        arcParam2.StartPoint = arcParam.EndPoint;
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
        UnitPoint unitPoint_ = LineHelper.LineMidpointWhole(p1, p2);
        double num = LineHelper.LineAngle(p1, p2);
        double double_ = ConversionHelper.DegressToRadians(num - 90.0);
        UnitPoint secondUnitPoint = HitUtil.LineEndpointFloating(unitPoint_, double_, 1.0, roundToWhole: false);
        UnitPoint unitPoint = LineHelper.LineMidpointWhole(p1, p3);
        double lineAngle = LineHelper.LineAngle(p1, p3);
        double angle = ConversionHelper.DegressToRadians(lineAngle - 90.0);
        UnitPoint endPoint = HitUtil.LineEndpointFloating(unitPoint, angle, 1.0, roundToWhole: false);
        UnitPoint apparentIntersectPoint = LineHelper.FindApparentIntersectPoint(unitPoint_, secondUnitPoint, unitPoint, endPoint, bool0: true, bool1: true);
        ArcParameter? result = null;
        if (apparentIntersectPoint.IsNaN)
        {
            return result;
        }
        double r = PointHelper.Distance(apparentIntersectPoint, p3);
        double sAngle = LineHelper.LineAngle(apparentIntersectPoint, p1);
        double eAngle = LineHelper.LineAngle(apparentIntersectPoint, p3);
        List<UnitPoint> list = [p1, p2, p3, apparentIntersectPoint, p1];
        List<UnitPoint> ienumerable_ = list;
        if (ShapeHelper.GetDirection(ienumerable_) == CommonEnums.EArc3PDirection.kCW)
        {
            sAngle = LineHelper.LineAngle(apparentIntersectPoint, p3);
            eAngle = LineHelper.LineAngle(apparentIntersectPoint, p1);
        }
        return new ArcParameter(apparentIntersectPoint, r, sAngle, eAngle);
    }

    private static bool Smethod6(UnitPoint firstUnitPoint, UnitPoint secondUnitPoint)
    {
        double num = 0.45;
        double num2 = LineHelper.LineAngle(firstUnitPoint, secondUnitPoint) % 90.0;
        double num3 = Math.Abs((90.0 - num2) % 90.0);
        return num3 <= num;
    }

    private static ArcParameter? GetValidArcParamFromThreePoints(UnitPoint p1, UnitPoint p2, UnitPoint p3, bool checkStraightLine)
    {
        double num = PointHelper.Distance(p1, p2);
        double distance = PointHelper.Distance(p3, p2);
        if (Math.Abs(num - distance) > Math.Min(num, distance))
        {
            return null;
        }
        if ((checkStraightLine && Smethod6(p1, p2)) || Smethod6(p2, p3))
        {
            return null;
        }
        double num3 = 0.1555;
        double val = PointHelper.Distance(p1, p2);
        double val2 = PointHelper.Distance(p3, p2);
        double num4 = Math.Min(val, val2);
        if (num4 <= num3)
        {
            num3 = num4 / 2.0;
        }
        ArcParameter? arcParameter = CreateArcParamFromThreePoints(p1, p2, p3);
        if (arcParameter == null)
        {
            return arcParameter;
        }
        UnitPoint arcCenter = arcParameter.ArcCenter;
        UnitPoint centerPoint = arcParameter.CenterPoint;
        double radius = arcParameter.Radius;
        UnitPoint unitPoint_ = LineHelper.FindApparentIntersectPoint(centerPoint, arcCenter, p2, p3, bool0: true, bool1: true);
        if (PointHelper.Distance(unitPoint_, centerPoint).Round(3) > radius.Round(3))
        {
            unitPoint_ = LineHelper.FindApparentIntersectPoint(centerPoint, arcCenter, p1, p2, bool0: true, bool1: true);
        }
        return !(Math.Abs(arcParameter.SweepAngle.Round() % 360.0) >= 90.0) && !PointHelper.Distance(unitPoint_, arcCenter).GreaterThanInP4(num3)
            ? arcParameter
            : null;
    }

    private static ArcParameter? GetValidArcParamFromPreviousPoints(UnitPoint p1, UnitPoint p2, UnitPoint p3)
    {
        ArcParameter? validArcParamFromThreePoints = GetValidArcParamFromThreePoints(p1, p2, p3, checkStraightLine: false);
        if (validArcParamFromThreePoints != null && ArcHelper.IsPointOnArc(validArcParamFromThreePoints, p2))
        {
            List<UnitPoint> list = [p1, p2, p3, validArcParamFromThreePoints.CenterPoint, p1];
            List<UnitPoint> ienumerable_ = list;
            if (ShapeHelper.GetDirection(ienumerable_) == CommonEnums.EArc3PDirection.kCW)
            {
                validArcParamFromThreePoints.EndPoint = p2;
            }
            else
            {
                validArcParamFromThreePoints.StartPoint = p2;
            }
            if (!Smethod6(validArcParamFromThreePoints.StartPoint, validArcParamFromThreePoints.EndPoint))
            {
                return validArcParamFromThreePoints;
            }
        }
        return null;
    }
}
