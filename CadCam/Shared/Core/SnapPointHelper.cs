using SteelsCAM.CadCam.Shared.Canvases;
using SteelsCAM.CadCam.Shared.ShapeHelpers;
using SteelsCAM.CadCam.Shared.UndoRedo;
using System.Collections.Generic;
using System.Linq;
using SteelsCAM.CadCam.CAD.Commands;
using SteelsCAM.CadCam.Shared.Commands;

namespace SteelsCAM.CadCam.Shared.Core
{
    internal static class SnapPointHelper
    {
        internal static bool IsInsideSnapArea(UnitPoint unitPoint_0, UnitPoint unitPoint_1, double double_2 = 5.0)
        {
            UnitPoint browsableStartPoint = new(unitPoint_0.X - (double_2 / 2.0), unitPoint_0.Y - (double_2 / 2.0));
            RectangleTool rectangle = RectangleTool.GetRectangle(new RectangleParameter(browsableStartPoint, double_2, double_2));
            return RectangleHelper.IsPointInsideRectangle(rectangle, unitPoint_1);
        }

        internal static UnitPoint FindPerpendicularSnap(ICanvas? icanvas_0, IDrawObject? idrawObject_0, IDrawObject idrawObject_1, UnitPoint unitPoint_0)
        {
            if (icanvas_0 != null && idrawObject_0 != null && idrawObject_0.ObjectType == CommonEnums.EShape.Line)
            {
                UnitPoint unitPoint = ShapeHelper.GetStartPoint(idrawObject_0);
                UnitPoint unitPoint2 = ShapeHelper.GetEndPoint(idrawObject_0);
                if (icanvas_0 is CommonCanvas wPFCommonCanvas)
                {
                    ICommand? currentCommand = wPFCommonCanvas.GetCurrentCommand();
                    if (currentCommand is not null and (EditNodeCommand or EditDrawingNodesCommand))
                    {
                        UnitPoint pointToEdit = UndoRedoHelper.GetPointToEdit(idrawObject_0.ShapeParam, idrawObject_0.PointToEdit);
                        if (pointToEdit != UnitPoint.Empty && pointToEdit != UnitPoint.Null && unitPoint.EqualsInPrecision4(pointToEdit))
                        {
                            (unitPoint2, unitPoint) = (unitPoint, unitPoint2);
                        }
                    }
                }
                if (GetLineParameter(idrawObject_1) is { } line)
                {
                    UnitPoint unitPoint4 = LineHelper.NearestPointOnLine(line.StartPoint, line.EndPoint, unitPoint, bool0: false);
                    return !idrawObject_1.PointInObject(icanvas_0, unitPoint4) ? UnitPoint.Empty : unitPoint4;
                }
                if (idrawObject_1.ObjectType == CommonEnums.EShape.Arc)
                {
                    ArcTool arcTool = (ArcTool)idrawObject_1;
                    double double_ = LineHelper.LineAngle(arcTool.ArcParam.CenterPoint, unitPoint);
                    UnitPoint unitPoint5 = FindNearestRadialPoint(double_, arcTool.ArcParam.Radius, arcTool.ArcParam.CenterPoint, unitPoint2);
                    return !arcTool.PointInObject(icanvas_0, unitPoint5) ? UnitPoint.Empty : unitPoint5;
                }
                if (idrawObject_1 is not Arc3Tool arc3Tool)
                {
                    if (idrawObject_1.ObjectType == CommonEnums.EShape.Circle)
                    {
                        CircleTool circleTool = (CircleTool)idrawObject_1;
                        double double_2 = LineHelper.LineAngle(circleTool.CircleParam.CenterPoint, unitPoint);
                        return FindNearestRadialPoint(double_2, circleTool.CircleParam.Radius, circleTool.CircleParam.CenterPoint, unitPoint2);
                    }
                    if (idrawObject_1.ObjectType == CommonEnums.EShape.Polygon)
                    {
                        PolygonTool polygonTool = (PolygonTool)idrawObject_1;
                        List<UnitPoint> list_ = [.. polygonTool.PolygonParam.Points.Take(polygonTool.PolygonParam.Points.Length - 1)];
                        return Smethod25(list_, unitPoint, unitPoint2, icanvas_0.CoOrdinateSys.GetHitWidth());
                    }
                    if (idrawObject_1.ObjectType == CommonEnums.EShape.Rectangle)
                    {
                        RectangleTool rectangleTool = (RectangleTool)idrawObject_1;
                        List<UnitPoint> list_2 = [.. rectangleTool.GetPolylinePoints(isAllPoints: true).Distinct()];
                        return Smethod25(list_2, unitPoint, unitPoint2, icanvas_0.CoOrdinateSys.GetHitWidth());
                    }
                    if (idrawObject_1.ObjectType == CommonEnums.EShape.PolyLine)
                    {
                        PolyLineTool polyLineTool = (PolyLineTool)idrawObject_1;
                        List<UnitPoint> list_3 = [.. polyLineTool.GetPolylinePoints(isAllPoints: true).Distinct()];
                        return Smethod25(list_3, unitPoint, unitPoint2, icanvas_0.CoOrdinateSys.GetHitWidth());
                    }
                    if (idrawObject_1.ObjectType == CommonEnums.EShape.Ellipse)
                    {
                        EllipseTool ellipseTool_ = (EllipseTool)idrawObject_1;
                        List<UnitPoint>? perpendicularPoints = EllipseHelper.GetPerpendicularPoints(ellipseTool_, unitPoint);
                        return FindNearestPoint(perpendicularPoints, unitPoint_0);
                    }
                    return UnitPoint.Empty;
                }
                double double_3 = LineHelper.LineAngle(arc3Tool.Arc3Param.CenterPoint, unitPoint);
                UnitPoint unitPoint6 = FindNearestRadialPoint(double_3, arc3Tool.Arc3Param.Radius, arc3Tool.Arc3Param.CenterPoint, unitPoint2);
                return !arc3Tool.PointInObject(icanvas_0, unitPoint6) ? UnitPoint.Empty : unitPoint6;
            }
            return UnitPoint.Empty;
        }

