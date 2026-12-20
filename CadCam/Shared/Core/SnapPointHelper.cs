using System;
using System.Collections.Generic;
using System.Linq;
using SteelsCAM.CadCam.Command;
using SteelsCAM.CadCam.ShapeHelpers;
using SteelsCAM.CadCam.UndoRedo;
using SteelsCAM.CadCam.Canvases;

namespace SteelsCAM.CadCam
{
    public class SnapPointHelper
    {
        internal static bool smethod_0(UnitPoint unitPoint_0, UnitPoint unitPoint_1, double double_2 = 5.0)
        {
            UnitPoint browsableStartPoint = new(unitPoint_0.X - double_2 / 2.0, unitPoint_0.Y - double_2 / 2.0);
            RectangleTool rectangle = RectangleTool.GetRectangle(new RectangleParameter(browsableStartPoint, double_2, double_2));
            if (RectangleHelper.IsPointInsideRectangle(rectangle, unitPoint_1))
            {
                return true;
            }
            return false;
        }

        internal static UnitPoint smethod_2(ICanvas icanvas_0, IDrawObject idrawObject_0, IDrawObject idrawObject_1, UnitPoint unitPoint_0)
        {
            if (idrawObject_0 != null && idrawObject_0.ObjectType == CommonEnums.eShape.Line)
            {
                UnitPoint unitPoint = ShapeHelper.GetStartPoint(idrawObject_0);
                UnitPoint unitPoint2 = ShapeHelper.GetEndPoint(idrawObject_0);
                if (icanvas_0 is CommonCanvas wPFCommonCanvas)
                {
                    ICommand currentCommand = wPFCommonCanvas.GetCurrentCommand();
                    if (currentCommand != null && (currentCommand is EditNodeCommand || currentCommand is EditDrawingNodesCommand))
                    {
                        UnitPoint pointToEdit = UndoRedoHelper.GetPointToEdit(idrawObject_0.ShapeParam, idrawObject_0.PointToEdit);
                        if (pointToEdit != UnitPoint.Empty && pointToEdit != UnitPoint.Null && unitPoint.EqualsInPrecision4(pointToEdit))
                        {
                            UnitPoint unitPoint3 = unitPoint;
                            unitPoint = unitPoint2;
                            unitPoint2 = unitPoint3;
                        }
                    }
                }
                if (idrawObject_1.ObjectType == CommonEnums.eShape.Line)
                {
                    LineTool lineTool = idrawObject_1 as LineTool;
                    UnitPoint unitPoint4 = LineHelper.NearestPointOnLine(lineTool.LineParam.StartPoint, lineTool.LineParam.EndPoint, unitPoint, bool_0: false);
                    if (!lineTool.PointInObject(icanvas_0, unitPoint4))
                    {
                        return UnitPoint.Empty;
                    }
                    return unitPoint4;
                }
                if (idrawObject_1.ObjectType == CommonEnums.eShape.Arc)
                {
                    ArcTool arcTool = idrawObject_1 as ArcTool;
                    double double_ = LineHelper.LineAngle(arcTool.ArcParam.CenterPoint, unitPoint);
                    UnitPoint unitPoint5 = smethod_9(double_, arcTool.ArcParam.Radius, arcTool.ArcParam.CenterPoint, unitPoint2);
                    if (!arcTool.PointInObject(icanvas_0, unitPoint5))
                    {
                        return UnitPoint.Empty;
                    }
                    return unitPoint5;
                }
                if (idrawObject_1.ObjectType != CommonEnums.eShape.Arc2 && idrawObject_1.ObjectType != CommonEnums.eShape.Arc3)
                {
                    if (idrawObject_1.ObjectType == CommonEnums.eShape.Circle)
                    {
                        CircleTool circleTool = idrawObject_1 as CircleTool;
                        double double_2 = LineHelper.LineAngle(circleTool.CircleParam.CenterPoint, unitPoint);
                        return smethod_9(double_2, circleTool.CircleParam.Radius, circleTool.CircleParam.CenterPoint, unitPoint2);
                    }
                    if (idrawObject_1.ObjectType == CommonEnums.eShape.Polygon)
                    {
                        PolygonTool polygonTool = idrawObject_1 as PolygonTool;
                        List<UnitPoint> list_ = polygonTool.PolygonParam.Points.Take(polygonTool.PolygonParam.Points.Count() - 1).ToList();
                        return smethod_25(list_, unitPoint, unitPoint2, icanvas_0.CoOrdinateSys.GetHitWidth());
                    }
                    if (idrawObject_1.ObjectType == CommonEnums.eShape.Rectangle)
                    {
                        RectangleTool rectangleTool = idrawObject_1 as RectangleTool;
                        List<UnitPoint> list_2 = rectangleTool.GetPolylinePoints(isAllPoints: true).Distinct().ToList();
                        return smethod_25(list_2, unitPoint, unitPoint2, icanvas_0.CoOrdinateSys.GetHitWidth());
                    }
                    if (idrawObject_1.ObjectType == CommonEnums.eShape.PolyLine)
                    {
                        PolyLineTool polyLineTool = idrawObject_1 as PolyLineTool;
                        List<UnitPoint> list_3 = polyLineTool.GetPolylinePoints(isAllPoints: true).Distinct().ToList();
                        return smethod_25(list_3, unitPoint, unitPoint2, icanvas_0.CoOrdinateSys.GetHitWidth());
                    }
                    if (idrawObject_1.ObjectType == CommonEnums.eShape.Ellipse)
                    {
                        EllipseTool ellipseTool_ = idrawObject_1 as EllipseTool;
                        List<UnitPoint> perpendicularPoints = EllipseHelper.GetPerpendicularPoints(ellipseTool_, unitPoint);
                        return smethod_8(perpendicularPoints, unitPoint_0);
                    }
                    return UnitPoint.Empty;
                }
                Arc3Tool arc3Tool = idrawObject_1 as Arc3Tool;
                double double_3 = LineHelper.LineAngle(arc3Tool.Arc3Param.CenterPoint, unitPoint);
                UnitPoint unitPoint6 = smethod_9(double_3, arc3Tool.Arc3Param.Radius, arc3Tool.Arc3Param.CenterPoint, unitPoint2);
                if (!arc3Tool.PointInObject(icanvas_0, unitPoint6))
                {
                    return UnitPoint.Empty;
                }
                return unitPoint6;
            }
            return UnitPoint.Empty;
        }

