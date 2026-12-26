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
                    UnitPoint point = LineHelper.NearestPointOnLine(line.StartPoint, line.EndPoint, unitPoint, isUnbounded: false);
                    return !secondDrawObject.PointInObject(canvas, point) ? UnitPoint.Empty : point;
                }
                if (secondDrawObject.ObjectType == CommonEnums.EShape.Arc)
                {
                    ArcTool arcTool = (ArcTool)secondDrawObject;
                    double otherAngle = LineHelper.LineAngle(arcTool.ArcParam.CenterPoint, unitPoint);
                    UnitPoint nearestRadialPoint = FindNearestRadialPoint(otherAngle, arcTool.ArcParam.Radius, arcTool.ArcParam.CenterPoint, endPoint);
                    return !arcTool.PointInObject(canvas, nearestRadialPoint) ? UnitPoint.Empty : nearestRadialPoint;
                }
                if (secondDrawObject is not Arc3Tool arc3Tool)
                {
                    if (secondDrawObject.ObjectType == CommonEnums.EShape.Circle)
                    {
                        CircleTool circleTool = (CircleTool)secondDrawObject;
                        double radialAngle = LineHelper.LineAngle(circleTool.CircleParam.CenterPoint, unitPoint);
                        return FindNearestRadialPoint(radialAngle, circleTool.CircleParam.Radius, circleTool.CircleParam.CenterPoint, endPoint);
                    }
                    if (secondDrawObject.ObjectType == CommonEnums.EShape.Polygon)
                    {
                        PolygonTool polygonTool = (PolygonTool)secondDrawObject;
                        List<UnitPoint> points = [.. polygonTool.PolygonParam.Points.Take(polygonTool.PolygonParam.Points.Length - 1)];
                        return NearestPointOnPolygon(points, unitPoint, endPoint, canvas.CoOrdinateSys.GetHitWidth());
                    }
                    if (secondDrawObject.ObjectType == CommonEnums.EShape.Rectangle)
                    {
                        RectangleTool rectangleTool = (RectangleTool)secondDrawObject;
                        List<UnitPoint> unitPoints = [.. rectangleTool.GetPolylinePoints(isAllPoints: true).Distinct()];
                        return NearestPointOnPolygon(unitPoints, unitPoint, endPoint, canvas.CoOrdinateSys.GetHitWidth());
                    }
                    if (secondDrawObject.ObjectType == CommonEnums.EShape.PolyLine)
                    {
                        PolyLineTool polyLineTool = (PolyLineTool)secondDrawObject;
                        List<UnitPoint> otherUnitPoints = [.. polyLineTool.GetPolylinePoints(isAllPoints: true).Distinct()];
                        return NearestPointOnPolygon(otherUnitPoints, unitPoint, endPoint, canvas.CoOrdinateSys.GetHitWidth());
                    }
                    if (secondDrawObject.ObjectType == CommonEnums.EShape.Ellipse)
                    {
                        EllipseTool ellipseTool = (EllipseTool)secondDrawObject;
                        List<UnitPoint>? perpendicularPoints = EllipseHelper.GetPerpendicularPoints(ellipseTool, unitPoint);
                        return FindNearestPoint(perpendicularPoints, mousePoint);
                    }
                    return UnitPoint.Empty;
                }
                double angle = LineHelper.LineAngle(arc3Tool.Arc3Param.CenterPoint, unitPoint);
                UnitPoint otherNearestRadialPoint = FindNearestRadialPoint(angle, arc3Tool.Arc3Param.Radius, arc3Tool.Arc3Param.CenterPoint, endPoint);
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
                    UnitPoint secondUnitPoint = HitUtil.TangentPointOnCircle(arcTool.ArcParam.CenterPoint, arcTool.ArcParam.Radius, unitPoint, isClockwise: false);
                    UnitPoint otherSecondUnitPoint = HitUtil.TangentPointOnCircle(arcTool.ArcParam.CenterPoint, arcTool.ArcParam.Radius, unitPoint, isClockwise: true);
                    return PointHelper.Distance(mousePoint, secondUnitPoint).LessOrEqualsInPrecision4(PointHelper.Distance(mousePoint, otherSecondUnitPoint))
                        ? secondUnitPoint
                        : otherSecondUnitPoint;
                }
                if (secondDrawObject is not Arc3Tool arc3Tool)
                {
                    if (secondDrawObject.ObjectType == CommonEnums.EShape.Circle)
                    {
                        CircleTool circleTool = (CircleTool)secondDrawObject;
                        UnitPoint thirdSecondUnitPoint = HitUtil.TangentPointOnCircle(circleTool.CircleParam.CenterPoint, circleTool.CircleParam.Radius, unitPoint, isClockwise: false);
                        UnitPoint fourthSecondUnitPoint = HitUtil.TangentPointOnCircle(circleTool.CircleParam.CenterPoint, circleTool.CircleParam.Radius, unitPoint, isClockwise: true);
                        return PointHelper.Distance(mousePoint, thirdSecondUnitPoint).LessOrEqualsInPrecision4(PointHelper.Distance(mousePoint, fourthSecondUnitPoint))
                            ? thirdSecondUnitPoint
                            : fourthSecondUnitPoint;
                    }
                    if (secondDrawObject.ObjectType == CommonEnums.EShape.Ellipse)
                    {
                        EllipseTool ellipseTool = (EllipseTool)secondDrawObject;
                        List<UnitPoint>? tangentPoints = EllipseHelper.GetTangentPoints(ellipseTool, unitPoint);
                        return FindNearestPoint(tangentPoints, mousePoint);
                    }
                    return UnitPoint.Empty;
                }
                UnitPoint tangentPoint = HitUtil.TangentPointOnCircle(arc3Tool.Arc3Param.CenterPoint, arc3Tool.Arc3Param.Radius, unitPoint, isClockwise: false);
                UnitPoint otherTangentPoint = HitUtil.TangentPointOnCircle(arc3Tool.Arc3Param.CenterPoint, arc3Tool.Arc3Param.Radius, unitPoint, isClockwise: true);
                return PointHelper.Distance(mousePoint, tangentPoint).LessOrEqualsInPrecision4(PointHelper.Distance(mousePoint, otherTangentPoint))
                    ? tangentPoint
                    : otherTangentPoint;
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
                UnitPoint unitPoint = LineHelper.NearestPointOnLine(line.StartPoint, line.EndPoint, endPoint, isUnbounded: false);
                return !secondDrawObject.PointInObject(canvas, unitPoint) ? UnitPoint.Empty : unitPoint;
            }
            if (secondDrawObject.ObjectType == CommonEnums.EShape.Arc)
            {
                ArcTool arcTool = (ArcTool)secondDrawObject;
                double otherAngle = LineHelper.LineAngle(arcTool.ArcParam.CenterPoint, endPoint);
                UnitPoint nearestRadialPoint = FindNearestRadialPoint(otherAngle, arcTool.ArcParam.Radius, arcTool.ArcParam.CenterPoint, endPoint);
                return !arcTool.PointInObject(canvas, nearestRadialPoint) ? UnitPoint.Empty : nearestRadialPoint;
            }
            if (secondDrawObject is not Arc3Tool arc3Tool)
            {
                if (secondDrawObject.ObjectType == CommonEnums.EShape.Circle)
                {
                    CircleTool circleTool = (CircleTool)secondDrawObject;
                    double radialAngle = LineHelper.LineAngle(circleTool.CircleParam.CenterPoint, endPoint);
                    return FindNearestRadialPoint(radialAngle, circleTool.CircleParam.Radius, circleTool.CircleParam.CenterPoint, endPoint);
                }
                if (secondDrawObject.ObjectType == CommonEnums.EShape.Polygon)
                {
                    PolygonTool polygonTool = (PolygonTool)secondDrawObject;
                    List<UnitPoint> points = [.. polygonTool.PolygonParam.Points.Take(polygonTool.PolygonParam.Points.Length - 1)];
                    return NearestPointOnPolygon(points, endPoint, endPoint, canvas.CoOrdinateSys.GetHitWidth());
                }
                if (secondDrawObject.ObjectType == CommonEnums.EShape.Rectangle)
                {
                    RectangleTool rectangleTool = (RectangleTool)secondDrawObject;
                    List<UnitPoint> unitPoints = [.. rectangleTool.GetPolylinePoints(isAllPoints: true).Distinct()];
                    return NearestPointOnPolygon(unitPoints, endPoint, endPoint, canvas.CoOrdinateSys.GetHitWidth());
                }
                if (secondDrawObject.ObjectType == CommonEnums.EShape.PolyLine)
                {
                    PolyLineTool polyLineTool = (PolyLineTool)secondDrawObject;
                    List<UnitPoint> otherUnitPoints = [.. polyLineTool.GetPolylinePoints(isAllPoints: true).Distinct()];
                    return NearestPointOnPolygon(otherUnitPoints, endPoint, endPoint, canvas.CoOrdinateSys.GetHitWidth());
                }
                if (secondDrawObject.ObjectType == CommonEnums.EShape.Ellipse)
                {
                    EllipseTool ellipseTool = (EllipseTool)secondDrawObject;
                    double num = LineHelper.LineAngle(ellipseTool.EllipseParam.CenterPoint, endPoint);
                    return EllipseHelper.GetPointOnEllipse(ellipseTool, num);
                }
                return UnitPoint.Empty;
            }
            double angle = LineHelper.LineAngle(arc3Tool.Arc3Param.CenterPoint, endPoint);
            UnitPoint otherNearestRadialPoint = FindNearestRadialPoint(angle, arc3Tool.Arc3Param.Radius, arc3Tool.Arc3Param.CenterPoint, endPoint);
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
                        UnitPoint unitPoint = LineLinePoint(firstLine, secondLine);
                        if (!(unitPoint == UnitPoint.Empty) && drawObject.PointInObject(canvas, unitPoint))
                        {
                            list.Add(unitPoint);
                        }
                    }
                    else if (firstLine != null && item.ObjectType == CommonEnums.EShape.Arc)
                    {
                        List<UnitPoint>? points = LineArcPoints(firstLine, (ArcTool)item);
                        points = KeepPointsOnShape(canvas, drawObject, points);
                        points = KeepPointsOnShape(canvas, item, points);
                        if (points != null && points.Count != 0)
                        {
                            list.AddRange(points);
                        }
                    }
                    else if (firstLine != null && secondArc != null)
                    {
                        List<UnitPoint>? unitPoints = LineArc3Points(firstLine, secondArc);
                        unitPoints = KeepPointsOnShape(canvas, drawObject, unitPoints);
                        unitPoints = KeepPointsOnShape(canvas, item, unitPoints);
                        if (unitPoints != null && unitPoints.Count != 0)
                        {
                            list.AddRange(unitPoints);
                        }
                    }
                    else if (firstLine != null && item.ObjectType == CommonEnums.EShape.Circle)
                    {
                        List<UnitPoint>? otherUnitPoints = LineCirclePoints(firstLine, (CircleTool)item);
                        otherUnitPoints = KeepPointsOnShape(canvas, drawObject, otherUnitPoints);
                        if (otherUnitPoints != null && otherUnitPoints.Count != 0)
                        {
                            list.AddRange(otherUnitPoints);
                        }
                    }
                    else if (firstLine != null && (item.ObjectType == CommonEnums.EShape.Rectangle || item.ObjectType == CommonEnums.EShape.Polygon || item.ObjectType == CommonEnums.EShape.PolyLine))
                    {
                        List<UnitPoint>? thirdUnitPoints = LinePolyLinePoints(firstLine, item.GetPolyLine());
                        thirdUnitPoints = KeepPointsOnShape(canvas, drawObject, thirdUnitPoints);
                        if (thirdUnitPoints != null && thirdUnitPoints.Count != 0)
                        {
                            list.AddRange(thirdUnitPoints);
                        }
                    }
                    else if (firstLine != null && item.ObjectType == CommonEnums.EShape.Ellipse)
                    {
                        List<UnitPoint> intersectionPoint = EllipseHelper.GetIntersectionPoint((EllipseTool)item, drawObject, onEllipseOnly: false, onShapeOnly: true);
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
                        List<UnitPoint>? fourthUnitPoints = ArcArcPoints((ArcTool)drawObject, (ArcTool)item);
                        fourthUnitPoints = KeepPointsOnShape(canvas, drawObject, fourthUnitPoints);
                        fourthUnitPoints = KeepPointsOnShape(canvas, item, fourthUnitPoints);
                        if (fourthUnitPoints != null && fourthUnitPoints.Count != 0)
                        {
                            list.AddRange(fourthUnitPoints);
                        }
                    }
                    else if (drawObject.ObjectType == CommonEnums.EShape.Arc && secondLine != null)
                    {
                        List<UnitPoint>? points = LineArcPoints(secondLine, (ArcTool)drawObject);
                        points = KeepPointsOnShape(canvas, drawObject, points);
                        points = KeepPointsOnShape(canvas, item, points);
                        if (points != null && points.Count != 0)
                        {
                            list.AddRange(points);
                        }
                    }
                    else if (drawObject.ObjectType == CommonEnums.EShape.Arc && secondArc != null)
                    {
                        List<UnitPoint>? points = ArcArc3Points((ArcTool)drawObject, secondArc);
                        points = KeepPointsOnShape(canvas, drawObject, points);
                        points = KeepPointsOnShape(canvas, item, points);
                        if (points != null && points.Count != 0)
                        {
                            list.AddRange(points);
                        }
                    }
                    else if (drawObject.ObjectType == CommonEnums.EShape.Arc && item.ObjectType == CommonEnums.EShape.Circle)
                    {
                        List<UnitPoint>? points = ArcCirclePoints((ArcTool)drawObject, (CircleTool)item);
                        points = KeepPointsOnShape(canvas, drawObject, points);
                        points = KeepPointsOnShape(canvas, item, points);
                        if (points != null && points.Count != 0)
                        {
                            list.AddRange(points);
                        }
                    }
                    else if (drawObject.ObjectType == CommonEnums.EShape.Arc && (item.ObjectType == CommonEnums.EShape.Rectangle || item.ObjectType == CommonEnums.EShape.Polygon || item.ObjectType == CommonEnums.EShape.PolyLine))
                    {
                        List<UnitPoint>? points = ArcPolyLinePoints((ArcTool)drawObject, item.GetPolyLine());
                        points = KeepPointsOnShape(canvas, drawObject, points);
                        points = KeepPointsOnShape(canvas, item, points);
                        if (points != null && points.Count != 0)
                        {
                            list.AddRange(points);
                        }
                    }
                    else if (drawObject.ObjectType == CommonEnums.EShape.Arc && item.ObjectType == CommonEnums.EShape.Ellipse)
                    {
                        List<UnitPoint> otherIntersectionPoint = EllipseHelper.GetIntersectionPoint((EllipseTool)item, drawObject, onEllipseOnly: true, onShapeOnly: true);
                        if (otherIntersectionPoint != null && otherIntersectionPoint.Count != 0)
                        {
                            list.AddRange(otherIntersectionPoint);
                        }
                    }
                    else if (firstArc == null || secondArc == null)
                    {
                        if (firstArc != null && secondLine != null)
                        {
                            List<UnitPoint>? points = LineArc3Points(secondLine, firstArc);
                            points = KeepPointsOnShape(canvas, drawObject, points);
                            points = KeepPointsOnShape(canvas, item, points);
                            if (points != null && points.Count != 0)
                            {
                                list.AddRange(points);
                            }
                        }
                        else if (firstArc != null && item.ObjectType == CommonEnums.EShape.Arc)
                        {
                            List<UnitPoint>? points = ArcArc3Points((ArcTool)item, firstArc);
                            points = KeepPointsOnShape(canvas, drawObject, points);
                            points = KeepPointsOnShape(canvas, item, points);
                            if (points != null && points.Count != 0)
                            {
                                list.AddRange(points);
                            }
                        }
                        else if (firstArc != null && item.ObjectType == CommonEnums.EShape.Circle)
                        {
                            List<UnitPoint>? points = Arc3CirclePoints(firstArc, (CircleTool)item);
                            points = KeepPointsOnShape(canvas, drawObject, points);
                            points = KeepPointsOnShape(canvas, item, points);
                            if (points != null && points.Count != 0)
                            {
                                list.AddRange(points);
                            }
                        }
                        else if (firstArc == null || (item.ObjectType != CommonEnums.EShape.Rectangle && item.ObjectType != CommonEnums.EShape.Polygon && item.ObjectType != CommonEnums.EShape.PolyLine))
                        {
                            if (firstArc != null && item.ObjectType == CommonEnums.EShape.Ellipse)
                            {
                                List<UnitPoint> secondIntersectionPoint = EllipseHelper.GetIntersectionPoint((EllipseTool)item, drawObject, onEllipseOnly: true, onShapeOnly: true);
                                if (secondIntersectionPoint != null && secondIntersectionPoint.Count != 0)
                                {
                                    list.AddRange(secondIntersectionPoint);
                                }
                            }
                            else if (drawObject.ObjectType == CommonEnums.EShape.Circle && item.ObjectType == CommonEnums.EShape.Circle)
                            {
                                List<UnitPoint>? circlePoints = CircleCirclePoints((CircleTool)drawObject, (CircleTool)item);
                                if (circlePoints != null && circlePoints.Count != 0)
                                {
                                    list.AddRange(circlePoints);
                                }
                            }
                            else if (drawObject.ObjectType == CommonEnums.EShape.Circle && secondLine != null)
                            {
                                List<UnitPoint>? points = LineCirclePoints(secondLine, (CircleTool)drawObject);
                                points = KeepPointsOnShape(canvas, drawObject, points);
                                if (points != null && points.Count != 0)
                                {
                                    list.AddRange(points);
                                }
                            }
                            else if (drawObject.ObjectType == CommonEnums.EShape.Circle && item.ObjectType == CommonEnums.EShape.Arc)
                            {
                                List<UnitPoint>? points = ArcCirclePoints((ArcTool)item, (CircleTool)drawObject);
                                points = KeepPointsOnShape(canvas, drawObject, points);
                                points = KeepPointsOnShape(canvas, item, points);
                                if (points != null && points.Count != 0)
                                {
                                    list.AddRange(points);
                                }
                            }
                            else if (drawObject.ObjectType == CommonEnums.EShape.Circle && secondArc != null)
                            {
                                List<UnitPoint>? points = Arc3CirclePoints(secondArc, (CircleTool)drawObject);
                                points = KeepPointsOnShape(canvas, drawObject, points);
                                points = KeepPointsOnShape(canvas, item, points);
                                if (points != null && points.Count != 0)
                                {
                                    list.AddRange(points);
                                }
                            }
                            else if (drawObject.ObjectType == CommonEnums.EShape.Circle && (item.ObjectType == CommonEnums.EShape.Rectangle || item.ObjectType == CommonEnums.EShape.Polygon || item.ObjectType == CommonEnums.EShape.PolyLine))
                            {
                                List<UnitPoint>? points = CirclePolyLinePoints((CircleTool)drawObject, item.GetPolyLine());
                                points = KeepPointsOnShape(canvas, drawObject, points);
                                if (points != null && points.Count != 0)
                                {
                                    list.AddRange(points);
                                }
                            }
                            else if (drawObject.ObjectType == CommonEnums.EShape.Circle && item.ObjectType == CommonEnums.EShape.Ellipse)
                            {
                                List<UnitPoint> thirdIntersectionPoint = EllipseHelper.GetIntersectionPoint((EllipseTool)item, drawObject, onEllipseOnly: false, onShapeOnly: true);
                                if (thirdIntersectionPoint != null && thirdIntersectionPoint.Count != 0)
                                {
                                    list.AddRange(thirdIntersectionPoint);
                                }
                            }
                            else if ((drawObject.ObjectType != CommonEnums.EShape.Rectangle && drawObject.ObjectType != CommonEnums.EShape.Polygon && drawObject.ObjectType != CommonEnums.EShape.PolyLine) || (item.ObjectType != CommonEnums.EShape.Rectangle && item.ObjectType != CommonEnums.EShape.Polygon && item.ObjectType != CommonEnums.EShape.PolyLine))
                            {
                                if ((drawObject.ObjectType == CommonEnums.EShape.Rectangle || drawObject.ObjectType == CommonEnums.EShape.Polygon || drawObject.ObjectType == CommonEnums.EShape.PolyLine) && secondLine != null)
                                {
                                    List<UnitPoint>? points = LinePolyLinePoints(secondLine, drawObject.GetPolyLine());
                                    points = KeepPointsOnShape(canvas, drawObject, points);
                                    if (points != null && points.Count != 0)
                                    {
                                        list.AddRange(points);
                                    }
                                }
                                else if ((drawObject.ObjectType == CommonEnums.EShape.Rectangle || drawObject.ObjectType == CommonEnums.EShape.Polygon || drawObject.ObjectType == CommonEnums.EShape.PolyLine) && item.ObjectType == CommonEnums.EShape.Arc)
                                {
                                    List<UnitPoint>? points = ArcPolyLinePoints((ArcTool)item, drawObject.GetPolyLine());
                                    points = KeepPointsOnShape(canvas, drawObject, points);
                                    points = KeepPointsOnShape(canvas, item, points);
                                    if (points != null && points.Count != 0)
                                    {
                                        list.AddRange(points);
                                    }
                                }
                                else if ((drawObject.ObjectType != CommonEnums.EShape.Rectangle && drawObject.ObjectType != CommonEnums.EShape.Polygon && drawObject.ObjectType != CommonEnums.EShape.PolyLine) || secondArc == null)
                                {
                                    if ((drawObject.ObjectType == CommonEnums.EShape.Rectangle || drawObject.ObjectType == CommonEnums.EShape.Polygon || drawObject.ObjectType == CommonEnums.EShape.PolyLine) && item.ObjectType == CommonEnums.EShape.Circle)
                                    {
                                        List<UnitPoint>? points = CirclePolyLinePoints((CircleTool)item, drawObject.GetPolyLine());
                                        points = KeepPointsOnShape(canvas, drawObject, points);
                                        if (points != null && points.Count != 0)
                                        {
                                            list.AddRange(points);
                                        }
                                    }
                                    else if ((drawObject.ObjectType == CommonEnums.EShape.Rectangle || drawObject.ObjectType == CommonEnums.EShape.Polygon || drawObject.ObjectType == CommonEnums.EShape.PolyLine) && item.ObjectType == CommonEnums.EShape.Ellipse)
                                    {
                                        List<UnitPoint> itemEllipsePoints = EllipsePolyLinePoints((EllipseTool)item, drawObject.GetPolyLine(), onEllipseOnly: false, onShapeOnly: true);
                                        if (itemEllipsePoints != null && itemEllipsePoints.Count != 0)
                                        {
                                            list.AddRange(itemEllipsePoints);
                                        }
                                    }
                                    else if (drawObject.ObjectType == CommonEnums.EShape.Ellipse && item.ObjectType == CommonEnums.EShape.Ellipse)
                                    {
                                        List<UnitPoint> fourthIntersectionPoint = EllipseHelper.GetIntersectionPoint((EllipseTool)drawObject, item, onEllipseOnly: true, onShapeOnly: true);
                                        if (fourthIntersectionPoint != null && fourthIntersectionPoint.Count != 0)
                                        {
                                            list.AddRange(fourthIntersectionPoint);
                                        }
                                    }
                                    else if (drawObject.ObjectType == CommonEnums.EShape.Ellipse && secondLine != null)
                                    {
                                        List<UnitPoint> fifthIntersectionPoint = EllipseHelper.GetIntersectionPoint((EllipseTool)drawObject, item, onEllipseOnly: true, onShapeOnly: false);
                                        if (fifthIntersectionPoint != null && fifthIntersectionPoint.Count != 0)
                                        {
                                            list.AddRange(fifthIntersectionPoint);
                                        }
                                    }
                                    else if (drawObject.ObjectType == CommonEnums.EShape.Ellipse && (item.ObjectType == CommonEnums.EShape.Arc || item.ObjectType == CommonEnums.EShape.Arc2 || item.ObjectType == CommonEnums.EShape.Arc3))
                                    {
                                        List<UnitPoint> sixthIntersectionPoint = EllipseHelper.GetIntersectionPoint((EllipseTool)drawObject, item, onEllipseOnly: true, onShapeOnly: true);
                                        if (sixthIntersectionPoint != null && sixthIntersectionPoint.Count != 0)
                                        {
                                            list.AddRange(sixthIntersectionPoint);
                                        }
                                    }
                                    else if (drawObject.ObjectType == CommonEnums.EShape.Ellipse && item.ObjectType == CommonEnums.EShape.Circle)
                                    {
                                        List<UnitPoint> seventhIntersectionPoint = EllipseHelper.GetIntersectionPoint((EllipseTool)drawObject, item, onEllipseOnly: true, onShapeOnly: false);
                                        if (seventhIntersectionPoint != null && seventhIntersectionPoint.Count != 0)
                                        {
                                            list.AddRange(seventhIntersectionPoint);
                                        }
                                    }
                                    else if (drawObject.ObjectType == CommonEnums.EShape.Ellipse && (item.ObjectType == CommonEnums.EShape.Rectangle || item.ObjectType == CommonEnums.EShape.Polygon || item.ObjectType == CommonEnums.EShape.PolyLine))
                                    {
                                        List<UnitPoint> objectEllipsePoints = EllipsePolyLinePoints((EllipseTool)drawObject, item.GetPolyLine(), onEllipseOnly: true, onShapeOnly: false);
                                        if (objectEllipsePoints != null && objectEllipsePoints.Count != 0)
                                        {
                                            list.AddRange(objectEllipsePoints);
                                        }
                                    }
                                }
                                else
                                {
                                    List<UnitPoint>? points = Arc3PolyLinePoints(secondArc, drawObject.GetPolyLine());
                                    points = KeepPointsOnShape(canvas, drawObject, points);
                                    points = KeepPointsOnShape(canvas, item, points);
                                    if (points != null && points.Count != 0)
                                    {
                                        list.AddRange(points);
                                    }
                                }
                            }
                            else
                            {
                                List<UnitPoint> polylinePoints = PolyLinePolyLinePoints(drawObject.GetPolyLine(), item.GetPolyLine());
                                if (polylinePoints != null && polylinePoints.Count != 0)
                                {
                                    list.AddRange(polylinePoints);
                                }
                            }
                        }
                        else
                        {
                            List<UnitPoint>? points = Arc3PolyLinePoints(firstArc, item.GetPolyLine());
                            points = KeepPointsOnShape(canvas, drawObject, points);
                            points = KeepPointsOnShape(canvas, item, points);
                            if (points != null && points.Count != 0)
                            {
                                list.AddRange(points);
                            }
                        }
                    }
                    else
                    {
                        List<UnitPoint>? points = Arc3Arc3Points(firstArc, secondArc);
                        points = KeepPointsOnShape(canvas, drawObject, points);
                        points = KeepPointsOnShape(canvas, item, points);
                        if (points != null && points.Count != 0)
                        {
                            list.AddRange(points);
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
                ISnapPoint? otherSnapPoint = snapPoints[i];
                if (otherSnapPoint != null)
                {
                    double distance = PointHelper.Distance(otherSnapPoint.SnapPoint, unitPoint);
                    if (distance < num)
                    {
                        num = distance;
                        snapPoint = otherSnapPoint;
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

        internal static UnitPoint FindNearestRadialPoint(double angle, double radius, UnitPoint firstUnitPoint, UnitPoint secondUnitPoint)
        {
            List<UnitPoint> list = [];
            UnitPoint unitPoint = CircleHelper.PointOnCircle(firstUnitPoint, radius, angle, isDegrees: true);
            if (unitPoint != UnitPoint.Empty)
            {
                list.Add(unitPoint);
            }
            unitPoint = CircleHelper.PointOnCircle(firstUnitPoint, radius, angle + 180.0, isDegrees: true);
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

        private static UnitPoint NearestPointOnPolygon(List<UnitPoint> unitPoints, UnitPoint thirdUnitPoint, UnitPoint endPoint, double pointTolerance)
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
                UnitPoint unitPoint = LineHelper.NearestPointOnLine(otherUnitPoint, fourthUnitPoint, thirdUnitPoint, isUnbounded: false);
                if (LineHelper.IsPointInLine(otherUnitPoint, fourthUnitPoint, unitPoint, pointTolerance))
                {
                    list.Add(unitPoint);
                }
            }
            return FindNearestPoint(list, endPoint);
        }

        private static UnitPoint LineLinePoint(LineParameter firstLine, LineParameter secondLine)
        {
            UnitPoint iP = UnitPoint.Empty;
            int num = IntersectionHelper.LineLineIntersection(firstLine, secondLine, CommonConstants.IntersectionTestTolerance, ref iP);
            return num != 1 ? UnitPoint.Empty : iP;
        }

        private static List<UnitPoint>? LineArcPoints(LineParameter firstLine, ArcTool arc)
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

        private static List<UnitPoint>? LineArc3Points(LineParameter firstLine, Arc3Tool arc)
        {
            List<UnitPoint> list = [];
            UnitPoint iP = UnitPoint.Empty;
            UnitPoint iP2 = UnitPoint.Empty;
            ArcParameter arcParameter = arc.Arc3Param.GetArcParameter();
            if (IntersectionHelper.ArcLineIntersection(arcParameter, firstLine, ref iP, ref iP2) == 0)
            {
                return null;
            }
            list.Add(iP);
            list.Add(iP2);
            return list;
        }

        private static List<UnitPoint>? LineCirclePoints(LineParameter firstLine, CircleTool circle)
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

        private static List<UnitPoint> LinePolyLinePoints(LineParameter firstLine, PolyLineTool polyLine)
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

        private static List<UnitPoint>? ArcArcPoints(ArcTool firstArc, ArcTool secondArc)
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

        private static List<UnitPoint>? ArcArc3Points(ArcTool arc, Arc3Tool otherArc)
        {
            List<UnitPoint> list = [];
            UnitPoint iP = UnitPoint.Empty;
            UnitPoint iP2 = UnitPoint.Empty;
            ArcParameter arcParam = arc.ArcParam;
            ArcParameter arcParameter = otherArc.Arc3Param.GetArcParameter();
            if (IntersectionHelper.ArcArcIntersection(arcParam, arcParameter, ref iP, ref iP2) == 0)
            {
                return null;
            }
            list.Add(iP);
            list.Add(iP2);
            return list;
        }

        private static List<UnitPoint>? Arc3Arc3Points(Arc3Tool arc, Arc3Tool secondArc)
        {
            List<UnitPoint> list = [];
            UnitPoint iP = UnitPoint.Empty;
            UnitPoint iP2 = UnitPoint.Empty;
            ArcParameter arcParameter = arc.Arc3Param.GetArcParameter();
            ArcParameter otherArcParameter = secondArc.Arc3Param.GetArcParameter();
            if (IntersectionHelper.ArcArcIntersection(arcParameter, otherArcParameter, ref iP, ref iP2) == 0)
            {
                return null;
            }
            list.Add(iP);
            list.Add(iP2);
            return list;
        }

        private static List<UnitPoint>? ArcCirclePoints(ArcTool arc, CircleTool circle)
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

        private static List<UnitPoint>? Arc3CirclePoints(Arc3Tool arc, CircleTool circle)
        {
            List<UnitPoint> list = [];
            UnitPoint iP = UnitPoint.Empty;
            UnitPoint iP2 = UnitPoint.Empty;
            if (IntersectionHelper.CurveCircleIntersection(arc.Arc3Param.GetArcParameter().GetCurveParameter(), circle.CircleParam, CommonConstants.IntersectionTestTolerance, ref iP, ref iP2) == 0)
            {
                return null;
            }
            list.Add(iP);
            list.Add(iP2);
            return list;
        }

        private static List<UnitPoint> ArcPolyLinePoints(ArcTool arc, PolyLineTool polyLine)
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

        private static List<UnitPoint> Arc3PolyLinePoints(Arc3Tool arc, PolyLineTool polyLine)
        {
            List<UnitPoint> list = [];
            List<LineTool> lines = PolylineHelper.DividePolyLineToLines(polyLine);
            foreach (LineTool item in lines)
            {
                UnitPoint iP = UnitPoint.Empty;
                UnitPoint iP2 = UnitPoint.Empty;
                if (IntersectionHelper.ArcLineIntersection(arc.Arc3Param.GetArcParameter(), item.LineParam, ref iP, ref iP2) != 0)
                {
                    list.Add(iP);
                    list.Add(iP2);
                }
            }
            return list;
        }

        private static List<UnitPoint> CirclePolyLinePoints(CircleTool circle, PolyLineTool polyLine)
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

        private static List<UnitPoint> EllipsePolyLinePoints(EllipseTool ellipse, PolyLineTool polyLine, bool onEllipseOnly, bool onShapeOnly)
        {
            List<UnitPoint> list = [];
            List<LineTool> lines = PolylineHelper.DividePolyLineToLines(polyLine);
            foreach (LineTool item in lines)
            {
                List<UnitPoint> intersectionPoint = EllipseHelper.GetIntersectionPoint(ellipse, item, onEllipseOnly, onShapeOnly);
                if (!intersectionPoint.IsNullOrEmpty())
                {
                    list.AddRange(intersectionPoint);
                }
            }
            return list;
        }

        private static List<UnitPoint>? CircleCirclePoints(CircleTool firstCircle, CircleTool secondCircle)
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

        private static List<UnitPoint> PolyLinePolyLinePoints(PolyLineTool firstPolyLine, PolyLineTool secondPolyLine)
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

        private static List<UnitPoint>? KeepPointsOnShape(ICanvas canvas, IDrawObject drawObject, List<UnitPoint>? unitPoints)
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