        internal static UnitPoint FindTangentSnap(ICanvas? icanvas_0, IDrawObject? idrawObject_0, IDrawObject idrawObject_1, UnitPoint unitPoint_0)
        {
            if (idrawObject_0 != null && idrawObject_0.ObjectType == CommonEnums.EShape.Line)
            {
                UnitPoint unitPoint = ShapeHelper.GetStartPoint(idrawObject_0);
                if (icanvas_0 is CommonCanvas wPFCommonCanvas)
                {
                    ICommand? currentCommand = wPFCommonCanvas.GetCurrentCommand();
                    if (currentCommand is not null and (EditNodeCommand or EditDrawingNodesCommand))
                    {
                        UnitPoint pointToEdit = UndoRedoHelper.GetPointToEdit(idrawObject_0.ShapeParam, idrawObject_0.PointToEdit);
                        if (pointToEdit != UnitPoint.Empty && pointToEdit != UnitPoint.Null && unitPoint.EqualsInPrecision4(pointToEdit))
                        {
                            unitPoint = ShapeHelper.GetEndPoint(idrawObject_0);
                        }
                    }
                }
                if (idrawObject_1.ObjectType == CommonEnums.EShape.Arc)
                {
                    ArcTool arcTool = (ArcTool)idrawObject_1;
                    UnitPoint unitPoint2 = HitUtil.TangentPointOnCircle(arcTool.ArcParam.CenterPoint, arcTool.ArcParam.Radius, unitPoint, bool0: false);
                    UnitPoint unitPoint3 = HitUtil.TangentPointOnCircle(arcTool.ArcParam.CenterPoint, arcTool.ArcParam.Radius, unitPoint, bool0: true);
                    return PointHelper.Distance(unitPoint_0, unitPoint2).LessOrEqualsInPrecision4(PointHelper.Distance(unitPoint_0, unitPoint3))
                        ? unitPoint2
                        : unitPoint3;
                }
                if (idrawObject_1 is not Arc3Tool arc3Tool)
                {
                    if (idrawObject_1.ObjectType == CommonEnums.EShape.Circle)
                    {
                        CircleTool circleTool = (CircleTool)idrawObject_1;
                        UnitPoint unitPoint4 = HitUtil.TangentPointOnCircle(circleTool.CircleParam.CenterPoint, circleTool.CircleParam.Radius, unitPoint, bool0: false);
                        UnitPoint unitPoint5 = HitUtil.TangentPointOnCircle(circleTool.CircleParam.CenterPoint, circleTool.CircleParam.Radius, unitPoint, bool0: true);
                        return PointHelper.Distance(unitPoint_0, unitPoint4).LessOrEqualsInPrecision4(PointHelper.Distance(unitPoint_0, unitPoint5))
                            ? unitPoint4
                            : unitPoint5;
                    }
                    if (idrawObject_1.ObjectType == CommonEnums.EShape.Ellipse)
                    {
                        EllipseTool ellipseTool_ = (EllipseTool)idrawObject_1;
                        List<UnitPoint>? tangentPoints = EllipseHelper.GetTangentPoints(ellipseTool_, unitPoint);
                        return FindNearestPoint(tangentPoints, unitPoint_0);
                    }
                    return UnitPoint.Empty;
                }
                UnitPoint unitPoint6 = HitUtil.TangentPointOnCircle(arc3Tool.Arc3Param.CenterPoint, arc3Tool.Arc3Param.Radius, unitPoint, bool0: false);
                UnitPoint unitPoint7 = HitUtil.TangentPointOnCircle(arc3Tool.Arc3Param.CenterPoint, arc3Tool.Arc3Param.Radius, unitPoint, bool0: true);
                return PointHelper.Distance(unitPoint_0, unitPoint6).LessOrEqualsInPrecision4(PointHelper.Distance(unitPoint_0, unitPoint7))
                    ? unitPoint6
                    : unitPoint7;
            }
            return UnitPoint.Empty;
        }