        internal static UnitPoint smethod_3(ICanvas icanvas_0, IDrawObject idrawObject_0, IDrawObject idrawObject_1, UnitPoint unitPoint_0)
        {
            if (idrawObject_0 != null && idrawObject_0.ObjectType == CommonEnums.eShape.Line)
            {
                UnitPoint unitPoint = ShapeHelper.GetStartPoint(idrawObject_0);
                if (icanvas_0 is CommonCanvas wPFCommonCanvas)
                {
                    ICommand currentCommand = wPFCommonCanvas.GetCurrentCommand();
                    if (currentCommand != null && (currentCommand is EditNodeCommand || currentCommand is EditDrawingNodesCommand))
                    {
                        UnitPoint pointToEdit = UndoRedoHelper.GetPointToEdit(idrawObject_0.ShapeParam, idrawObject_0.PointToEdit);
                        if (pointToEdit != UnitPoint.Empty && pointToEdit != UnitPoint.Null && unitPoint.EqualsInPrecision4(pointToEdit))
                        {
                            unitPoint = ShapeHelper.GetEndPoint(idrawObject_0);
                        }
                    }
                }
                if (idrawObject_1.ObjectType == CommonEnums.eShape.Arc)
                {
                    ArcTool arcTool = idrawObject_1 as ArcTool;
                    UnitPoint unitPoint2 = HitUtil.TangentPointOnCircle(arcTool.ArcParam.CenterPoint, arcTool.ArcParam.Radius, unitPoint, bool_0: false);
                    UnitPoint unitPoint3 = HitUtil.TangentPointOnCircle(arcTool.ArcParam.CenterPoint, arcTool.ArcParam.Radius, unitPoint, bool_0: true);
                    if (PointHelper.Distance(unitPoint_0, unitPoint2).LessOrEqualsInPrecision4(PointHelper.Distance(unitPoint_0, unitPoint3)))
                    {
                        return unitPoint2;
                    }
                    return unitPoint3;
                }
                if (idrawObject_1.ObjectType != CommonEnums.eShape.Arc2 && idrawObject_1.ObjectType != CommonEnums.eShape.Arc3)
                {
                    if (idrawObject_1.ObjectType == CommonEnums.eShape.Circle)
                    {
                        CircleTool circleTool = idrawObject_1 as CircleTool;
                        UnitPoint unitPoint4 = HitUtil.TangentPointOnCircle(circleTool.CircleParam.CenterPoint, circleTool.CircleParam.Radius, unitPoint, bool_0: false);
                        UnitPoint unitPoint5 = HitUtil.TangentPointOnCircle(circleTool.CircleParam.CenterPoint, circleTool.CircleParam.Radius, unitPoint, bool_0: true);
                        if (PointHelper.Distance(unitPoint_0, unitPoint4).LessOrEqualsInPrecision4(PointHelper.Distance(unitPoint_0, unitPoint5)))
                        {
                            return unitPoint4;
                        }
                        return unitPoint5;
                    }
                    if (idrawObject_1.ObjectType == CommonEnums.eShape.Ellipse)
                    {
                        EllipseTool ellipseTool_ = idrawObject_1 as EllipseTool;
                        List<UnitPoint> tangentPoints = EllipseHelper.GetTangentPoints(ellipseTool_, unitPoint);
                        return smethod_8(tangentPoints, unitPoint_0);
                    }
                    return UnitPoint.Empty;
                }
                Arc3Tool arc3Tool = idrawObject_1 as Arc3Tool;
                UnitPoint unitPoint6 = HitUtil.TangentPointOnCircle(arc3Tool.Arc3Param.CenterPoint, arc3Tool.Arc3Param.Radius, unitPoint, bool_0: false);
                UnitPoint unitPoint7 = HitUtil.TangentPointOnCircle(arc3Tool.Arc3Param.CenterPoint, arc3Tool.Arc3Param.Radius, unitPoint, bool_0: true);
                if (PointHelper.Distance(unitPoint_0, unitPoint6).LessOrEqualsInPrecision4(PointHelper.Distance(unitPoint_0, unitPoint7)))
                {
                    return unitPoint6;
                }
                return unitPoint7;
            }
            return UnitPoint.Empty;
        }

        internal static UnitPoint smethod_4(ICanvas icanvas_0, IDrawObject idrawObject_0, IDrawObject idrawObject_1)
        {
            if (idrawObject_0 == null)
            {
                return UnitPoint.Empty;
            }
            ShapeHelper.GetStartPoint(idrawObject_0);
            UnitPoint endPoint = ShapeHelper.GetEndPoint(idrawObject_0);
            if (idrawObject_1.ObjectType == CommonEnums.eShape.Line)
            {
                LineTool lineTool = idrawObject_1 as LineTool;
                UnitPoint unitPoint = LineHelper.NearestPointOnLine(lineTool.LineParam.StartPoint, lineTool.LineParam.EndPoint, endPoint, bool_0: false);
                if (!lineTool.PointInObject(icanvas_0, unitPoint))
                {
                    return UnitPoint.Empty;
                }
                return unitPoint;
            }
            if (idrawObject_1.ObjectType == CommonEnums.eShape.Arc)
            {
                ArcTool arcTool = idrawObject_1 as ArcTool;
                double double_ = LineHelper.LineAngle(arcTool.ArcParam.CenterPoint, endPoint);
                UnitPoint unitPoint2 = smethod_9(double_, arcTool.ArcParam.Radius, arcTool.ArcParam.CenterPoint, endPoint);
                if (!arcTool.PointInObject(icanvas_0, unitPoint2))
                {
                    return UnitPoint.Empty;
                }
                return unitPoint2;
            }
            if (idrawObject_1.ObjectType != CommonEnums.eShape.Arc2 && idrawObject_1.ObjectType != CommonEnums.eShape.Arc3)
            {
                if (idrawObject_1.ObjectType == CommonEnums.eShape.Circle)
                {
                    CircleTool circleTool = idrawObject_1 as CircleTool;
                    double double_2 = LineHelper.LineAngle(circleTool.CircleParam.CenterPoint, endPoint);
                    return smethod_9(double_2, circleTool.CircleParam.Radius, circleTool.CircleParam.CenterPoint, endPoint);
                }
                if (idrawObject_1.ObjectType == CommonEnums.eShape.Polygon)
                {
                    PolygonTool polygonTool = idrawObject_1 as PolygonTool;
                    List<UnitPoint> list_ = polygonTool.PolygonParam.Points.Take(polygonTool.PolygonParam.Points.Count() - 1).ToList();
                    return smethod_25(list_, endPoint, endPoint, icanvas_0.CoOrdinateSys.GetHitWidth());
                }
                if (idrawObject_1.ObjectType == CommonEnums.eShape.Rectangle)
                {
                    RectangleTool rectangleTool = idrawObject_1 as RectangleTool;
                    List<UnitPoint> list_2 = rectangleTool.GetPolylinePoints(isAllPoints: true).Distinct().ToList();
                    return smethod_25(list_2, endPoint, endPoint, icanvas_0.CoOrdinateSys.GetHitWidth());
                }
                if (idrawObject_1.ObjectType == CommonEnums.eShape.PolyLine)
                {
                    PolyLineTool polyLineTool = idrawObject_1 as PolyLineTool;
                    List<UnitPoint> list_3 = polyLineTool.GetPolylinePoints(isAllPoints: true).Distinct().ToList();
                    return smethod_25(list_3, endPoint, endPoint, icanvas_0.CoOrdinateSys.GetHitWidth());
                }
                if (idrawObject_1.ObjectType == CommonEnums.eShape.Ellipse)
                {
                    EllipseTool ellipseTool = idrawObject_1 as EllipseTool;
                    double num = LineHelper.LineAngle(ellipseTool.EllipseParam.CenterPoint, endPoint);
                    return EllipseHelper.GetPointOnEllipse(ellipseTool, num);
                }
                return UnitPoint.Empty;
            }
            Arc3Tool arc3Tool = idrawObject_1 as Arc3Tool;
            double double_3 = LineHelper.LineAngle(arc3Tool.Arc3Param.CenterPoint, endPoint);
            UnitPoint unitPoint3 = smethod_9(double_3, arc3Tool.Arc3Param.Radius, arc3Tool.Arc3Param.CenterPoint, endPoint);
            if (!arc3Tool.PointInObject(icanvas_0, unitPoint3))
            {
                return UnitPoint.Empty;
            }
            return unitPoint3;
        }

