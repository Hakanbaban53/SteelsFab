using SteelsFab.CadCam.Shared.Canvases;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using SteelsFab.CadCam.Shared.UndoRedo;
using System.Collections.Generic;
using System.Linq;
using SteelsFab.CadCam.CAD.Commands;
using SteelsFab.CadCam.Shared.Commands;

namespace SteelsFab.CadCam.Shared.Core
{
    internal static class SnapPointHelper
    {
        internal static bool IsInsideSnapArea(UnitPoint firstUnitPoint, UnitPoint secondUnitPoint, double currentSnapHitWidth = 5.0)
        {
            UnitPoint browsableStartPoint = new(firstUnitPoint.X - (currentSnapHitWidth / 2.0), firstUnitPoint.Y - (currentSnapHitWidth / 2.0));
            RectangleTool rectangle = RectangleTool.GetRectangle(new RectangleParameter(browsableStartPoint, currentSnapHitWidth, currentSnapHitWidth));
            return RectangleHelper.IsPointInsideRectangle(rectangle, secondUnitPoint);
        }

        internal static UnitPoint FindPerpendicularSnap(ICanvas? canvas, IDrawObject? firstDrawObject, IDrawObject secondDrawObject, UnitPoint mousePoint)
        {
            if (canvas != null && firstDrawObject != null && firstDrawObject.ObjectType == CommonEnums.EShape.Line)
            {
                UnitPoint unitPoint = ShapeHelper.GetStartPoint(firstDrawObject);
                UnitPoint endPoint = ShapeHelper.GetEndPoint(firstDrawObject);
                if (canvas is CommonCanvas wPFCommonCanvas)
                {
                    ICommand? currentCommand = wPFCommonCanvas.GetCurrentCommand();
                    if (currentCommand is not null and (EditNodeCommand or EditDrawingNodesCommand))
                    {
                        UnitPoint pointToEdit = UndoRedoHelper.GetPointToEdit(firstDrawObject.ShapeParam, firstDrawObject.PointToEdit);
                        if (pointToEdit != UnitPoint.Empty && pointToEdit != UnitPoint.Null && unitPoint.EqualsInPrecision4(pointToEdit))
                        {
                            (endPoint, unitPoint) = (unitPoint, endPoint);
                        }
                    }
                }
                if (GetLineParameter(secondDrawObject) is { } line)
                {
                    UnitPoint point = LineHelper.NearestPointOnLine(line.StartPoint, line.EndPoint, unitPoint, bool0: false);
                    return !secondDrawObject.PointInObject(canvas, point) ? UnitPoint.Empty : point;
                }
                if (secondDrawObject.ObjectType == CommonEnums.EShape.Arc)
                {
                    ArcTool arcTool = (ArcTool)secondDrawObject;
                    double double_ = LineHelper.LineAngle(arcTool.ArcParam.CenterPoint, unitPoint);
                    UnitPoint nearestRadialPoint = FindNearestRadialPoint(double_, arcTool.ArcParam.Radius, arcTool.ArcParam.CenterPoint, endPoint);
                    return !arcTool.PointInObject(canvas, nearestRadialPoint) ? UnitPoint.Empty : nearestRadialPoint;
                }
                if (secondDrawObject is not Arc3Tool arc3Tool)
                {
                    if (secondDrawObject.ObjectType == CommonEnums.EShape.Circle)
                    {
                        CircleTool circleTool = (CircleTool)secondDrawObject;
                        double double_2 = LineHelper.LineAngle(circleTool.CircleParam.CenterPoint, unitPoint);
                        return FindNearestRadialPoint(double_2, circleTool.CircleParam.Radius, circleTool.CircleParam.CenterPoint, endPoint);
                    }
                    if (secondDrawObject.ObjectType == CommonEnums.EShape.Polygon)
                    {
                        PolygonTool polygonTool = (PolygonTool)secondDrawObject;
                        List<UnitPoint> list_ = [.. polygonTool.PolygonParam.Points.Take(polygonTool.PolygonParam.Points.Length - 1)];
                        return Smethod25(list_, unitPoint, endPoint, canvas.CoOrdinateSys.GetHitWidth());
                    }
                    if (secondDrawObject.ObjectType == CommonEnums.EShape.Rectangle)
                    {
                        RectangleTool rectangleTool = (RectangleTool)secondDrawObject;
                        List<UnitPoint> unitPoints = [.. rectangleTool.GetPolylinePoints(isAllPoints: true).Distinct()];
                        return Smethod25(unitPoints, unitPoint, endPoint, canvas.CoOrdinateSys.GetHitWidth());
                    }
                    if (secondDrawObject.ObjectType == CommonEnums.EShape.PolyLine)
                    {
                        PolyLineTool polyLineTool = (PolyLineTool)secondDrawObject;
                        List<UnitPoint> otherUnitPoints = [.. polyLineTool.GetPolylinePoints(isAllPoints: true).Distinct()];
                        return Smethod25(otherUnitPoints, unitPoint, endPoint, canvas.CoOrdinateSys.GetHitWidth());
                    }
                    if (secondDrawObject.ObjectType == CommonEnums.EShape.Ellipse)
                    {
                        EllipseTool ellipseTool_ = (EllipseTool)secondDrawObject;
                        List<UnitPoint>? perpendicularPoints = EllipseHelper.GetPerpendicularPoints(ellipseTool_, unitPoint);
                        return FindNearestPoint(perpendicularPoints, mousePoint);
                    }
                    return UnitPoint.Empty;
                }
                double double_3 = LineHelper.LineAngle(arc3Tool.Arc3Param.CenterPoint, unitPoint);
                UnitPoint otherNearestRadialPoint = FindNearestRadialPoint(double_3, arc3Tool.Arc3Param.Radius, arc3Tool.Arc3Param.CenterPoint, endPoint);
                return !arc3Tool.PointInObject(canvas, otherNearestRadialPoint) ? UnitPoint.Empty : otherNearestRadialPoint;
            }
            return UnitPoint.Empty;
        }