        internal static UnitPoint FindDirectionalSnap(ICanvas? icanvas_0, IDrawObject? idrawObject_0, IDrawObject idrawObject_1)
        {
            if (icanvas_0 == null || idrawObject_0 == null)
            {
                return UnitPoint.Empty;
            }
            _ = ShapeHelper.GetStartPoint(idrawObject_0);
            UnitPoint endPoint = ShapeHelper.GetEndPoint(idrawObject_0);
            if (GetLineParameter(idrawObject_1) is { } line)
            {
                UnitPoint unitPoint = LineHelper.NearestPointOnLine(line.StartPoint, line.EndPoint, endPoint, bool0: false);
                return !idrawObject_1.PointInObject(icanvas_0, unitPoint) ? UnitPoint.Empty : unitPoint;
            }
            if (idrawObject_1.ObjectType == CommonEnums.EShape.Arc)
            {
                ArcTool arcTool = (ArcTool)idrawObject_1;
                double double_ = LineHelper.LineAngle(arcTool.ArcParam.CenterPoint, endPoint);
                UnitPoint unitPoint2 = FindNearestRadialPoint(double_, arcTool.ArcParam.Radius, arcTool.ArcParam.CenterPoint, endPoint);
                return !arcTool.PointInObject(icanvas_0, unitPoint2) ? UnitPoint.Empty : unitPoint2;
            }
            if (idrawObject_1 is not Arc3Tool arc3Tool)
            {
                if (idrawObject_1.ObjectType == CommonEnums.EShape.Circle)
                {
                    CircleTool circleTool = (CircleTool)idrawObject_1;
                    double double_2 = LineHelper.LineAngle(circleTool.CircleParam.CenterPoint, endPoint);
                    return FindNearestRadialPoint(double_2, circleTool.CircleParam.Radius, circleTool.CircleParam.CenterPoint, endPoint);
                }
                if (idrawObject_1.ObjectType == CommonEnums.EShape.Polygon)
                {
                    PolygonTool polygonTool = (PolygonTool)idrawObject_1;
                    List<UnitPoint> list_ = [.. polygonTool.PolygonParam.Points.Take(polygonTool.PolygonParam.Points.Length - 1)];
                    return Smethod25(list_, endPoint, endPoint, icanvas_0.CoOrdinateSys.GetHitWidth());
                }
                if (idrawObject_1.ObjectType == CommonEnums.EShape.Rectangle)
                {
                    RectangleTool rectangleTool = (RectangleTool)idrawObject_1;
                    List<UnitPoint> list_2 = [.. rectangleTool.GetPolylinePoints(isAllPoints: true).Distinct()];
                    return Smethod25(list_2, endPoint, endPoint, icanvas_0.CoOrdinateSys.GetHitWidth());
                }
                if (idrawObject_1.ObjectType == CommonEnums.EShape.PolyLine)
                {
                    PolyLineTool polyLineTool = (PolyLineTool)idrawObject_1;
                    List<UnitPoint> list_3 = [.. polyLineTool.GetPolylinePoints(isAllPoints: true).Distinct()];
                    return Smethod25(list_3, endPoint, endPoint, icanvas_0.CoOrdinateSys.GetHitWidth());
                }
                if (idrawObject_1.ObjectType == CommonEnums.EShape.Ellipse)
                {
                    EllipseTool ellipseTool = (EllipseTool)idrawObject_1;
                    double num = LineHelper.LineAngle(ellipseTool.EllipseParam.CenterPoint, endPoint);
                    return EllipseHelper.GetPointOnEllipse(ellipseTool, num);
                }
                return UnitPoint.Empty;
            }
            double double_3 = LineHelper.LineAngle(arc3Tool.Arc3Param.CenterPoint, endPoint);
            UnitPoint unitPoint3 = FindNearestRadialPoint(double_3, arc3Tool.Arc3Param.Radius, arc3Tool.Arc3Param.CenterPoint, endPoint);
            return !arc3Tool.PointInObject(icanvas_0, unitPoint3) ? UnitPoint.Empty : unitPoint3;
        }

        internal static LineParameter? GetLineParameter(IDrawObject drawing)
        {
            return drawing switch
            {
                LineTool line => line.LineParam,
                LineToolExtended line => new LineParameter(line.LineExtendedParam.StartPoint, line.LineExtendedParam.EndPoint),
                _ => null
            };
        }