        internal static UnitPoint smethod_5(ICanvas icanvas_0, IDrawObject idrawObject_0, IEnumerable<IDrawObject> ienumerable_0, UnitPoint unitPoint_0, double double_2)
        {
            if (idrawObject_0 != null && !ienumerable_0.IsNullOrEmpty())
            {
                List<UnitPoint> list = new();
                idrawObject_0.GetBoundingRect();
                foreach (IDrawObject item in ienumerable_0)
                {
                    item.GetBoundingRect();
                    if (idrawObject_0.ObjectType == CommonEnums.eShape.Line && item.ObjectType == CommonEnums.eShape.Line)
                    {
                        UnitPoint unitPoint = smethod_26(idrawObject_0 as LineTool, item as LineTool);
                        if (!(unitPoint == UnitPoint.Empty) && idrawObject_0.PointInObject(icanvas_0, unitPoint))
                        {
                            list.Add(unitPoint);
                        }
                    }
                    else if (idrawObject_0.ObjectType == CommonEnums.eShape.Line && item.ObjectType == CommonEnums.eShape.Arc)
                    {
                        List<UnitPoint> list_ = smethod_27(idrawObject_0 as LineTool, item as ArcTool);
                        list_ = smethod_42(icanvas_0, idrawObject_0, list_);
                        list_ = smethod_42(icanvas_0, item, list_);
                        if (list_ != null && list_.Count != 0)
                        {
                            list.AddRange(list_);
                        }
                    }
                    else if (idrawObject_0.ObjectType == CommonEnums.eShape.Line && (item.ObjectType == CommonEnums.eShape.Arc2 || item.ObjectType == CommonEnums.eShape.Arc3))
                    {
                        List<UnitPoint> list_2 = smethod_28(idrawObject_0 as LineTool, item as Arc3Tool);
                        list_2 = smethod_42(icanvas_0, idrawObject_0, list_2);
                        list_2 = smethod_42(icanvas_0, item, list_2);
                        if (list_2 != null && list_2.Count != 0)
                        {
                            list.AddRange(list_2);
                        }
                    }
                    else if (idrawObject_0.ObjectType == CommonEnums.eShape.Line && item.ObjectType == CommonEnums.eShape.Circle)
                    {
                        List<UnitPoint> list_3 = smethod_29(idrawObject_0 as LineTool, item as CircleTool);
                        list_3 = smethod_42(icanvas_0, idrawObject_0, list_3);
                        if (list_3 != null && list_3.Count != 0)
                        {
                            list.AddRange(list_3);
                        }
                    }
                    else if (idrawObject_0.ObjectType == CommonEnums.eShape.Line && (item.ObjectType == CommonEnums.eShape.Rectangle || item.ObjectType == CommonEnums.eShape.Polygon || item.ObjectType == CommonEnums.eShape.PolyLine))
                    {
                        List<UnitPoint> list_4 = smethod_30(idrawObject_0 as LineTool, item.GetPolyLine());
                        list_4 = smethod_42(icanvas_0, idrawObject_0, list_4);
                        if (list_4 != null && list_4.Count != 0)
                        {
                            list.AddRange(list_4);
                        }
                    }
                    else if (idrawObject_0.ObjectType == CommonEnums.eShape.Line && item.ObjectType == CommonEnums.eShape.Ellipse)
                    {
                        List<UnitPoint> intersectionPoint = EllipseHelper.GetIntersectionPoint(item as EllipseTool, idrawObject_0, bool_0: false, bool_1: true);
                        if (intersectionPoint != null && intersectionPoint.Count != 0)
                        {
                            list.AddRange(intersectionPoint);
                        }
                    }
                    else if (idrawObject_0.ObjectType == CommonEnums.eShape.Line && item.ObjectType == CommonEnums.eShape.Spline)
                    {
                        List<UnitPoint> list2 = IntersectionHelper.smethod_11(idrawObject_0 as LineTool, item as SplineTool);
                        if (list2 != null && list2.Count != 0)
                        {
                            list.AddRange(list2);
                        }
                    }
                    else if (idrawObject_0.ObjectType == CommonEnums.eShape.Arc && item.ObjectType == CommonEnums.eShape.Arc)
                    {
                        List<UnitPoint> list_5 = smethod_31(idrawObject_0 as ArcTool, item as ArcTool);
                        list_5 = smethod_42(icanvas_0, idrawObject_0, list_5);
                        list_5 = smethod_42(icanvas_0, item, list_5);
                        if (list_5 != null && list_5.Count != 0)
                        {
                            list.AddRange(list_5);
                        }
                    }
                    else if (idrawObject_0.ObjectType == CommonEnums.eShape.Arc && item.ObjectType == CommonEnums.eShape.Line)
                    {
                        List<UnitPoint> list_6 = smethod_27(item as LineTool, idrawObject_0 as ArcTool);
                        list_6 = smethod_42(icanvas_0, idrawObject_0, list_6);
                        list_6 = smethod_42(icanvas_0, item, list_6);
                        if (list_6 != null && list_6.Count != 0)
                        {
                            list.AddRange(list_6);
                        }
                    }
                    else if (idrawObject_0.ObjectType == CommonEnums.eShape.Arc && (item.ObjectType == CommonEnums.eShape.Arc2 || item.ObjectType == CommonEnums.eShape.Arc3))
                    {
                        List<UnitPoint> list_7 = smethod_32(idrawObject_0 as ArcTool, item as Arc3Tool);
                        list_7 = smethod_42(icanvas_0, idrawObject_0, list_7);
                        list_7 = smethod_42(icanvas_0, item, list_7);
                        if (list_7 != null && list_7.Count != 0)
                        {
                            list.AddRange(list_7);
                        }
                    }
                    else if (idrawObject_0.ObjectType == CommonEnums.eShape.Arc && item.ObjectType == CommonEnums.eShape.Circle)
                    {
                        List<UnitPoint> list_8 = smethod_34(idrawObject_0 as ArcTool, item as CircleTool);
                        list_8 = smethod_42(icanvas_0, idrawObject_0, list_8);
                        list_8 = smethod_42(icanvas_0, item, list_8);
                        if (list_8 != null && list_8.Count != 0)
                        {
                            list.AddRange(list_8);
                        }
                    }
                    else if (idrawObject_0.ObjectType == CommonEnums.eShape.Arc && (item.ObjectType == CommonEnums.eShape.Rectangle || item.ObjectType == CommonEnums.eShape.Polygon || item.ObjectType == CommonEnums.eShape.PolyLine))
                    {
                        List<UnitPoint> list_9 = smethod_36(idrawObject_0 as ArcTool, item.GetPolyLine());
                        list_9 = smethod_42(icanvas_0, idrawObject_0, list_9);
                        list_9 = smethod_42(icanvas_0, item, list_9);
                        if (list_9 != null && list_9.Count != 0)
                        {
                            list.AddRange(list_9);
                        }
                    }
                    else if (idrawObject_0.ObjectType == CommonEnums.eShape.Arc && item.ObjectType == CommonEnums.eShape.Ellipse)
                    {
                        List<UnitPoint> intersectionPoint2 = EllipseHelper.GetIntersectionPoint(item as EllipseTool, idrawObject_0, bool_0: true, bool_1: true);
                        if (intersectionPoint2 != null && intersectionPoint2.Count != 0)
                        {
                            list.AddRange(intersectionPoint2);
                        }
                    }
                    else if ((idrawObject_0.ObjectType != CommonEnums.eShape.Arc2 && idrawObject_0.ObjectType != CommonEnums.eShape.Arc3) || (item.ObjectType != CommonEnums.eShape.Arc2 && item.ObjectType != CommonEnums.eShape.Arc3))
                    {
                        if ((idrawObject_0.ObjectType == CommonEnums.eShape.Arc2 || idrawObject_0.ObjectType == CommonEnums.eShape.Arc3) && item.ObjectType == CommonEnums.eShape.Line)
                        {
                            List<UnitPoint> list_10 = smethod_28(item as LineTool, idrawObject_0 as Arc3Tool);
                            list_10 = smethod_42(icanvas_0, idrawObject_0, list_10);
                            list_10 = smethod_42(icanvas_0, item, list_10);
                            if (list_10 != null && list_10.Count != 0)
                            {
                                list.AddRange(list_10);
                            }
                        }
                        else if ((idrawObject_0.ObjectType == CommonEnums.eShape.Arc2 || idrawObject_0.ObjectType == CommonEnums.eShape.Arc3) && item.ObjectType == CommonEnums.eShape.Arc)
                        {
                            List<UnitPoint> list_11 = smethod_32(item as ArcTool, idrawObject_0 as Arc3Tool);
                            list_11 = smethod_42(icanvas_0, idrawObject_0, list_11);
                            list_11 = smethod_42(icanvas_0, item, list_11);
                            if (list_11 != null && list_11.Count != 0)
                            {
                                list.AddRange(list_11);
                            }
                        }
                        else if ((idrawObject_0.ObjectType == CommonEnums.eShape.Arc2 || idrawObject_0.ObjectType == CommonEnums.eShape.Arc3) && item.ObjectType == CommonEnums.eShape.Circle)
                        {
                            List<UnitPoint> list_12 = smethod_35(idrawObject_0 as Arc3Tool, item as CircleTool);
                            list_12 = smethod_42(icanvas_0, idrawObject_0, list_12);
                            list_12 = smethod_42(icanvas_0, item, list_12);
                            if (list_12 != null && list_12.Count != 0)
                            {
                                list.AddRange(list_12);
                            }
                        }
                        else if ((idrawObject_0.ObjectType != CommonEnums.eShape.Arc2 && idrawObject_0.ObjectType != CommonEnums.eShape.Arc3) || (item.ObjectType != CommonEnums.eShape.Rectangle && item.ObjectType != CommonEnums.eShape.Polygon && item.ObjectType != CommonEnums.eShape.PolyLine))
                        {
                            if ((idrawObject_0.ObjectType == CommonEnums.eShape.Arc2 || idrawObject_0.ObjectType == CommonEnums.eShape.Arc3) && item.ObjectType == CommonEnums.eShape.Ellipse)
                            {
                                List<UnitPoint> intersectionPoint3 = EllipseHelper.GetIntersectionPoint(item as EllipseTool, idrawObject_0, bool_0: true, bool_1: true);
                                if (intersectionPoint3 != null && intersectionPoint3.Count != 0)
                                {
                                    list.AddRange(intersectionPoint3);
                                }
                            }
                            else if (idrawObject_0.ObjectType == CommonEnums.eShape.Circle && item.ObjectType == CommonEnums.eShape.Circle)
                            {
                                List<UnitPoint> list3 = smethod_40(idrawObject_0 as CircleTool, item as CircleTool);
                                if (list3 != null && list3.Count != 0)
                                {
                                    list.AddRange(list3);
                                }
                            }
                            else if (idrawObject_0.ObjectType == CommonEnums.eShape.Circle && item.ObjectType == CommonEnums.eShape.Line)
                            {
                                List<UnitPoint> list_13 = smethod_29(item as LineTool, idrawObject_0 as CircleTool);
                                list_13 = smethod_42(icanvas_0, idrawObject_0, list_13);
                                if (list_13 != null && list_13.Count != 0)
                                {
                                    list.AddRange(list_13);
                                }
                            }
                            else if (idrawObject_0.ObjectType == CommonEnums.eShape.Circle && item.ObjectType == CommonEnums.eShape.Arc)
                            {
                                List<UnitPoint> list_14 = smethod_34(item as ArcTool, idrawObject_0 as CircleTool);
                                list_14 = smethod_42(icanvas_0, idrawObject_0, list_14);
                                list_14 = smethod_42(icanvas_0, item, list_14);
                                if (list_14 != null && list_14.Count != 0)
                                {
                                    list.AddRange(list_14);
                                }
                            }
                            else if (idrawObject_0.ObjectType == CommonEnums.eShape.Circle && (item.ObjectType == CommonEnums.eShape.Arc2 || item.ObjectType == CommonEnums.eShape.Arc3))
                            {
                                List<UnitPoint> list_15 = smethod_35(item as Arc3Tool, idrawObject_0 as CircleTool);
                                list_15 = smethod_42(icanvas_0, idrawObject_0, list_15);
                                list_15 = smethod_42(icanvas_0, item, list_15);
                                if (list_15 != null && list_15.Count != 0)
                                {
                                    list.AddRange(list_15);
                                }
                            }
                            else if (idrawObject_0.ObjectType == CommonEnums.eShape.Circle && (item.ObjectType == CommonEnums.eShape.Rectangle || item.ObjectType == CommonEnums.eShape.Polygon || item.ObjectType == CommonEnums.eShape.PolyLine))
                            {
                                List<UnitPoint> list_16 = smethod_38(idrawObject_0 as CircleTool, item.GetPolyLine());
                                list_16 = smethod_42(icanvas_0, idrawObject_0, list_16);
                                if (list_16 != null && list_16.Count != 0)
                                {
                                    list.AddRange(list_16);
                                }
                            }
                            else if (idrawObject_0.ObjectType == CommonEnums.eShape.Circle && item.ObjectType == CommonEnums.eShape.Ellipse)
                            {
                                List<UnitPoint> intersectionPoint4 = EllipseHelper.GetIntersectionPoint(item as EllipseTool, idrawObject_0, bool_0: false, bool_1: true);
                                if (intersectionPoint4 != null && intersectionPoint4.Count != 0)
                                {
                                    list.AddRange(intersectionPoint4);
                                }
                            }
                            else if ((idrawObject_0.ObjectType != CommonEnums.eShape.Rectangle && idrawObject_0.ObjectType != CommonEnums.eShape.Polygon && idrawObject_0.ObjectType != CommonEnums.eShape.PolyLine) || (item.ObjectType != CommonEnums.eShape.Rectangle && item.ObjectType != CommonEnums.eShape.Polygon && item.ObjectType != CommonEnums.eShape.PolyLine))
                            {
                                if ((idrawObject_0.ObjectType == CommonEnums.eShape.Rectangle || idrawObject_0.ObjectType == CommonEnums.eShape.Polygon || idrawObject_0.ObjectType == CommonEnums.eShape.PolyLine) && item.ObjectType == CommonEnums.eShape.Line)
                                {
                                    List<UnitPoint> list_17 = smethod_30(item as LineTool, idrawObject_0.GetPolyLine());
                                    list_17 = smethod_42(icanvas_0, idrawObject_0, list_17);
                                    if (list_17 != null && list_17.Count != 0)
                                    {
                                        list.AddRange(list_17);
                                    }
                                }
                                else if ((idrawObject_0.ObjectType == CommonEnums.eShape.Rectangle || idrawObject_0.ObjectType == CommonEnums.eShape.Polygon || idrawObject_0.ObjectType == CommonEnums.eShape.PolyLine) && item.ObjectType == CommonEnums.eShape.Arc)
                                {
                                    List<UnitPoint> list_18 = smethod_36(item as ArcTool, idrawObject_0.GetPolyLine());
                                    list_18 = smethod_42(icanvas_0, idrawObject_0, list_18);
                                    list_18 = smethod_42(icanvas_0, item, list_18);
                                    if (list_18 != null && list_18.Count != 0)
                                    {
                                        list.AddRange(list_18);
                                    }
                                }
                                else if ((idrawObject_0.ObjectType != CommonEnums.eShape.Rectangle && idrawObject_0.ObjectType != CommonEnums.eShape.Polygon && idrawObject_0.ObjectType != CommonEnums.eShape.PolyLine) || (item.ObjectType != CommonEnums.eShape.Arc2 && item.ObjectType != CommonEnums.eShape.Arc3))
                                {
                                    if ((idrawObject_0.ObjectType == CommonEnums.eShape.Rectangle || idrawObject_0.ObjectType == CommonEnums.eShape.Polygon || idrawObject_0.ObjectType == CommonEnums.eShape.PolyLine) && item.ObjectType == CommonEnums.eShape.Circle)
                                    {
                                        List<UnitPoint> list_19 = smethod_38(item as CircleTool, idrawObject_0.GetPolyLine());
                                        list_19 = smethod_42(icanvas_0, idrawObject_0, list_19);
                                        if (list_19 != null && list_19.Count != 0)
                                        {
                                            list.AddRange(list_19);
                                        }
                                    }
                                    else if ((idrawObject_0.ObjectType == CommonEnums.eShape.Rectangle || idrawObject_0.ObjectType == CommonEnums.eShape.Polygon || idrawObject_0.ObjectType == CommonEnums.eShape.PolyLine) && item.ObjectType == CommonEnums.eShape.Ellipse)
                                    {
                                        List<UnitPoint> list4 = smethod_39(item as EllipseTool, idrawObject_0.GetPolyLine(), bool_0: false, bool_1: true);
                                        if (list4 != null && list4.Count != 0)
                                        {
                                            list.AddRange(list4);
                                        }
                                    }
                                    else if (idrawObject_0.ObjectType == CommonEnums.eShape.Ellipse && item.ObjectType == CommonEnums.eShape.Ellipse)
                                    {
                                        List<UnitPoint> intersectionPoint5 = EllipseHelper.GetIntersectionPoint(idrawObject_0 as EllipseTool, item, bool_0: true, bool_1: true);
                                        if (intersectionPoint5 != null && intersectionPoint5.Count != 0)
                                        {
                                            list.AddRange(intersectionPoint5);
                                        }
                                    }
                                    else if (idrawObject_0.ObjectType == CommonEnums.eShape.Ellipse && item.ObjectType == CommonEnums.eShape.Line)
                                    {
                                        List<UnitPoint> intersectionPoint6 = EllipseHelper.GetIntersectionPoint(idrawObject_0 as EllipseTool, item, bool_0: true, bool_1: false);
                                        if (intersectionPoint6 != null && intersectionPoint6.Count != 0)
                                        {
                                            list.AddRange(intersectionPoint6);
                                        }
                                    }
                                    else if (idrawObject_0.ObjectType == CommonEnums.eShape.Ellipse && (item.ObjectType == CommonEnums.eShape.Arc || item.ObjectType == CommonEnums.eShape.Arc2 || item.ObjectType == CommonEnums.eShape.Arc3))
                                    {
                                        List<UnitPoint> intersectionPoint7 = EllipseHelper.GetIntersectionPoint(idrawObject_0 as EllipseTool, item, bool_0: true, bool_1: true);
                                        if (intersectionPoint7 != null && intersectionPoint7.Count != 0)
                                        {
                                            list.AddRange(intersectionPoint7);
                                        }
                                    }
                                    else if (idrawObject_0.ObjectType == CommonEnums.eShape.Ellipse && item.ObjectType == CommonEnums.eShape.Circle)
                                    {
                                        List<UnitPoint> intersectionPoint8 = EllipseHelper.GetIntersectionPoint(idrawObject_0 as EllipseTool, item, bool_0: true, bool_1: false);
                                        if (intersectionPoint8 != null && intersectionPoint8.Count != 0)
                                        {
                                            list.AddRange(intersectionPoint8);
                                        }
                                    }
                                    else if (idrawObject_0.ObjectType == CommonEnums.eShape.Ellipse && (item.ObjectType == CommonEnums.eShape.Rectangle || item.ObjectType == CommonEnums.eShape.Polygon || item.ObjectType == CommonEnums.eShape.PolyLine))
                                    {
                                        List<UnitPoint> list5 = smethod_39(idrawObject_0 as EllipseTool, item.GetPolyLine(), bool_0: true, bool_1: false);
                                        if (list5 != null && list5.Count != 0)
                                        {
                                            list.AddRange(list5);
                                        }
                                    }
                                }
                                else
                                {
                                    List<UnitPoint> list_20 = smethod_37(item as Arc3Tool, idrawObject_0.GetPolyLine());
                                    list_20 = smethod_42(icanvas_0, idrawObject_0, list_20);
                                    list_20 = smethod_42(icanvas_0, item, list_20);
                                    if (list_20 != null && list_20.Count != 0)
                                    {
                                        list.AddRange(list_20);
                                    }
                                }
                            }
                            else
                            {
                                List<UnitPoint> list6 = smethod_41(idrawObject_0.GetPolyLine(), item.GetPolyLine());
                                if (list6 != null && list6.Count != 0)
                                {
                                    list.AddRange(list6);
                                }
                            }
                        }
                        else
                        {
                            List<UnitPoint> list_21 = smethod_37(idrawObject_0 as Arc3Tool, item.GetPolyLine());
                            list_21 = smethod_42(icanvas_0, idrawObject_0, list_21);
                            list_21 = smethod_42(icanvas_0, item, list_21);
                            if (list_21 != null && list_21.Count != 0)
                            {
                                list.AddRange(list_21);
                            }
                        }
                    }
                    else
                    {
                        List<UnitPoint> list_22 = smethod_33(idrawObject_0 as Arc3Tool, item as Arc3Tool);
                        list_22 = smethod_42(icanvas_0, idrawObject_0, list_22);
                        list_22 = smethod_42(icanvas_0, item, list_22);
                        if (list_22 != null && list_22.Count != 0)
                        {
                            list.AddRange(list_22);
                        }
                    }
                }
                return smethod_8(list, unitPoint_0);
            }
            return UnitPoint.Empty;
        }

