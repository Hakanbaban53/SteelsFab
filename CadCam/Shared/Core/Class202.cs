using System;
using System.Collections.Generic;
using System.Linq;
using SteelsCAM.CadCam;
using SteelsCAM.CadCam.ShapeHelpers;

internal class Class202
{
    internal static List<IDrawObject> smethod_0(List<IDrawObject> list_0)
    {
        List<IDrawObject> list = new();
        List<UnitPoint> list2 = new();
        List<IDrawObject> list3 = new();
        foreach (IDrawObject item in list_0)
        {
            if (item.ObjectType != CommonEnums.eShape.PolyLine && item.ObjectType != CommonEnums.eShape.Spline && item.ObjectType != CommonEnums.eShape.Ellipse)
            {
                list2.AddRange(item.GetPolylinePoints(isAllPoints: false));
            }
            else
            {
                list3.Add(item);
            }
        }
        list.AddRange(smethod_1(list2));
        foreach (IDrawObject item2 in list3)
        {
            list2 = item2.GetPolylinePoints(isAllPoints: false).ToList();
            list.AddRange(smethod_1(list2));
        }
        return list;
    }

    internal static List<IDrawObject> smethod_1(List<UnitPoint> list_0)
    {
        List<IDrawObject> list = smethod_4(list_0);
        if (list.IsNullOrEmpty())
        {
            return list;
        }
        return smethod_5(list);
    }

    internal static List<IDrawObject> smethod_2(bool bool_0, List<UnitPoint> list_0)
    {
        List<IDrawObject> list = smethod_4(list_0);
        if (list.IsNullOrEmpty())
        {
            return list;
        }
        if (!bool_0)
        {
            return list;
        }
        return smethod_5(list);
    }

    internal static List<IDrawObject> smethod_3(List<IDrawObject> list_0)
    {
        return smethod_5(list_0);
    }