        internal static UnitPoint FindTangentSnap(ICanvas? canvas, IDrawObject? firstDrawObject, IDrawObject secondDrawObject, UnitPoint mousePoint)
        {
            if (firstDrawObject != null && firstDrawObject.ObjectType == CommonEnums.EShape.Line)
            {
                UnitPoint unitPoint = ShapeHelper.GetStartPoint(firstDrawObject);
                if (canvas is CommonCanvas wPFCommonCanvas)
                {
                    ICommand? currentCommand = wPFCommonCanvas.GetCurrentCommand();
                    if (currentCommand is not null and (EditNodeCommand or EditDrawingNodesCommand))
                    {
                        UnitPoint pointToEdit = UndoRedoHelper.GetPointToEdit(firstDrawObject.ShapeParam, firstDrawObject.PointToEdit);
                        if (pointToEdit != UnitPoint.Empty && pointToEdit != UnitPoint.Null && unitPoint.EqualsInPrecision4(pointToEdit))
                        {
                            unitPoint = ShapeHelper.GetEndPoint(firstDrawObject);
                        }
                    }
                }
                if (secondDrawObject.ObjectType == CommonEnums.EShape.Arc)
                {
                    ArcTool arcTool = (ArcTool)secondDrawObject;
                    UnitPoint secondUnitPoint = HitUtil.TangentPointOnCircle(arcTool.ArcParam.CenterPoint, arcTool.ArcParam.Radius, unitPoint, bool0: false);
                    UnitPoint otherSecondUnitPoint = HitUtil.TangentPointOnCircle(arcTool.ArcParam.CenterPoint, arcTool.ArcParam.Radius, unitPoint, bool0: true);
                    return PointHelper.Distance(mousePoint, secondUnitPoint).LessOrEqualsInPrecision4(PointHelper.Distance(mousePoint, otherSecondUnitPoint))
                        ? secondUnitPoint
                        : otherSecondUnitPoint;
                }
                if (secondDrawObject is not Arc3Tool arc3Tool)
                {
                    if (secondDrawObject.ObjectType == CommonEnums.EShape.Circle)
                    {
                        CircleTool circleTool = (CircleTool)secondDrawObject;
                        UnitPoint thirdSecondUnitPoint = HitUtil.TangentPointOnCircle(circleTool.CircleParam.CenterPoint, circleTool.CircleParam.Radius, unitPoint, bool0: false);
                        UnitPoint fourthSecondUnitPoint = HitUtil.TangentPointOnCircle(circleTool.CircleParam.CenterPoint, circleTool.CircleParam.Radius, unitPoint, bool0: true);
                        return PointHelper.Distance(mousePoint, thirdSecondUnitPoint).LessOrEqualsInPrecision4(PointHelper.Distance(mousePoint, fourthSecondUnitPoint))
                            ? thirdSecondUnitPoint
                            : fourthSecondUnitPoint;
                    }
                    if (secondDrawObject.ObjectType == CommonEnums.EShape.Ellipse)
                    {
                        EllipseTool ellipseTool_ = (EllipseTool)secondDrawObject;
                        List<UnitPoint>? tangentPoints = EllipseHelper.GetTangentPoints(ellipseTool_, unitPoint);
                        return FindNearestPoint(tangentPoints, mousePoint);
                    }
                    return UnitPoint.Empty;
                }
                UnitPoint unitPoint6 = HitUtil.TangentPointOnCircle(arc3Tool.Arc3Param.CenterPoint, arc3Tool.Arc3Param.Radius, unitPoint, bool0: false);
                UnitPoint unitPoint7 = HitUtil.TangentPointOnCircle(arc3Tool.Arc3Param.CenterPoint, arc3Tool.Arc3Param.Radius, unitPoint, bool0: true);
                return PointHelper.Distance(mousePoint, unitPoint6).LessOrEqualsInPrecision4(PointHelper.Distance(mousePoint, unitPoint7))
                    ? unitPoint6
                    : unitPoint7;
            }
            return UnitPoint.Empty;
        }