        internal static ISnapPoint smethod_6(List<ISnapPoint> list_0, UnitPoint unitPoint_0)
        {
            if (list_0.IsNullOrEmpty())
            {
                return null;
            }
            ISnapPoint snapPoint = list_0.First();
            if (snapPoint == null)
            {
                return null;
            }
            double num = PointHelper.Distance(snapPoint.SnapPoint, unitPoint_0);
            for (int i = 1; i < list_0.Count; i++)
            {
                ISnapPoint snapPoint2 = list_0[i];
                if (snapPoint2 != null)
                {
                    double num2 = PointHelper.Distance(snapPoint2.SnapPoint, unitPoint_0);
                    if (num2 < num)
                    {
                        num = num2;
                        snapPoint = snapPoint2;
                    }
                }
            }
            return snapPoint;
        }

        internal static SnapPointData smethod_7(List<SnapPointData> list_0, UnitPoint unitPoint_0)
        {
            SnapPointData snapPointData = list_0?.FirstOrDefault(item => item?.SnapPoint != null);
            if (snapPointData == null)
            {
                return null;
            }

            double num = PointHelper.Distance(snapPointData.SnapPoint.SnapPoint, unitPoint_0);
            for (int i = 1; i < list_0.Count; i++)
            {
                SnapPointData snapPointData2 = list_0[i];
                if (snapPointData2?.SnapPoint == null)
                {
                    continue;
                }

                double num2 = PointHelper.Distance(snapPointData2.SnapPoint.SnapPoint, unitPoint_0);
                if (num2 < num)
                {
                    num = num2;
                    snapPointData = snapPointData2;
                }
            }
            return snapPointData;
        }