    private static List<IDrawObject> smethod_4(List<UnitPoint> list_0)
    {
        List<IDrawObject> list = new();
        if (list_0.Count < 2)
        {
            return list;
        }
        int num;
        for (num = 0; num < list_0.Count - 1; num++)
        {
            int i = num + 1;
            UnitPoint unitPoint = list_0[num];
            UnitPoint unitPoint2 = list_0[i];
            while (i < list_0.Count - 1 && unitPoint.EqualsInPrecision4(unitPoint2))
            {
                i++;
                unitPoint2 = list_0[i];
            }
            int num2 = i + 1;
            UnitPoint empty;
            if (num2 < list_0.Count)
            {
                empty = list_0[num2];
                while (num2 < list_0.Count && unitPoint2.EqualsInPrecision4(empty))
                {
                    num2++;
                    if (num2 == list_0.Count)
                    {
                        break;
                    }
                    empty = list_0[num2];
                }
                ArcParameter validArcParamFromThreePoints = GetValidArcParamFromThreePoints(unitPoint, unitPoint2, empty, checkStraightLine: true);
                if (validArcParamFromThreePoints != null)
                {
                    IDrawObject item = ShapeFactory.CreateShape(CommonEnums.eShape.Arc, validArcParamFromThreePoints);
                    list.Add(item);
                    num = num2 - 1;
                }
                else
                {
                    int index = (num > 0) ? (num - 1) : 0;
                    UnitPoint unitPoint3 = list_0[index];
                    empty = unitPoint2;
                    unitPoint2 = unitPoint;
                    unitPoint = unitPoint3;
                    validArcParamFromThreePoints = GetValidArcParamFromPreviousPoints(unitPoint, unitPoint2, empty);
                    if (validArcParamFromThreePoints != null)
                    {
                        IDrawObject item2 = ShapeFactory.CreateShape(CommonEnums.eShape.Arc, validArcParamFromThreePoints);
                        list.Add(item2);
                        num = i - 1;
                    }
                    else
                    {
                        list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(unitPoint2, empty)));
                        if (num2 == list_0.Count - 1)
                        {
                            for (; i < num2; i++)
                            {
                                list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(list_0[i], list_0[i + 1])));
                            }
                        }
                        num = i - 1;
                    }
                }
            }
            else
            {
                num2 = list_0.Count - 1;
                i = num--;
                if (num < 0)
                {
                    num = 0;
                }
                unitPoint = list_0[num];
                unitPoint2 = list_0[i];
                empty = list_0[num2];
                ArcParameter validArcParamFromPreviousPoints = GetValidArcParamFromPreviousPoints(unitPoint, unitPoint2, empty);
                if (validArcParamFromPreviousPoints != null)
                {
                    IDrawObject item3 = ShapeFactory.CreateShape(CommonEnums.eShape.Arc, validArcParamFromPreviousPoints);
                    list.Add(item3);
                }
                else
                {
                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(unitPoint2, empty)));
                }
                num = num2 - 1;
            }
        }
        return list;
    }

    private static List<IDrawObject> smethod_5(List<IDrawObject> list_0)
    {
        List<IDrawObject> list = new();
        IDrawObject drawObject = null;
        foreach (IDrawObject item in list_0)
        {
            if (drawObject == null)
            {
                drawObject = item;
                list.Add(item);
            }
            else if (item.ObjectType == CommonEnums.eShape.Line)
            {
                if (drawObject.ObjectType != CommonEnums.eShape.Line && drawObject.ObjectType != CommonEnums.eShape.PolyLine)
                {
                    drawObject = item;
                    list.Add(item);
                    continue;
                }
                PolyLineTool polyLine = drawObject.GetPolyLine();
                PolyLineTool polyLine2 = item.GetPolyLine();
                polyLine.IsSelected = false;
                polyLine.PolyLineParam.PolylinePoints.AddRange(polyLine2.PolyLineParam.PolylinePoints.Skip(1).ToList());
                drawObject = polyLine;
                list[list.Count - 1] = drawObject;
            }
            else if (item.ObjectType == CommonEnums.eShape.Arc && drawObject.ObjectType == CommonEnums.eShape.Arc)
            {
                ArcParameter arcParam = (item as ArcTool).ArcParam;
                ArcParameter arcParam2 = (drawObject as ArcTool).ArcParam;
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

    internal static ArcParameter CreateArcParamFromThreePoints(UnitPoint p1, UnitPoint p2, UnitPoint p3)
    {
        UnitPoint unitPoint_ = LineHelper.LineMidpointWhole(p1, p2);
        double num = LineHelper.LineAngle(p1, p2);
        double double_ = ConversionHelper.DegressToRadians(num - 90.0);
        UnitPoint unitPoint_2 = HitUtil.LineEndpointFloating(unitPoint_, double_, 1.0, bool_0: false);
        UnitPoint unitPoint = LineHelper.LineMidpointWhole(p1, p3);
        double num2 = LineHelper.LineAngle(p1, p3);
        double double_2 = ConversionHelper.DegressToRadians(num2 - 90.0);
        UnitPoint unitPoint_3 = HitUtil.LineEndpointFloating(unitPoint, double_2, 1.0, bool_0: false);
        UnitPoint unitPoint2 = LineHelper.FindApparentIntersectPoint(unitPoint_, unitPoint_2, unitPoint, unitPoint_3, bool_0: true, bool_1: true);
        ArcParameter result = null;
        if (unitPoint2.IsNaN)
        {
            return result;
        }
        double r = PointHelper.Distance(unitPoint2, p3);
        double sAngle = LineHelper.LineAngle(unitPoint2, p1);
        double eAngle = LineHelper.LineAngle(unitPoint2, p3);
        List<UnitPoint> list = new();
        list.Add(p1);
        list.Add(p2);
        list.Add(p3);
        list.Add(unitPoint2);
        list.Add(p1);
        List<UnitPoint> ienumerable_ = list;
        if (ShapeHelper.GetDirection(ienumerable_) == CommonEnums.eArc3PDirection.kCW)
        {
            sAngle = LineHelper.LineAngle(unitPoint2, p3);
            eAngle = LineHelper.LineAngle(unitPoint2, p1);
        }
        return new ArcParameter(unitPoint2, r, sAngle, eAngle);
    }

    private static bool smethod_6(UnitPoint unitPoint_0, UnitPoint unitPoint_1)
    {
        double num = 0.45;
        double num2 = LineHelper.LineAngle(unitPoint_0, unitPoint_1) % 90.0;
        double num3 = Math.Abs((90.0 - num2) % 90.0);
        return num3 <= num;
    }

    private static ArcParameter GetValidArcParamFromThreePoints(UnitPoint p1, UnitPoint p2, UnitPoint p3, bool checkStraightLine)
    {
        double num = PointHelper.Distance(p1, p2);
        double num2 = PointHelper.Distance(p3, p2);
        if (Math.Abs(num - num2) > Math.Min(num, num2))
        {
            return null;
        }
        if ((checkStraightLine && smethod_6(p1, p2)) || smethod_6(p2, p3))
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
        ArcParameter arcParameter = CreateArcParamFromThreePoints(p1, p2, p3);
        if (arcParameter == null)
        {
            return arcParameter;
        }
        UnitPoint arcCenter = arcParameter.ArcCenter;
        UnitPoint centerPoint = arcParameter.CenterPoint;
        double radius = arcParameter.Radius;
        UnitPoint unitPoint_ = LineHelper.FindApparentIntersectPoint(centerPoint, arcCenter, p2, p3, bool_0: true, bool_1: true);
        if (PointHelper.Distance(unitPoint_, centerPoint).Round(3) > radius.Round(3))
        {
            unitPoint_ = LineHelper.FindApparentIntersectPoint(centerPoint, arcCenter, p1, p2, bool_0: true, bool_1: true);
        }
        if (!(Math.Abs(arcParameter.SweepAngle.Round() % 360.0) >= 90.0) && !PointHelper.Distance(unitPoint_, arcCenter).GreaterThanInP4(num3))
        {
            return arcParameter;
        }
        return null;
    }

    private static ArcParameter GetValidArcParamFromPreviousPoints(UnitPoint p1, UnitPoint p2, UnitPoint p3)
    {
        ArcParameter validArcParamFromThreePoints = GetValidArcParamFromThreePoints(p1, p2, p3, checkStraightLine: false);
        if (validArcParamFromThreePoints != null && ArcHelper.IsPointOnArc(validArcParamFromThreePoints, p2))
        {
            List<UnitPoint> list = new();
            list.Add(p1);
            list.Add(p2);
            list.Add(p3);
            list.Add(validArcParamFromThreePoints.CenterPoint);
            list.Add(p1);
            List<UnitPoint> ienumerable_ = list;
            if (ShapeHelper.GetDirection(ienumerable_) == CommonEnums.eArc3PDirection.kCW)
            {
                validArcParamFromThreePoints.EndPoint = p2;
            }
            else
            {
                validArcParamFromThreePoints.StartPoint = p2;
            }
            if (!smethod_6(validArcParamFromThreePoints.StartPoint, validArcParamFromThreePoints.EndPoint))
            {
                return validArcParamFromThreePoints;
            }
        }
        return null;
    }
}