        internal static UnitPoint FindDirectionalSnap(ICanvas? canvas, IDrawObject? firstDrawObject, IDrawObject secondDrawObject)
        {
            if (canvas == null || firstDrawObject == null)
            {
                return UnitPoint.Empty;
            }
            _ = ShapeHelper.GetStartPoint(firstDrawObject);
            UnitPoint endPoint = ShapeHelper.GetEndPoint(firstDrawObject);
            if (GetLineParameter(secondDrawObject) is { } line)
            {
                UnitPoint unitPoint = LineHelper.NearestPointOnLine(line.StartPoint, line.EndPoint, endPoint, bool0: false);
                return !secondDrawObject.PointInObject(canvas, unitPoint) ? UnitPoint.Empty : unitPoint;
            }
            if (secondDrawObject.ObjectType == CommonEnums.EShape.Arc)
            {
                ArcTool arcTool = (ArcTool)secondDrawObject;
                double double_ = LineHelper.LineAngle(arcTool.ArcParam.CenterPoint, endPoint);
                UnitPoint nearestRadialPoint = FindNearestRadialPoint(double_, arcTool.ArcParam.Radius, arcTool.ArcParam.CenterPoint, endPoint);
                return !arcTool.PointInObject(canvas, nearestRadialPoint) ? UnitPoint.Empty : nearestRadialPoint;
            }
            if (secondDrawObject is not Arc3Tool arc3Tool)
            {
                if (secondDrawObject.ObjectType == CommonEnums.EShape.Circle)
                {
                    CircleTool circleTool = (CircleTool)secondDrawObject;
                    double double_2 = LineHelper.LineAngle(circleTool.CircleParam.CenterPoint, endPoint);
                    return FindNearestRadialPoint(double_2, circleTool.CircleParam.Radius, circleTool.CircleParam.CenterPoint, endPoint);
                }
                if (secondDrawObject.ObjectType == CommonEnums.EShape.Polygon)
                {
                    PolygonTool polygonTool = (PolygonTool)secondDrawObject;
                    List<UnitPoint> list_ = [.. polygonTool.PolygonParam.Points.Take(polygonTool.PolygonParam.Points.Length - 1)];
                    return Smethod25(list_, endPoint, endPoint, canvas.CoOrdinateSys.GetHitWidth());
                }
                if (secondDrawObject.ObjectType == CommonEnums.EShape.Rectangle)
                {
                    RectangleTool rectangleTool = (RectangleTool)secondDrawObject;
                    List<UnitPoint> unitPoints = [.. rectangleTool.GetPolylinePoints(isAllPoints: true).Distinct()];
                    return Smethod25(unitPoints, endPoint, endPoint, canvas.CoOrdinateSys.GetHitWidth());
                }
                if (secondDrawObject.ObjectType == CommonEnums.EShape.PolyLine)
                {
                    PolyLineTool polyLineTool = (PolyLineTool)secondDrawObject;
                    List<UnitPoint> otherUnitPoints = [.. polyLineTool.GetPolylinePoints(isAllPoints: true).Distinct()];
                    return Smethod25(otherUnitPoints, endPoint, endPoint, canvas.CoOrdinateSys.GetHitWidth());
                }
                if (secondDrawObject.ObjectType == CommonEnums.EShape.Ellipse)
                {
                    EllipseTool ellipseTool = (EllipseTool)secondDrawObject;
                    double num = LineHelper.LineAngle(ellipseTool.EllipseParam.CenterPoint, endPoint);
                    return EllipseHelper.GetPointOnEllipse(ellipseTool, num);
                }
                return UnitPoint.Empty;
            }
            double double_3 = LineHelper.LineAngle(arc3Tool.Arc3Param.CenterPoint, endPoint);
            UnitPoint otherNearestRadialPoint = FindNearestRadialPoint(double_3, arc3Tool.Arc3Param.Radius, arc3Tool.Arc3Param.CenterPoint, endPoint);
            return !arc3Tool.PointInObject(canvas, otherNearestRadialPoint) ? UnitPoint.Empty : otherNearestRadialPoint;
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

        internal static UnitPoint FindIntersectionSnap(ICanvas canvas, IDrawObject? drawObject, IEnumerable<IDrawObject?>? drawObjects, UnitPoint mousePoint)
        {
            if (drawObject != null && !drawObjects.IsNullOrEmpty())
            {
                List<UnitPoint> list = [];
                _ = drawObject.GetBoundingRect();
                LineParameter? firstLine = GetLineParameter(drawObject);
                Arc3Tool? firstArc = drawObject as Arc3Tool;
                foreach (IDrawObject? item in drawObjects)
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
                        if (!(unitPoint == UnitPoint.Empty) && drawObject.PointInObject(canvas, unitPoint))
                        {
                            list.Add(unitPoint);
                        }
                    }
                    else if (firstLine != null && item.ObjectType == CommonEnums.EShape.Arc)
                    {
                        List<UnitPoint>? list_ = Smethod27(firstLine, (ArcTool)item);
                        list_ = Smethod42(canvas, drawObject, list_);
                        list_ = Smethod42(canvas, item, list_);
                        if (list_ != null && list_.Count != 0)
                        {
                            list.AddRange(list_);
                        }
                    }
                    else if (firstLine != null && secondArc != null)
                    {
                        List<UnitPoint>? unitPoints = Smethod28(firstLine, secondArc);
                        unitPoints = Smethod42(canvas, drawObject, unitPoints);
                        unitPoints = Smethod42(canvas, item, unitPoints);
                        if (unitPoints != null && unitPoints.Count != 0)
                        {
                            list.AddRange(unitPoints);
                        }
                    }
                    else if (firstLine != null && item.ObjectType == CommonEnums.EShape.Circle)
                    {
                        List<UnitPoint>? otherUnitPoints = Smethod29(firstLine, (CircleTool)item);
                        otherUnitPoints = Smethod42(canvas, drawObject, otherUnitPoints);
                        if (otherUnitPoints != null && otherUnitPoints.Count != 0)
                        {
                            list.AddRange(otherUnitPoints);
                        }
                    }
                    else if (firstLine != null && (item.ObjectType == CommonEnums.EShape.Rectangle || item.ObjectType == CommonEnums.EShape.Polygon || item.ObjectType == CommonEnums.EShape.PolyLine))
                    {
                        List<UnitPoint>? thirdUnitPoints = Smethod30(firstLine, item.GetPolyLine());
                        thirdUnitPoints = Smethod42(canvas, drawObject, thirdUnitPoints);
                        if (thirdUnitPoints != null && thirdUnitPoints.Count != 0)
                        {
                            list.AddRange(thirdUnitPoints);
                        }
                    }
                    else if (firstLine != null && item.ObjectType == CommonEnums.EShape.Ellipse)
                    {
                        List<UnitPoint> intersectionPoint = EllipseHelper.GetIntersectionPoint((EllipseTool)item, drawObject, bool0: false, bool1: true);
                        if (intersectionPoint != null && intersectionPoint.Count != 0)
                        {
                            list.AddRange(intersectionPoint);
                        }
                    }
                    else if (firstLine != null && item.ObjectType == CommonEnums.EShape.Spline)
                    {
                        List<UnitPoint>? lineSplineIntersections = IntersectionHelper.GetLineSplineIntersections(firstLine, (SplineTool)item);
                        if (lineSplineIntersections != null && lineSplineIntersections.Count != 0)
                        {
                            list.AddRange(lineSplineIntersections);
                        }
                    }
                    else if (drawObject.ObjectType == CommonEnums.EShape.Arc && item.ObjectType == CommonEnums.EShape.Arc)
                    {
                        List<UnitPoint>? fourthUnitPoints = Smethod31((ArcTool)drawObject, (ArcTool)item);
                        fourthUnitPoints = Smethod42(canvas, drawObject, fourthUnitPoints);
                        fourthUnitPoints = Smethod42(canvas, item, fourthUnitPoints);
                        if (fourthUnitPoints != null && fourthUnitPoints.Count != 0)
                        {
                            list.AddRange(fourthUnitPoints);
                        }
                    }
                    else if (drawObject.ObjectType == CommonEnums.EShape.Arc && secondLine != null)
                    {
                        List<UnitPoint>? list_6 = Smethod27(secondLine, (ArcTool)drawObject);
                        list_6 = Smethod42(canvas, drawObject, list_6);
                        list_6 = Smethod42(canvas, item, list_6);
                        if (list_6 != null && list_6.Count != 0)
                        {
                            list.AddRange(list_6);
                        }
                    }
                    else if (drawObject.ObjectType == CommonEnums.EShape.Arc && secondArc != null)
                    {
                        List<UnitPoint>? list_7 = Smethod32((ArcTool)drawObject, secondArc);
                        list_7 = Smethod42(canvas, drawObject, list_7);
                        list_7 = Smethod42(canvas, item, list_7);
                        if (list_7 != null && list_7.Count != 0)
                        {
                            list.AddRange(list_7);
                        }
                    }
                    else if (drawObject.ObjectType == CommonEnums.EShape.Arc && item.ObjectType == CommonEnums.EShape.Circle)
                    {
                        List<UnitPoint>? list_8 = Smethod34((ArcTool)drawObject, (CircleTool)item);
                        list_8 = Smethod42(canvas, drawObject, list_8);
                        list_8 = Smethod42(canvas, item, list_8);
                        if (list_8 != null && list_8.Count != 0)
                        {
                            list.AddRange(list_8);
                        }
                    }
                    else if (drawObject.ObjectType == CommonEnums.EShape.Arc && (item.ObjectType == CommonEnums.EShape.Rectangle || item.ObjectType == CommonEnums.EShape.Polygon || item.ObjectType == CommonEnums.EShape.PolyLine))
                    {
                        List<UnitPoint>? list_9 = Smethod36((ArcTool)drawObject, item.GetPolyLine());
                        list_9 = Smethod42(canvas, drawObject, list_9);
                        list_9 = Smethod42(canvas, item, list_9);
                        if (list_9 != null && list_9.Count != 0)
                        {
                            list.AddRange(list_9);
                        }
                    }
                    else if (drawObject.ObjectType == CommonEnums.EShape.Arc && item.ObjectType == CommonEnums.EShape.Ellipse)
                    {
                        List<UnitPoint> intersectionPoint2 = EllipseHelper.GetIntersectionPoint((EllipseTool)item, drawObject, bool0: true, bool1: true);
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
                            list_10 = Smethod42(canvas, drawObject, list_10);
                            list_10 = Smethod42(canvas, item, list_10);
                            if (list_10 != null && list_10.Count != 0)
                            {
                                list.AddRange(list_10);
                            }
                        }
                        else if (firstArc != null && item.ObjectType == CommonEnums.EShape.Arc)
                        {
                            List<UnitPoint>? list_11 = Smethod32((ArcTool)item, firstArc);
                            list_11 = Smethod42(canvas, drawObject, list_11);
                            list_11 = Smethod42(canvas, item, list_11);
                            if (list_11 != null && list_11.Count != 0)
                            {
                                list.AddRange(list_11);
                            }
                        }
                        else if (firstArc != null && item.ObjectType == CommonEnums.EShape.Circle)
                        {
                            List<UnitPoint>? list_12 = Smethod35(firstArc, (CircleTool)item);
                            list_12 = Smethod42(canvas, drawObject, list_12);
                            list_12 = Smethod42(canvas, item, list_12);
                            if (list_12 != null && list_12.Count != 0)
                            {
                                list.AddRange(list_12);
                            }
                        }
                        else if (firstArc == null || (item.ObjectType != CommonEnums.EShape.Rectangle && item.ObjectType != CommonEnums.EShape.Polygon && item.ObjectType != CommonEnums.EShape.PolyLine))
                        {
                            if (firstArc != null && item.ObjectType == CommonEnums.EShape.Ellipse)
                            {
                                List<UnitPoint> intersectionPoint3 = EllipseHelper.GetIntersectionPoint((EllipseTool)item, drawObject, bool0: true, bool1: true);
                                if (intersectionPoint3 != null && intersectionPoint3.Count != 0)
                                {
                                    list.AddRange(intersectionPoint3);
                                }
                            }
                            else if (drawObject.ObjectType == CommonEnums.EShape.Circle && item.ObjectType == CommonEnums.EShape.Circle)
                            {
                                List<UnitPoint>? list3 = Smethod40((CircleTool)drawObject, (CircleTool)item);
                                if (list3 != null && list3.Count != 0)
                                {
                                    list.AddRange(list3);
                                }
                            }
                            else if (drawObject.ObjectType == CommonEnums.EShape.Circle && secondLine != null)
                            {
                                List<UnitPoint>? list_13 = Smethod29(secondLine, (CircleTool)drawObject);
                                list_13 = Smethod42(canvas, drawObject, list_13);
                                if (list_13 != null && list_13.Count != 0)
                                {
                                    list.AddRange(list_13);
                                }
                            }
                            else if (drawObject.ObjectType == CommonEnums.EShape.Circle && item.ObjectType == CommonEnums.EShape.Arc)
                            {
                                List<UnitPoint>? list_14 = Smethod34((ArcTool)item, (CircleTool)drawObject);
                                list_14 = Smethod42(canvas, drawObject, list_14);
                                list_14 = Smethod42(canvas, item, list_14);
                                if (list_14 != null && list_14.Count != 0)
                                {
                                    list.AddRange(list_14);
                                }
                            }
                            else if (drawObject.ObjectType == CommonEnums.EShape.Circle && secondArc != null)
                            {
                                List<UnitPoint>? list_15 = Smethod35(secondArc, (CircleTool)drawObject);
                                list_15 = Smethod42(canvas, drawObject, list_15);
                                list_15 = Smethod42(canvas, item, list_15);
                                if (list_15 != null && list_15.Count != 0)
                                {
                                    list.AddRange(list_15);
                                }
                            }
                            else if (drawObject.ObjectType == CommonEnums.EShape.Circle && (item.ObjectType == CommonEnums.EShape.Rectangle || item.ObjectType == CommonEnums.EShape.Polygon || item.ObjectType == CommonEnums.EShape.PolyLine))
                            {
                                List<UnitPoint>? list_16 = Smethod38((CircleTool)drawObject, item.GetPolyLine());
                                list_16 = Smethod42(canvas, drawObject, list_16);
                                if (list_16 != null && list_16.Count != 0)
                                {
                                    list.AddRange(list_16);
                                }
                            }
                            else if (drawObject.ObjectType == CommonEnums.EShape.Circle && item.ObjectType == CommonEnums.EShape.Ellipse)
                            {
                                List<UnitPoint> intersectionPoint4 = EllipseHelper.GetIntersectionPoint((EllipseTool)item, drawObject, bool0: false, bool1: true);
                                if (intersectionPoint4 != null && intersectionPoint4.Count != 0)
                                {
                                    list.AddRange(intersectionPoint4);
                                }
                            }
                            else if ((drawObject.ObjectType != CommonEnums.EShape.Rectangle && drawObject.ObjectType != CommonEnums.EShape.Polygon && drawObject.ObjectType != CommonEnums.EShape.PolyLine) || (item.ObjectType != CommonEnums.EShape.Rectangle && item.ObjectType != CommonEnums.EShape.Polygon && item.ObjectType != CommonEnums.EShape.PolyLine))
                            {
                                if ((drawObject.ObjectType == CommonEnums.EShape.Rectangle || drawObject.ObjectType == CommonEnums.EShape.Polygon || drawObject.ObjectType == CommonEnums.EShape.PolyLine) && secondLine != null)
                                {
                                    List<UnitPoint>? list_17 = Smethod30(secondLine, drawObject.GetPolyLine());
                                    list_17 = Smethod42(canvas, drawObject, list_17);
                                    if (list_17 != null && list_17.Count != 0)
                                    {
                                        list.AddRange(list_17);
                                    }
                                }
                                else if ((drawObject.ObjectType == CommonEnums.EShape.Rectangle || drawObject.ObjectType == CommonEnums.EShape.Polygon || drawObject.ObjectType == CommonEnums.EShape.PolyLine) && item.ObjectType == CommonEnums.EShape.Arc)
                                {
                                    List<UnitPoint>? list_18 = Smethod36((ArcTool)item, drawObject.GetPolyLine());
                                    list_18 = Smethod42(canvas, drawObject, list_18);
                                    list_18 = Smethod42(canvas, item, list_18);
                                    if (list_18 != null && list_18.Count != 0)
                                    {
                                        list.AddRange(list_18);
                                    }
                                }
                                else if ((drawObject.ObjectType != CommonEnums.EShape.Rectangle && drawObject.ObjectType != CommonEnums.EShape.Polygon && drawObject.ObjectType != CommonEnums.EShape.PolyLine) || secondArc == null)
                                {
                                    if ((drawObject.ObjectType == CommonEnums.EShape.Rectangle || drawObject.ObjectType == CommonEnums.EShape.Polygon || drawObject.ObjectType == CommonEnums.EShape.PolyLine) && item.ObjectType == CommonEnums.EShape.Circle)
                                    {
                                        List<UnitPoint>? list_19 = Smethod38((CircleTool)item, drawObject.GetPolyLine());
                                        list_19 = Smethod42(canvas, drawObject, list_19);
                                        if (list_19 != null && list_19.Count != 0)
                                        {
                                            list.AddRange(list_19);
                                        }
                                    }
                                    else if ((drawObject.ObjectType == CommonEnums.EShape.Rectangle || drawObject.ObjectType == CommonEnums.EShape.Polygon || drawObject.ObjectType == CommonEnums.EShape.PolyLine) && item.ObjectType == CommonEnums.EShape.Ellipse)
                                    {
                                        List<UnitPoint> list4 = Smethod39((EllipseTool)item, drawObject.GetPolyLine(), bool_0: false, bool_1: true);
                                        if (list4 != null && list4.Count != 0)
                                        {
                                            list.AddRange(list4);
                                        }
                                    }
                                    else if (drawObject.ObjectType == CommonEnums.EShape.Ellipse && item.ObjectType == CommonEnums.EShape.Ellipse)
                                    {
                                        List<UnitPoint> intersectionPoint5 = EllipseHelper.GetIntersectionPoint((EllipseTool)drawObject, item, bool0: true, bool1: true);
                                        if (intersectionPoint5 != null && intersectionPoint5.Count != 0)
                                        {
                                            list.AddRange(intersectionPoint5);
                                        }
                                    }
                                    else if (drawObject.ObjectType == CommonEnums.EShape.Ellipse && secondLine != null)
                                    {
                                        List<UnitPoint> intersectionPoint6 = EllipseHelper.GetIntersectionPoint((EllipseTool)drawObject, item, bool0: true, bool1: false);
                                        if (intersectionPoint6 != null && intersectionPoint6.Count != 0)
                                        {
                                            list.AddRange(intersectionPoint6);
                                        }
                                    }
                                    else if (drawObject.ObjectType == CommonEnums.EShape.Ellipse && (item.ObjectType == CommonEnums.EShape.Arc || item.ObjectType == CommonEnums.EShape.Arc2 || item.ObjectType == CommonEnums.EShape.Arc3))
                                    {
                                        List<UnitPoint> intersectionPoint7 = EllipseHelper.GetIntersectionPoint((EllipseTool)drawObject, item, bool0: true, bool1: true);
                                        if (intersectionPoint7 != null && intersectionPoint7.Count != 0)
                                        {
                                            list.AddRange(intersectionPoint7);
                                        }
                                    }
                                    else if (drawObject.ObjectType == CommonEnums.EShape.Ellipse && item.ObjectType == CommonEnums.EShape.Circle)
                                    {
                                        List<UnitPoint> intersectionPoint8 = EllipseHelper.GetIntersectionPoint((EllipseTool)drawObject, item, bool0: true, bool1: false);
                                        if (intersectionPoint8 != null && intersectionPoint8.Count != 0)
                                        {
                                            list.AddRange(intersectionPoint8);
                                        }
                                    }
                                    else if (drawObject.ObjectType == CommonEnums.EShape.Ellipse && (item.ObjectType == CommonEnums.EShape.Rectangle || item.ObjectType == CommonEnums.EShape.Polygon || item.ObjectType == CommonEnums.EShape.PolyLine))
                                    {
                                        List<UnitPoint> list5 = Smethod39((EllipseTool)drawObject, item.GetPolyLine(), bool_0: true, bool_1: false);
                                        if (list5 != null && list5.Count != 0)
                                        {
                                            list.AddRange(list5);
                                        }
                                    }
                                }
                                else
                                {
                                    List<UnitPoint>? list_20 = Smethod37(secondArc, drawObject.GetPolyLine());
                                    list_20 = Smethod42(canvas, drawObject, list_20);
                                    list_20 = Smethod42(canvas, item, list_20);
                                    if (list_20 != null && list_20.Count != 0)
                                    {
                                        list.AddRange(list_20);
                                    }
                                }
                            }
                            else
                            {
                                List<UnitPoint> list6 = Smethod41(drawObject.GetPolyLine(), item.GetPolyLine());
                                if (list6 != null && list6.Count != 0)
                                {
                                    list.AddRange(list6);
                                }
                            }
                        }
                        else
                        {
                            List<UnitPoint>? list_21 = Smethod37(firstArc, item.GetPolyLine());
                            list_21 = Smethod42(canvas, drawObject, list_21);
                            list_21 = Smethod42(canvas, item, list_21);
                            if (list_21 != null && list_21.Count != 0)
                            {
                                list.AddRange(list_21);
                            }
                        }
                    }
                    else
                    {
                        List<UnitPoint>? list_22 = Smethod33(firstArc, secondArc);
                        list_22 = Smethod42(canvas, drawObject, list_22);
                        list_22 = Smethod42(canvas, item, list_22);
                        if (list_22 != null && list_22.Count != 0)
                        {
                            list.AddRange(list_22);
                        }
                    }
                }
                return FindNearestPoint(list, mousePoint);
            }
            return UnitPoint.Empty;
        }

        internal static ISnapPoint? FindNearestTrackingPoint(IReadOnlyList<ISnapPoint?>? snapPoints, UnitPoint unitPoint)
        {
            if (snapPoints.IsNullOrEmpty())
            {
                return null;
            }
            ISnapPoint? snapPoint = snapPoints[0];
            if (snapPoint == null)
            {
                return null;
            }
            double num = PointHelper.Distance(snapPoint.SnapPoint, unitPoint);
            for (int i = 1; i < snapPoints.Count; i++)
            {
                ISnapPoint? snapPoint2 = snapPoints[i];
                if (snapPoint2 != null)
                {
                    double distance = PointHelper.Distance(snapPoint2.SnapPoint, unitPoint);
                    if (distance < num)
                    {
                        num = distance;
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

        internal static UnitPoint FindNearestPoint(List<UnitPoint>? unitPoints, UnitPoint mousePoint)
        {
            if (unitPoints.IsNullOrEmpty())
            {
                return UnitPoint.Empty;
            }
            UnitPoint unitPoint = unitPoints.First();
            double num = PointHelper.Distance(unitPoint, mousePoint);
            for (int i = 1; i < unitPoints.Count; i++)
            {
                UnitPoint firstUnitPoint = unitPoints[i];
                double distance = PointHelper.Distance(firstUnitPoint, mousePoint);
                if (distance < num)
                {
                    num = distance;
                    unitPoint = firstUnitPoint;
                }
            }
            return unitPoint;
        }

        internal static UnitPoint FindNearestRadialPoint(double double_2, double radius, UnitPoint firstUnitPoint, UnitPoint secondUnitPoint)
        {
            List<UnitPoint> list = [];
            UnitPoint unitPoint = CircleHelper.PointOnCircle(firstUnitPoint, radius, double_2, bool0: true);
            if (unitPoint != UnitPoint.Empty)
            {
                list.Add(unitPoint);
            }
            unitPoint = CircleHelper.PointOnCircle(firstUnitPoint, radius, double_2 + 180.0, bool0: true);
            if (unitPoint != UnitPoint.Empty)
            {
                list.Add(unitPoint);
            }
            return list.IsNullOrEmpty()
                ? UnitPoint.Empty
                : PointHelper.Distance(secondUnitPoint, list.First()).LessOrEqualsInPrecision4(PointHelper.Distance(secondUnitPoint, list.Last()))
                ? list.First()
                : list.Last();
        }

        private static UnitPoint Smethod25(List<UnitPoint> unitPoints, UnitPoint thirdUnitPoint, UnitPoint endPoint, double pointTolerance)
        {
            if (unitPoints.IsNullOrEmpty())
            {
                return UnitPoint.Empty;
            }
            List<UnitPoint> list = [];
            for (int i = 0; i < unitPoints.Count; i++)
            {
                int nextIndex = ShapeHelper.GetNextIndex(i, unitPoints.Count);
                UnitPoint otherUnitPoint = unitPoints[i];
                UnitPoint fourthUnitPoint = unitPoints[nextIndex];
                UnitPoint unitPoint = LineHelper.NearestPointOnLine(otherUnitPoint, fourthUnitPoint, thirdUnitPoint, bool0: false);
                if (LineHelper.IsPointInLine(otherUnitPoint, fourthUnitPoint, unitPoint, pointTolerance))
                {
                    list.Add(unitPoint);
                }
            }
            return FindNearestPoint(list, endPoint);
        }

        private static UnitPoint Smethod26(LineParameter firstLine, LineParameter secondLine)
        {
            UnitPoint iP = UnitPoint.Empty;
            int num = IntersectionHelper.LineLineIntersection(firstLine, secondLine, CommonConstants.IntersectionTestTolerance, ref iP);
            return num != 1 ? UnitPoint.Empty : iP;
        }

        private static List<UnitPoint>? Smethod27(LineParameter firstLine, ArcTool arc)
        {
            List<UnitPoint> list = [];
            UnitPoint iP = UnitPoint.Empty;
            UnitPoint iP2 = UnitPoint.Empty;
            if (IntersectionHelper.ArcLineIntersection(arc.ArcParam, firstLine, ref iP, ref iP2) == 0)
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

        private static List<UnitPoint>? Smethod29(LineParameter firstLine, CircleTool circle)
        {
            List<UnitPoint> list = [];
            UnitPoint iP = UnitPoint.Empty;
            UnitPoint iP2 = UnitPoint.Empty;
            UnitPoint ciP = UnitPoint.Empty;
            UnitPoint ciP2 = UnitPoint.Empty;
            if (IntersectionHelper.CircleLineIntersection(circle.CircleParam, firstLine, ref iP, ref iP2, ref ciP, ref ciP2) == 0)
            {
                return null;
            }
            list.Add(iP);
            list.Add(iP2);
            list.Add(ciP);
            list.Add(ciP2);
            _ = list.RemoveAll(unitPoint => unitPoint == UnitPoint.Empty);
            return list;
        }

        private static List<UnitPoint> Smethod30(LineParameter firstLine, PolyLineTool polyLine)
        {
            List<UnitPoint> list = [];
            List<LineTool> lines = PolylineHelper.DividePolyLineToLines(polyLine);
            foreach (LineTool item in lines)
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

        private static List<UnitPoint>? Smethod31(ArcTool firstArc, ArcTool secondArc)
        {
            List<UnitPoint> list = [];
            UnitPoint iP = UnitPoint.Empty;
            UnitPoint iP2 = UnitPoint.Empty;
            if (IntersectionHelper.ArcArcIntersection(firstArc.ArcParam, secondArc.ArcParam, ref iP, ref iP2) == 0)
            {
                return null;
            }
            list.Add(iP);
            list.Add(iP2);
            return list;
        }

        private static List<UnitPoint>? Smethod32(ArcTool arc, Arc3Tool arc3Tool_0)
        {
            List<UnitPoint> list = [];
            UnitPoint iP = UnitPoint.Empty;
            UnitPoint iP2 = UnitPoint.Empty;
            ArcParameter arcParam = arc.ArcParam;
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

        private static List<UnitPoint>? Smethod34(ArcTool arc, CircleTool circle)
        {
            List<UnitPoint> list = [];
            UnitPoint iP = UnitPoint.Empty;
            UnitPoint iP2 = UnitPoint.Empty;
            if (IntersectionHelper.CurveCircleIntersection(arc.ArcParam.GetCurveParameter(), circle.CircleParam, CommonConstants.IntersectionTestTolerance, ref iP, ref iP2) == 0)
            {
                return null;
            }
            list.Add(iP);
            list.Add(iP2);
            return list;
        }

        private static List<UnitPoint>? Smethod35(Arc3Tool arc3Tool_0, CircleTool circle)
        {
            List<UnitPoint> list = [];
            UnitPoint iP = UnitPoint.Empty;
            UnitPoint iP2 = UnitPoint.Empty;
            if (IntersectionHelper.CurveCircleIntersection(arc3Tool_0.Arc3Param.GetArcParameter().GetCurveParameter(), circle.CircleParam, CommonConstants.IntersectionTestTolerance, ref iP, ref iP2) == 0)
            {
                return null;
            }
            list.Add(iP);
            list.Add(iP2);
            return list;
        }

        private static List<UnitPoint> Smethod36(ArcTool arc, PolyLineTool polyLine)
        {
            List<UnitPoint> list = [];
            List<LineTool> lines = PolylineHelper.DividePolyLineToLines(polyLine);
            foreach (LineTool item in lines)
            {
                UnitPoint iP = UnitPoint.Empty;
                UnitPoint iP2 = UnitPoint.Empty;
                if (IntersectionHelper.ArcLineIntersection(arc.ArcParam, item.LineParam, ref iP, ref iP2) != 0)
                {
                    list.Add(iP);
                    list.Add(iP2);
                }
            }
            return list;
        }

        private static List<UnitPoint> Smethod37(Arc3Tool arc3Tool_0, PolyLineTool polyLine)
        {
            List<UnitPoint> list = [];
            List<LineTool> lines = PolylineHelper.DividePolyLineToLines(polyLine);
            foreach (LineTool item in lines)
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

        private static List<UnitPoint> Smethod38(CircleTool circle, PolyLineTool polyLine)
        {
            List<UnitPoint> list = [];
            List<LineTool> lines = PolylineHelper.DividePolyLineToLines(polyLine);
            foreach (LineTool item in lines)
            {
                UnitPoint iP = UnitPoint.Empty;
                UnitPoint iP2 = UnitPoint.Empty;
                UnitPoint ciP = UnitPoint.Empty;
                UnitPoint ciP2 = UnitPoint.Empty;
                if (IntersectionHelper.CircleLineIntersection(circle.CircleParam, item.LineParam, ref iP, ref iP2, ref ciP, ref ciP2) != 0)
                {
                    list.Add(iP);
                    list.Add(iP2);
                    list.Add(ciP);
                    list.Add(ciP2);
                }
            }
            return list;
        }

        private static List<UnitPoint> Smethod39(EllipseTool ellipse, PolyLineTool polyLine, bool bool_0, bool bool_1)
        {
            List<UnitPoint> list = [];
            List<LineTool> lines = PolylineHelper.DividePolyLineToLines(polyLine);
            foreach (LineTool item in lines)
            {
                List<UnitPoint> intersectionPoint = EllipseHelper.GetIntersectionPoint(ellipse, item, bool_0, bool_1);
                if (!intersectionPoint.IsNullOrEmpty())
                {
                    list.AddRange(intersectionPoint);
                }
            }
            return list;
        }

        private static List<UnitPoint>? Smethod40(CircleTool firstCircle, CircleTool secondCircle)
        {
            List<UnitPoint> list = [];
            UnitPoint p = UnitPoint.Empty;
            UnitPoint p2 = UnitPoint.Empty;
            if (IntersectionHelper.CircleCircleIntersection(firstCircle.CircleParam, secondCircle.CircleParam, ref p, ref p2) == 0)
            {
                return null;
            }
            list.Add(p);
            list.Add(p2);
            return list;
        }

        private static List<UnitPoint> Smethod41(PolyLineTool firstPolyLine, PolyLineTool secondPolyLine)
        {
            List<UnitPoint> list = [];
            List<LineTool> lines = PolylineHelper.DividePolyLineToLines(firstPolyLine);
            List<LineTool> otherLines = PolylineHelper.DividePolyLineToLines(secondPolyLine);
            foreach (LineTool item in lines)
            {
                foreach (LineTool line in otherLines)
                {
                    UnitPoint iP = UnitPoint.Empty;
                    int num = IntersectionHelper.LineLineIntersection(item.LineParam, line.LineParam, CommonConstants.IntersectionTestTolerance, ref iP);
                    if (num == 1)
                    {
                        list.Add(iP);
                    }
                }
            }
            return list;
        }

        private static List<UnitPoint>? Smethod42(ICanvas canvas, IDrawObject drawObject, List<UnitPoint>? unitPoints)
        {
            if (unitPoints.IsNullOrEmpty())
            {
                return null;
            }
            unitPoints = [.. unitPoints.Distinct()];
            foreach (UnitPoint item in unitPoints.ToList())
            {
                if (!drawObject.PointInObject(canvas, item))
                {
                    _ = unitPoints.Remove(item);
                }
            }
            return unitPoints;
        }

    }
}