        internal static UnitPoint smethod_8(List<UnitPoint> list_0, UnitPoint unitPoint_0)
        {
            if (list_0.IsNullOrEmpty())
            {
                return UnitPoint.Empty;
            }
            UnitPoint unitPoint = list_0.First();
            double num = PointHelper.Distance(unitPoint, unitPoint_0);
            for (int i = 1; i < list_0.Count; i++)
            {
                UnitPoint unitPoint2 = list_0[i];
                double num2 = PointHelper.Distance(unitPoint2, unitPoint_0);
                if (num2 < num)
                {
                    num = num2;
                    unitPoint = unitPoint2;
                }
            }
            return unitPoint;
        }

        internal static UnitPoint smethod_9(double double_2, double double_3, UnitPoint unitPoint_0, UnitPoint unitPoint_1)
        {
            List<UnitPoint> list = new();
            UnitPoint unitPoint = CircleHelper.PointOnCircle(unitPoint_0, double_3, double_2, bool_0: true);
            if (unitPoint != UnitPoint.Empty)
            {
                list.Add(unitPoint);
            }
            unitPoint = CircleHelper.PointOnCircle(unitPoint_0, double_3, double_2 + 180.0, bool_0: true);
            if (unitPoint != UnitPoint.Empty)
            {
                list.Add(unitPoint);
            }
            if (list.IsNullOrEmpty())
            {
                return UnitPoint.Empty;
            }
            if (PointHelper.Distance(unitPoint_1, list.First()).LessOrEqualsInPrecision4(PointHelper.Distance(unitPoint_1, list.Last())))
            {
                return list.First();
            }
            return list.Last();
        }