        internal static UnitPoint FindIntersectionSnap(ICanvas icanvas_0, IDrawObject? idrawObject_0, IEnumerable<IDrawObject?>? ienumerable_0, UnitPoint unitPoint_0)
        {
            if (idrawObject_0 != null && !ienumerable_0.IsNullOrEmpty())
            {
                List<UnitPoint> list = [];
                _ = idrawObject_0.GetBoundingRect();
                LineParameter? firstLine = GetLineParameter(idrawObject_0);
                Arc3Tool? firstArc = idrawObject_0 as Arc3Tool;
                foreach (IDrawObject? item in ienumerable_0)
                {
                    if (item is null)
                    {
                        continue;
                    }
                    _ = item.GetBoundingRect();
                    LineParameter? secondLine = GetLineParameter(item);
                    Arc3Tool? secondArc = item as Arc3Tool;
                    if (firstLine != null && secondLine != null)
                    {
                        UnitPoint unitPoint = Smethod26(firstLine, secondLine);
                        if (!(unitPoint == UnitPoint.Empty) && idrawObject_0.PointInObject(icanvas_0, unitPoint))
                        {
                            list.Add(unitPoint);
                        }
                    }
                    else if (firstLine != null && item.ObjectType == CommonEnums.EShape.Arc)
                    {
                        List<UnitPoint>? list_ = Smethod27(firstLine, (ArcTool)item);
                        list_ = Smethod42(icanvas_0, idrawObject_0, list_);
                        list_ = Smethod42(icanvas_0, item, list_);
                        if (list_ != null && list_.Count != 0)
                        {
                            list.AddRange(list_);
                        }
                    }
                    else if (firstLine != null && secondArc != null)
                    {
                        List<UnitPoint>? list_2 = Smethod28(firstLine, secondArc);
                        list_2 = Smethod42(icanvas_0, idrawObject_0, list_2);
                        list_2 = Smethod42(icanvas_0, item, list_2);
                        if (list_2 != null && list_2.Count != 0)
                        {
                            list.AddRange(list_2);
                        }
                    }
                    else if (firstLine != null && item.ObjectType == CommonEnums.EShape.Circle)
                    {
                        List<UnitPoint>? list_3 = Smethod29(firstLine, (CircleTool)item);
                        list_3 = Smethod42(icanvas_0, idrawObject_0, list_3);
                        if (list_3 != null && list_3.Count != 0)
                        {
                            list.AddRange(list_3);
                        }
                    }
                    else if (firstLine != null && (item.ObjectType == CommonEnums.EShape.Rectangle || item.ObjectType == CommonEnums.EShape.Polygon || item.ObjectType == CommonEnums.EShape.PolyLine))
                    {
                        List<UnitPoint>? list_4 = Smethod30(firstLine, item.GetPolyLine());
                        list_4 = Smethod42(icanvas_0, idrawObject_0, list_4);
                        if (list_4 != null && list_4.Count != 0)
                        {
                            list.AddRange(list_4);
                        }
                    }
                    else if (firstLine != null && item.ObjectType == CommonEnums.EShape.Ellipse)
                    {
                        List<UnitPoint> intersectionPoint = EllipseHelper.GetIntersectionPoint((EllipseTool)item, idrawObject_0, bool0: false, bool1: true);
                        if (intersectionPoint != null && intersectionPoint.Count != 0)
                        {
                            list.AddRange(intersectionPoint);
                        }
                    }
                    else if (firstLine != null && item.ObjectType == CommonEnums.EShape.Spline)
                    {
                        List<UnitPoint>? list2 = IntersectionHelper.GetLineSplineIntersections(firstLine, (SplineTool)item);
                        if (list2 != null && list2.Count != 0)
                        {
                            list.AddRange(list2);
                        }
                    }
                    else if (idrawObject_0.ObjectType == CommonEnums.EShape.Arc && item.ObjectType == CommonEnums.EShape.Arc)
                    {
                        List<UnitPoint>? list_5 = Smethod31((ArcTool)idrawObject_0, (ArcTool)item);
                        list_5 = Smethod42(icanvas_0, idrawObject_0, list_5);
                        list_5 = Smethod42(icanvas_0, item, list_5);
                        if (list_5 != null && list_5.Count != 0)
                        {
                            list.AddRange(list_5);
                        }
                    }
                    else if (idrawObject_0.ObjectType == CommonEnums.EShape.Arc && secondLine != null)
                    {
                        List<UnitPoint>? list_6 = Smethod27(secondLine, (ArcTool)idrawObject_0);
                        list_6 = Smethod42(icanvas_0, idrawObject_0, list_6);
                        list_6 = Smethod42(icanvas_0, item, list_6);
                        if (list_6 != null && list_6.Count != 0)
                        {
                            list.AddRange(list_6);
                        }
                    }
                    else if (idrawObject_0.ObjectType == CommonEnums.EShape.Arc && secondArc != null)
                    {
                        List<UnitPoint>? list_7 = Smethod32((ArcTool)idrawObject_0, secondArc);
                        list_7 = Smethod42(icanvas_0, idrawObject_0, list_7);
                        list_7 = Smethod42(icanvas_0, item, list_7);
                        if (list_7 != null && list_7.Count != 0)
                        {
                            list.AddRange(list_7);
                        }
                    }
                    else if (idrawObject_0.ObjectType == CommonEnums.EShape.Arc && item.ObjectType == CommonEnums.EShape.Circle)
                    {
                        List<UnitPoint>? list_8 = Smethod34((ArcTool)idrawObject_0, (CircleTool)item);
                        list_8 = Smethod42(icanvas_0, idrawObject_0, list_8);
                        list_8 = Smethod42(icanvas_0, item, list_8);
                        if (list_8 != null && list_8.Count != 0)
                        {
                            list.AddRange(list_8);
                        }
                    }
                    else if (idrawObject_0.ObjectType == CommonEnums.EShape.Arc && (item.ObjectType == CommonEnums.EShape.Rectangle || item.ObjectType == CommonEnums.EShape.Polygon || item.ObjectType == CommonEnums.EShape.PolyLine))
                    {
                        List<UnitPoint>? list_9 = Smethod36((ArcTool)idrawObject_0, item.GetPolyLine());
                        list_9 = Smethod42(icanvas_0, idrawObject_0, list_9);
                        list_9 = Smethod42(icanvas_0, item, list_9);
                        if (list_9 != null && list_9.Count != 0)
                        {
                            list.AddRange(list_9);
                        }
                    }
                    else if (idrawObject_0.ObjectType == CommonEnums.EShape.Arc && item.ObjectType == CommonEnums.EShape.Ellipse)
                    {
                        List<UnitPoint> intersectionPoint2 = EllipseHelper.GetIntersectionPoint((EllipseTool)item, idrawObject_0, bool0: true, bool1: true);
                        if (intersectionPoint2 != null && intersectionPoint2.Count != 0)
                        {
                            list.AddRange(intersectionPoint2);
                        }
                    }
                    else if (firstArc == null || secondArc == null)
                    {
                        if (firstArc != null && secondLine != null)
                        {
                            List<UnitPoint>? list_10 = Smethod28(secondLine, firstArc);
                            list_10 = Smethod42(icanvas_0, idrawObject_0, list_10);
                            list_10 = Smethod42(icanvas_0, item, list_10);
                            if (list_10 != null && list_10.Count != 0)
                            {
                                list.AddRange(list_10);
                            }
                        }
                        else if (firstArc != null && item.ObjectType == CommonEnums.EShape.Arc)
                        {
                            List<UnitPoint>? list_11 = Smethod32((ArcTool)item, firstArc);
                            list_11 = Smethod42(icanvas_0, idrawObject_0, list_11);
                            list_11 = Smethod42(icanvas_0, item, list_11);
                            if (list_11 != null && list_11.Count != 0)
                            {
                                list.AddRange(list_11);
                            }
                        }
                        else if (firstArc != null && item.ObjectType == CommonEnums.EShape.Circle)
                        {
                            List<UnitPoint>? list_12 = Smethod35(firstArc, (CircleTool)item);
                            list_12 = Smethod42(icanvas_0, idrawObject_0, list_12);
                            list_12 = Smethod42(icanvas_0, item, list_12);
                            if (list_12 != null && list_12.Count != 0)
                            {
                                list.AddRange(list_12);
                            }
                        }
                        else if (firstArc == null || (item.ObjectType != CommonEnums.EShape.Rectangle && item.ObjectType != CommonEnums.EShape.Polygon && item.ObjectType != CommonEnums.EShape.PolyLine))
                        {
                            if (firstArc != null && item.ObjectType == CommonEnums.EShape.Ellipse)
                            {
                                List<UnitPoint> intersectionPoint3 = EllipseHelper.GetIntersectionPoint((EllipseTool)item, idrawObject_0, bool0: true, bool1: true);
                                if (intersectionPoint3 != null && intersectionPoint3.Count != 0)
                                {
                                    list.AddRange(intersectionPoint3);
                                }
                            }
                            else if (idrawObject_0.ObjectType == CommonEnums.EShape.Circle && item.ObjectType == CommonEnums.EShape.Circle)
                            {
                                List<UnitPoint>? list3 = Smethod40((CircleTool)idrawObject_0, (CircleTool)item);
                                if (list3 != null && list3.Count != 0)
                                {
                                    list.AddRange(list3);
                                }
                            }
                            else if (idrawObject_0.ObjectType == CommonEnums.EShape.Circle && secondLine != null)
                            {
                                List<UnitPoint>? list_13 = Smethod29(secondLine, (CircleTool)idrawObject_0);
                                list_13 = Smethod42(icanvas_0, idrawObject_0, list_13);
                                if (list_13 != null && list_13.Count != 0)
                                {
                                    list.AddRange(list_13);
                                }
                            }
                            else if (idrawObject_0.ObjectType == CommonEnums.EShape.Circle && item.ObjectType == CommonEnums.EShape.Arc)
                            {
                                List<UnitPoint>? list_14 = Smethod34((ArcTool)item, (CircleTool)idrawObject_0);
                                list_14 = Smethod42(icanvas_0, idrawObject_0, list_14);
                                list_14 = Smethod42(icanvas_0, item, list_14);
                                if (list_14 != null && list_14.Count != 0)
                                {
                                    list.AddRange(list_14);
                                }
                            }
                            else if (idrawObject_0.ObjectType == CommonEnums.EShape.Circle && secondArc != null)
                            {
                                List<UnitPoint>? list_15 = Smethod35(secondArc, (CircleTool)idrawObject_0);
                                list_15 = Smethod42(icanvas_0, idrawObject_0, list_15);
                                list_15 = Smethod42(icanvas_0, item, list_15);
                                if (list_15 != null && list_15.Count != 0)
                                {
                                    list.AddRange(list_15);
                                }
                            }
                            else if (idrawObject_0.ObjectType == CommonEnums.EShape.Circle && (item.ObjectType == CommonEnums.EShape.Rectangle || item.ObjectType == CommonEnums.EShape.Polygon || item.ObjectType == CommonEnums.EShape.PolyLine))
                            {
                                List<UnitPoint>? list_16 = Smethod38((CircleTool)idrawObject_0, item.GetPolyLine());
                                list_16 = Smethod42(icanvas_0, idrawObject_0, list_16);
                                if (list_16 != null && list_16.Count != 0)
                                {
                                    list.AddRange(list_16);
                                }
                            }
                            else if (idrawObject_0.ObjectType == CommonEnums.EShape.Circle && item.ObjectType == CommonEnums.EShape.Ellipse)
                            {
                                List<UnitPoint> intersectionPoint4 = EllipseHelper.GetIntersectionPoint((EllipseTool)item, idrawObject_0, bool0: false, bool1: true);
                                if (intersectionPoint4 != null && intersectionPoint4.Count != 0)
                                {
                                    list.AddRange(intersectionPoint4);
                                }
                            }
                            else if ((idrawObject_0.ObjectType != CommonEnums.EShape.Rectangle && idrawObject_0.ObjectType != CommonEnums.EShape.Polygon && idrawObject_0.ObjectType != CommonEnums.EShape.PolyLine) || (item.ObjectType != CommonEnums.EShape.Rectangle && item.ObjectType != CommonEnums.EShape.Polygon && item.ObjectType != CommonEnums.EShape.PolyLine))
                            {
                                if ((idrawObject_0.ObjectType == CommonEnums.EShape.Rectangle || idrawObject_0.ObjectType == CommonEnums.EShape.Polygon || idrawObject_0.ObjectType == CommonEnums.EShape.PolyLine) && secondLine != null)
                                {
                                    List<UnitPoint>? list_17 = Smethod30(secondLine, idrawObject_0.GetPolyLine());
                                    list_17 = Smethod42(icanvas_0, idrawObject_0, list_17);
                                    if (list_17 != null && list_17.Count != 0)
                                    {
                                        list.AddRange(list_17);
                                    }
                                }
                                else if ((idrawObject_0.ObjectType == CommonEnums.EShape.Rectangle || idrawObject_0.ObjectType == CommonEnums.EShape.Polygon || idrawObject_0.ObjectType == CommonEnums.EShape.PolyLine) && item.ObjectType == CommonEnums.EShape.Arc)
                                {
                                    List<UnitPoint>? list_18 = Smethod36((ArcTool)item, idrawObject_0.GetPolyLine());
                                    list_18 = Smethod42(icanvas_0, idrawObject_0, list_18);
                                    list_18 = Smethod42(icanvas_0, item, list_18);
                                    if (list_18 != null && list_18.Count != 0)
                                    {
                                        list.AddRange(list_18);
                                    }
                                }
                                else if ((idrawObject_0.ObjectType != CommonEnums.EShape.Rectangle && idrawObject_0.ObjectType != CommonEnums.EShape.Polygon && idrawObject_0.ObjectType != CommonEnums.EShape.PolyLine) || secondArc == null)
                                {
                                    if ((idrawObject_0.ObjectType == CommonEnums.EShape.Rectangle || idrawObject_0.ObjectType == CommonEnums.EShape.Polygon || idrawObject_0.ObjectType == CommonEnums.EShape.PolyLine) && item.ObjectType == CommonEnums.EShape.Circle)
                                    {
                                        List<UnitPoint>? list_19 = Smethod38((CircleTool)item, idrawObject_0.GetPolyLine());
                                        list_19 = Smethod42(icanvas_0, idrawObject_0, list_19);
                                        if (list_19 != null && list_19.Count != 0)
                                        {
                                            list.AddRange(list_19);
                                        }
                                    }
                                    else if ((idrawObject_0.ObjectType == CommonEnums.EShape.Rectangle || idrawObject_0.ObjectType == CommonEnums.EShape.Polygon || idrawObject_0.ObjectType == CommonEnums.EShape.PolyLine) && item.ObjectType == CommonEnums.EShape.Ellipse)
                                    {
                                        List<UnitPoint> list4 = Smethod39((EllipseTool)item, idrawObject_0.GetPolyLine(), bool_0: false, bool_1: true);
                                        if (list4 != null && list4.Count != 0)
                                        {
                                            list.AddRange(list4);
                                        }
                                    }
                                    else if (idrawObject_0.ObjectType == CommonEnums.EShape.Ellipse && item.ObjectType == CommonEnums.EShape.Ellipse)
                                    {
                                        List<UnitPoint> intersectionPoint5 = EllipseHelper.GetIntersectionPoint((EllipseTool)idrawObject_0, item, bool0: true, bool1: true);
                                        if (intersectionPoint5 != null && intersectionPoint5.Count != 0)
                                        {
                                            list.AddRange(intersectionPoint5);
                                        }
                                    }
                                    else if (idrawObject_0.ObjectType == CommonEnums.EShape.Ellipse && secondLine != null)
                                    {
                                        List<UnitPoint> intersectionPoint6 = EllipseHelper.GetIntersectionPoint((EllipseTool)idrawObject_0, item, bool0: true, bool1: false);
                                        if (intersectionPoint6 != null && intersectionPoint6.Count != 0)
                                        {
                                            list.AddRange(intersectionPoint6);
                                        }
                                    }
                                    else if (idrawObject_0.ObjectType == CommonEnums.EShape.Ellipse && (item.ObjectType == CommonEnums.EShape.Arc || item.ObjectType == CommonEnums.EShape.Arc2 || item.ObjectType == CommonEnums.EShape.Arc3))
                                    {
                                        List<UnitPoint> intersectionPoint7 = EllipseHelper.GetIntersectionPoint((EllipseTool)idrawObject_0, item, bool0: true, bool1: true);
                                        if (intersectionPoint7 != null && intersectionPoint7.Count != 0)
                                        {
                                            list.AddRange(intersectionPoint7);
                                        }
                                    }
                                    else if (idrawObject_0.ObjectType == CommonEnums.EShape.Ellipse && item.ObjectType == CommonEnums.EShape.Circle)
                                    {
                                        List<UnitPoint> intersectionPoint8 = EllipseHelper.GetIntersectionPoint((EllipseTool)idrawObject_0, item, bool0: true, bool1: false);
                                        if (intersectionPoint8 != null && intersectionPoint8.Count != 0)
                                        {
                                            list.AddRange(intersectionPoint8);
                                        }
                                    }
                                    else if (idrawObject_0.ObjectType == CommonEnums.EShape.Ellipse && (item.ObjectType == CommonEnums.EShape.Rectangle || item.ObjectType == CommonEnums.EShape.Polygon || item.ObjectType == CommonEnums.EShape.PolyLine))
                                    {
                                        List<UnitPoint> list5 = Smethod39((EllipseTool)idrawObject_0, item.GetPolyLine(), bool_0: true, bool_1: false);
                                        if (list5 != null && list5.Count != 0)
                                        {
                                            list.AddRange(list5);
                                        }
                                    }
                                }
                                else
                                {
                                    List<UnitPoint>? list_20 = Smethod37(secondArc, idrawObject_0.GetPolyLine());
                                    list_20 = Smethod42(icanvas_0, idrawObject_0, list_20);
                                    list_20 = Smethod42(icanvas_0, item, list_20);
                                    if (list_20 != null && list_20.Count != 0)
                                    {
                                        list.AddRange(list_20);
                                    }
                                }
                            }
                            else
                            {
                                List<UnitPoint> list6 = Smethod41(idrawObject_0.GetPolyLine(), item.GetPolyLine());
                                if (list6 != null && list6.Count != 0)
                                {
                                    list.AddRange(list6);
                                }
                            }
                        }
                        else
                        {
                            List<UnitPoint>? list_21 = Smethod37(firstArc, item.GetPolyLine());
                            list_21 = Smethod42(icanvas_0, idrawObject_0, list_21);
                            list_21 = Smethod42(icanvas_0, item, list_21);
                            if (list_21 != null && list_21.Count != 0)
                            {
                                list.AddRange(list_21);
                            }
                        }
                    }
                    else
                    {
                        List<UnitPoint>? list_22 = Smethod33(firstArc, secondArc);
                        list_22 = Smethod42(icanvas_0, idrawObject_0, list_22);
                        list_22 = Smethod42(icanvas_0, item, list_22);
                        if (list_22 != null && list_22.Count != 0)
                        {
                            list.AddRange(list_22);
                        }
                    }
                }
                return FindNearestPoint(list, unitPoint_0);
            }
            return UnitPoint.Empty;
        }