        private static UnitPoint smethod_25(List<UnitPoint> list_0, UnitPoint unitPoint_0, UnitPoint unitPoint_1, double double_2)
        {
            if (list_0.IsNullOrEmpty())
            {
                return UnitPoint.Empty;
            }
            List<UnitPoint> list = new();
            for (int i = 0; i < list_0.Count; i++)
            {
                int nextIndex = ShapeHelper.GetNextIndex(i, list_0.Count);
                UnitPoint unitPoint_2 = list_0[i];
                UnitPoint unitPoint_3 = list_0[nextIndex];
                UnitPoint unitPoint = LineHelper.NearestPointOnLine(unitPoint_2, unitPoint_3, unitPoint_0, bool_0: false);
                if (LineHelper.IsPointInLine(unitPoint_2, unitPoint_3, unitPoint, double_2))
                {
                    list.Add(unitPoint);
                }
            }
            return smethod_8(list, unitPoint_1);
        }

        private static UnitPoint smethod_26(LineTool lineTool_0, LineTool lineTool_1)
        {
            UnitPoint iP = UnitPoint.Empty;
            int num = IntersectionHelper.LineLineIntersection(lineTool_0.LineParam, lineTool_1.LineParam, CommonConstants.IntersectionTestTolerance, ref iP);
            if (num != 1)
            {
                return UnitPoint.Empty;
            }
            return iP;
        }

        private static List<UnitPoint> smethod_27(LineTool lineTool_0, ArcTool arcTool_0)
        {
            List<UnitPoint> list = new();
            UnitPoint iP = UnitPoint.Empty;
            UnitPoint iP2 = UnitPoint.Empty;
            if (IntersectionHelper.ArcLineIntersection(arcTool_0.ArcParam, lineTool_0.LineParam, ref iP, ref iP2) == 0)
            {
                return null;
            }
            list.Add(iP);
            list.Add(iP2);
            return list;
        }

        private static List<UnitPoint> smethod_28(LineTool lineTool_0, Arc3Tool arc3Tool_0)
        {
            List<UnitPoint> list = new();
            UnitPoint iP = UnitPoint.Empty;
            UnitPoint iP2 = UnitPoint.Empty;
            ArcParameter arcParameter = arc3Tool_0.Arc3Param.GetArcParameter();
            if (IntersectionHelper.ArcLineIntersection(arcParameter, lineTool_0.LineParam, ref iP, ref iP2) == 0)
            {
                return null;
            }
            list.Add(iP);
            list.Add(iP2);
            return list;
        }

        private static List<UnitPoint> smethod_29(LineTool lineTool_0, CircleTool circleTool_0)
        {
            List<UnitPoint> list = new();
            UnitPoint iP = UnitPoint.Empty;
            UnitPoint iP2 = UnitPoint.Empty;
            UnitPoint ciP = UnitPoint.Empty;
            UnitPoint ciP2 = UnitPoint.Empty;
            if (IntersectionHelper.CircleLineIntersection(circleTool_0.CircleParam, lineTool_0.LineParam, ref iP, ref iP2, ref ciP, ref ciP2) == 0)
            {
                return null;
            }
            list.Add(iP);
            list.Add(iP2);
            list.Add(ciP);
            list.Add(ciP2);
            list.RemoveAll((UnitPoint unitPoint_0) => unitPoint_0 == UnitPoint.Empty);
            return list;
        }

        private static List<UnitPoint> smethod_30(LineTool lineTool_0, PolyLineTool polyLineTool_0)
        {
            List<UnitPoint> list = new();
            List<LineTool> list2 = PolylineHelper.DividePolyLineToLines(polyLineTool_0);
            foreach (LineTool item in list2)
            {
                UnitPoint iP = UnitPoint.Empty;
                int num = IntersectionHelper.LineLineIntersection(lineTool_0.LineParam, item.LineParam, CommonConstants.IntersectionTestTolerance, ref iP);
                if (num == 1)
                {
                    list.Add(iP);
                }
            }
            return list;
        }

        private static List<UnitPoint> smethod_31(ArcTool arcTool_0, ArcTool arcTool_1)
        {
            List<UnitPoint> list = new();
            UnitPoint iP = UnitPoint.Empty;
            UnitPoint iP2 = UnitPoint.Empty;
            if (IntersectionHelper.ArcArcIntersection(arcTool_0.ArcParam, arcTool_1.ArcParam, ref iP, ref iP2) == 0)
            {
                return null;
            }
            list.Add(iP);
            list.Add(iP2);
            return list;
        }

        private static List<UnitPoint> smethod_32(ArcTool arcTool_0, Arc3Tool arc3Tool_0)
        {
            List<UnitPoint> list = new();
            UnitPoint iP = UnitPoint.Empty;
            UnitPoint iP2 = UnitPoint.Empty;
            ArcParameter arcParam = arcTool_0.ArcParam;
            ArcParameter arcParameter = arc3Tool_0.Arc3Param.GetArcParameter();
            if (IntersectionHelper.ArcArcIntersection(arcParam, arcParameter, ref iP, ref iP2) == 0)
            {
                return null;
            }
            list.Add(iP);
            list.Add(iP2);
            return list;
        }