        internal static ISnapPoint? FindNearestTrackingPoint(IReadOnlyList<ISnapPoint?>? list_0, UnitPoint unitPoint_0)
        {
            if (list_0.IsNullOrEmpty())
            {
                return null;
            }
            ISnapPoint? snapPoint = list_0[0];
            if (snapPoint == null)
            {
                return null;
            }
            double num = PointHelper.Distance(snapPoint.SnapPoint, unitPoint_0);
            for (int i = 1; i < list_0.Count; i++)
            {
                ISnapPoint? snapPoint2 = list_0[i];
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

        internal static SnapPointData? FindNearestSnapCandidate(IReadOnlyList<SnapPointData?>? candidates, UnitPoint cursor)
        {
            if (candidates is null)
            {
                return null;
            }

            SnapPointData? nearest = null;
            double nearestDistance = double.PositiveInfinity;
            foreach (SnapPointData? candidate in candidates)
            {
                if (candidate?.SnapPoint is not { } snapPoint)
                {
                    continue;
                }

                double distance = PointHelper.Distance(snapPoint.SnapPoint, cursor);
                if (nearest is null || distance < nearestDistance)
                {
                    nearestDistance = distance;
                    nearest = candidate;
                }
            }
            return nearest;
        }

        internal static UnitPoint FindNearestPoint(List<UnitPoint>? list_0, UnitPoint unitPoint_0)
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

        internal static UnitPoint FindNearestRadialPoint(double double_2, double double_3, UnitPoint unitPoint_0, UnitPoint unitPoint_1)
        {
            List<UnitPoint> list = [];
            UnitPoint unitPoint = CircleHelper.PointOnCircle(unitPoint_0, double_3, double_2, bool0: true);
            if (unitPoint != UnitPoint.Empty)
            {
                list.Add(unitPoint);
            }
            unitPoint = CircleHelper.PointOnCircle(unitPoint_0, double_3, double_2 + 180.0, bool0: true);
            if (unitPoint != UnitPoint.Empty)
            {
                list.Add(unitPoint);
            }
            return list.IsNullOrEmpty()
                ? UnitPoint.Empty
                : PointHelper.Distance(unitPoint_1, list.First()).LessOrEqualsInPrecision4(PointHelper.Distance(unitPoint_1, list.Last()))
                ? list.First()
                : list.Last();
        }

        private static UnitPoint Smethod25(List<UnitPoint> list_0, UnitPoint unitPoint_0, UnitPoint unitPoint_1, double double_2)
        {
            if (list_0.IsNullOrEmpty())
            {
                return UnitPoint.Empty;
            }
            List<UnitPoint> list = [];
            for (int i = 0; i < list_0.Count; i++)
            {
                int nextIndex = ShapeHelper.GetNextIndex(i, list_0.Count);
                UnitPoint unitPoint_2 = list_0[i];
                UnitPoint unitPoint_3 = list_0[nextIndex];
                UnitPoint unitPoint = LineHelper.NearestPointOnLine(unitPoint_2, unitPoint_3, unitPoint_0, bool0: false);
                if (LineHelper.IsPointInLine(unitPoint_2, unitPoint_3, unitPoint, double_2))
                {
                    list.Add(unitPoint);
                }
            }
            return FindNearestPoint(list, unitPoint_1);
        }

        private static UnitPoint Smethod26(LineParameter firstLine, LineParameter secondLine)
        {
            UnitPoint iP = UnitPoint.Empty;
            int num = IntersectionHelper.LineLineIntersection(firstLine, secondLine, CommonConstants.IntersectionTestTolerance, ref iP);
            return num != 1 ? UnitPoint.Empty : iP;
        }

        private static List<UnitPoint>? Smethod27(LineParameter firstLine, ArcTool arcTool_0)
        {
            List<UnitPoint> list = [];
            UnitPoint iP = UnitPoint.Empty;
            UnitPoint iP2 = UnitPoint.Empty;
            if (IntersectionHelper.ArcLineIntersection(arcTool_0.ArcParam, firstLine, ref iP, ref iP2) == 0)
            {
                return null;
            }
            list.Add(iP);
            list.Add(iP2);
            return list;
        }

        private static List<UnitPoint>? Smethod28(LineParameter firstLine, Arc3Tool arc3Tool_0)
        {
            List<UnitPoint> list = [];
            UnitPoint iP = UnitPoint.Empty;
            UnitPoint iP2 = UnitPoint.Empty;
            ArcParameter arcParameter = arc3Tool_0.Arc3Param.GetArcParameter();
            if (IntersectionHelper.ArcLineIntersection(arcParameter, firstLine, ref iP, ref iP2) == 0)
            {
                return null;
            }
            list.Add(iP);
            list.Add(iP2);
            return list;
        }

        private static List<UnitPoint>? Smethod29(LineParameter firstLine, CircleTool circleTool_0)
        {
            List<UnitPoint> list = [];
            UnitPoint iP = UnitPoint.Empty;
            UnitPoint iP2 = UnitPoint.Empty;
            UnitPoint ciP = UnitPoint.Empty;
            UnitPoint ciP2 = UnitPoint.Empty;
            if (IntersectionHelper.CircleLineIntersection(circleTool_0.CircleParam, firstLine, ref iP, ref iP2, ref ciP, ref ciP2) == 0)
            {
                return null;
            }
            list.Add(iP);
            list.Add(iP2);
            list.Add(ciP);
            list.Add(ciP2);
            _ = list.RemoveAll(unitPoint_0 => unitPoint_0 == UnitPoint.Empty);
            return list;
        }

        private static List<UnitPoint> Smethod30(LineParameter firstLine, PolyLineTool polyLineTool_0)
        {
            List<UnitPoint> list = [];
            List<LineTool> list2 = PolylineHelper.DividePolyLineToLines(polyLineTool_0);
            foreach (LineTool item in list2)
            {
                UnitPoint iP = UnitPoint.Empty;
                int num = IntersectionHelper.LineLineIntersection(firstLine, item.LineParam, CommonConstants.IntersectionTestTolerance, ref iP);
                if (num == 1)
                {
                    list.Add(iP);
                }
            }
            return list;
        }

        private static List<UnitPoint>? Smethod31(ArcTool arcTool_0, ArcTool arcTool_1)
        {
            List<UnitPoint> list = [];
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

        private static List<UnitPoint>? Smethod32(ArcTool arcTool_0, Arc3Tool arc3Tool_0)
        {
            List<UnitPoint> list = [];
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

        private static List<UnitPoint>? Smethod33(Arc3Tool arc3Tool_0, Arc3Tool arc3Tool_1)
        {
            List<UnitPoint> list = [];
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

        private static List<UnitPoint>? Smethod34(ArcTool arcTool_0, CircleTool circleTool_0)
        {
            List<UnitPoint> list = [];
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

        private static List<UnitPoint>? Smethod35(Arc3Tool arc3Tool_0, CircleTool circleTool_0)
        {
            List<UnitPoint> list = [];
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

        private static List<UnitPoint> Smethod36(ArcTool arcTool_0, PolyLineTool polyLineTool_0)
        {
            List<UnitPoint> list = [];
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

        private static List<UnitPoint> Smethod37(Arc3Tool arc3Tool_0, PolyLineTool polyLineTool_0)
        {
            List<UnitPoint> list = [];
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

        private static List<UnitPoint> Smethod38(CircleTool circleTool_0, PolyLineTool polyLineTool_0)
        {
            List<UnitPoint> list = [];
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

        private static List<UnitPoint> Smethod39(EllipseTool ellipseTool_0, PolyLineTool polyLineTool_0, bool bool_0, bool bool_1)
        {
            List<UnitPoint> list = [];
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

        private static List<UnitPoint>? Smethod40(CircleTool circleTool_0, CircleTool circleTool_1)
        {
            List<UnitPoint> list = [];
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

        private static List<UnitPoint> Smethod41(PolyLineTool polyLineTool_0, PolyLineTool polyLineTool_1)
        {
            List<UnitPoint> list = [];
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

        private static List<UnitPoint>? Smethod42(ICanvas icanvas_0, IDrawObject idrawObject_0, List<UnitPoint>? list_0)
        {
            if (list_0.IsNullOrEmpty())
            {
                return null;
            }
            list_0 = [.. list_0.Distinct()];
            foreach (UnitPoint item in list_0.ToList())
            {
                if (!idrawObject_0.PointInObject(icanvas_0, item))
                {
                    _ = list_0.Remove(item);
                }
            }
            return list_0;
        }

    }
}