        private static List<UnitPoint> smethod_33(Arc3Tool arc3Tool_0, Arc3Tool arc3Tool_1)
        {
            List<UnitPoint> list = new();
            UnitPoint iP = UnitPoint.Empty;
            UnitPoint iP2 = UnitPoint.Empty;
            ArcParameter arcParameter = arc3Tool_0.Arc3Param.GetArcParameter();
            ArcParameter arcParameter2 = arc3Tool_1.Arc3Param.GetArcParameter();
            if (IntersectionHelper.ArcArcIntersection(arcParameter, arcParameter2, ref iP, ref iP2) == 0)
            {
                return null;
            }
            list.Add(iP);
            list.Add(iP2);
            return list;
        }

        private static List<UnitPoint> smethod_34(ArcTool arcTool_0, CircleTool circleTool_0)
        {
            List<UnitPoint> list = new();
            UnitPoint iP = UnitPoint.Empty;
            UnitPoint iP2 = UnitPoint.Empty;
            if (IntersectionHelper.CurveCircleIntersection(arcTool_0.ArcParam.GetCurveParameter(), circleTool_0.CircleParam, CommonConstants.IntersectionTestTolerance, ref iP, ref iP2) == 0)
            {
                return null;
            }
            list.Add(iP);
            list.Add(iP2);
            return list;
        }

        private static List<UnitPoint> smethod_35(Arc3Tool arc3Tool_0, CircleTool circleTool_0)
        {
            List<UnitPoint> list = new();
            UnitPoint iP = UnitPoint.Empty;
            UnitPoint iP2 = UnitPoint.Empty;
            if (IntersectionHelper.CurveCircleIntersection(arc3Tool_0.Arc3Param.GetArcParameter().GetCurveParameter(), circleTool_0.CircleParam, CommonConstants.IntersectionTestTolerance, ref iP, ref iP2) == 0)
            {
                return null;
            }
            list.Add(iP);
            list.Add(iP2);
            return list;
        }

        private static List<UnitPoint> smethod_36(ArcTool arcTool_0, PolyLineTool polyLineTool_0)
        {
            List<UnitPoint> list = new();
            List<LineTool> list2 = PolylineHelper.DividePolyLineToLines(polyLineTool_0);
            foreach (LineTool item in list2)
            {
                UnitPoint iP = UnitPoint.Empty;
                UnitPoint iP2 = UnitPoint.Empty;
                if (IntersectionHelper.ArcLineIntersection(arcTool_0.ArcParam, item.LineParam, ref iP, ref iP2) != 0)
                {
                    list.Add(iP);
                    list.Add(iP2);
                }
            }
            return list;
        }

        private static List<UnitPoint> smethod_37(Arc3Tool arc3Tool_0, PolyLineTool polyLineTool_0)
        {
            List<UnitPoint> list = new();
            List<LineTool> list2 = PolylineHelper.DividePolyLineToLines(polyLineTool_0);
            foreach (LineTool item in list2)
            {
                UnitPoint iP = UnitPoint.Empty;
                UnitPoint iP2 = UnitPoint.Empty;
                if (IntersectionHelper.ArcLineIntersection(arc3Tool_0.Arc3Param.GetArcParameter(), item.LineParam, ref iP, ref iP2) != 0)
                {
                    list.Add(iP);
                    list.Add(iP2);
                }
            }
            return list;
        }

        private static List<UnitPoint> smethod_38(CircleTool circleTool_0, PolyLineTool polyLineTool_0)
        {
            List<UnitPoint> list = new();
            List<LineTool> list2 = PolylineHelper.DividePolyLineToLines(polyLineTool_0);
            foreach (LineTool item in list2)
            {
                UnitPoint iP = UnitPoint.Empty;
                UnitPoint iP2 = UnitPoint.Empty;
                UnitPoint ciP = UnitPoint.Empty;
                UnitPoint ciP2 = UnitPoint.Empty;
                if (IntersectionHelper.CircleLineIntersection(circleTool_0.CircleParam, item.LineParam, ref iP, ref iP2, ref ciP, ref ciP2) != 0)
                {
                    list.Add(iP);
                    list.Add(iP2);
                    list.Add(ciP);
                    list.Add(ciP2);
                }
            }
            return list;
        }

        private static List<UnitPoint> smethod_39(EllipseTool ellipseTool_0, PolyLineTool polyLineTool_0, bool bool_0, bool bool_1)
        {
            List<UnitPoint> list = new();
            List<LineTool> list2 = PolylineHelper.DividePolyLineToLines(polyLineTool_0);
            foreach (LineTool item in list2)
            {
                List<UnitPoint> intersectionPoint = EllipseHelper.GetIntersectionPoint(ellipseTool_0, item, bool_0, bool_1);
                if (!intersectionPoint.IsNullOrEmpty())
                {
                    list.AddRange(intersectionPoint);
                }
            }
            return list;
        }

        private static List<UnitPoint> smethod_40(CircleTool circleTool_0, CircleTool circleTool_1)
        {
            List<UnitPoint> list = new();
            UnitPoint p = UnitPoint.Empty;
            UnitPoint p2 = UnitPoint.Empty;
            if (IntersectionHelper.CircleCircleIntersection(circleTool_0.CircleParam, circleTool_1.CircleParam, ref p, ref p2) == 0)
            {
                return null;
            }
            list.Add(p);
            list.Add(p2);
            return list;
        }

        private static List<UnitPoint> smethod_41(PolyLineTool polyLineTool_0, PolyLineTool polyLineTool_1)
        {
            List<UnitPoint> list = new();
            List<LineTool> list2 = PolylineHelper.DividePolyLineToLines(polyLineTool_0);
            List<LineTool> list3 = PolylineHelper.DividePolyLineToLines(polyLineTool_1);
            foreach (LineTool item in list2)
            {
                foreach (LineTool item2 in list3)
                {
                    UnitPoint iP = UnitPoint.Empty;
                    int num = IntersectionHelper.LineLineIntersection(item.LineParam, item2.LineParam, CommonConstants.IntersectionTestTolerance, ref iP);
                    if (num == 1)
                    {
                        list.Add(iP);
                    }
                }
            }
            return list;
        }

        private static List<UnitPoint> smethod_42(ICanvas icanvas_0, IDrawObject idrawObject_0, List<UnitPoint> list_0)
        {
            if (list_0.IsNullOrEmpty())
            {
                return null;
            }
            list_0 = list_0.Distinct().ToList();
            foreach (UnitPoint item in list_0.ToList())
            {
                if (!idrawObject_0.PointInObject(icanvas_0, item))
                {
                    list_0.Remove(item);
                }
            }
            return list_0;
        }

    }
}
