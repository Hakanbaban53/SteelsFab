using SteelsFab.CadCam.CAM.Bevel;
using SteelsFab.CadCam.CAM.Parts;
using SteelsFab.CadCam.CAM.Toolpaths;
using SteelsFab.CadCam.Shared.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using SteelsFab.CadCam.CAM.Commands;

namespace SteelsFab.CadCam.Shared.ShapeHelpers
{
    internal static class GeneratedCurveAddRemoveHelper
    {
        public static void AddGeneratedCurves(CAMShapeTool camshapeTool0, double double1)
        {
            ArgumentNullException.ThrowIfNull(camshapeTool0);
            AddGeneratedCurves(camshapeTool0.CAMShapeParam.RequireClosedShapeOuterLayer(), double1);
            camshapeTool0.InvalidateOverlayGeometry();
        }

        public static void AddGeneratedCurves(CloseShapeTool closeShapeTool0, double double1)
        {
            ArgumentNullException.ThrowIfNull(closeShapeTool0);
            if (closeShapeTool0.CloseShapeParam.DrawingObjects.All(drawObject9 => drawObject9.ShapeParam.SpExtendedDistance == 0.0 && drawObject9.ShapeParam.EpExtendedDistance == 0.0))
            {
                return;
            }
            closeShapeTool0.CloseShapeParam.DrawingObjects = ShapeHelper.ConvertShapesToLinesAndCurves(closeShapeTool0.CloseShapeParam.DrawingObjects);
            closeShapeTool0.CloseShapeParam.DrawingObjects = ShapeHelper.ArrangeShapesInContinuousOrder(closeShapeTool0.CloseShapeParam.DrawingObjects, CommonEnums.EArc3PDirection.kCW);
            List<IDrawObject> list_ = closeShapeTool0.CloseShapeParam.DrawingObjects;
            UnitPoint[] shapePoints = [.. ShapeHelper.GetShapePoints(list_)];
            if (shapePoints.Length < 2)
            {
                return;
            }
            CommonEnums.EArc3PDirection eArc3PDirection = ShapeHelper.GetDirection(
                shapePoints[0].IsEqual(shapePoints[^1]) ? shapePoints[..^1] : shapePoints);
            if (eArc3PDirection == CommonEnums.EArc3PDirection.kCCW)
            {
                eArc3PDirection = CommonEnums.EArc3PDirection.kCW;
                ShapeHelper.ReverseShapes(ref list_);
            }
            List<IDrawObject> list_2 = list_.CloneWithSameId();
            CloseShapeTool closeShapeTool_1 = CloseShapeTool.CreateCloseShapeFromShapes(list_2)
                ?? throw new InvalidOperationException("Generated curve source must not be empty.");
            List<IDrawObject> list = list_.CloneWithSameId();
            InsertGeneratedCurves(list_, list, closeShapeTool_1, eArc3PDirection, double1);
            if (list == null || list.Count <= 0)
            {
                return;
            }
            List<IDrawObject> list2 = [];
            list = ShapeHelper.ArrangeShapesInContinuousOrder(list, eArc3PDirection);
            foreach (IDrawObject item6 in list)
            {
                if (item6.ObjectType == CommonEnums.EShape.Curve)
                {
                    ArcTool item5 = ArcHelper.ConvertCurveToArc((CurveTool)item6);
                    list2.Add(item5);
                }
                else
                {
                    list2.Add(item6);
                }
            }
            closeShapeTool0.CloseShapeParam.DrawingObjects.Clear();
            closeShapeTool0.CloseShapeParam.DrawingObjects.AddRange(list2);
            CutEdgeNotCutEdgeHelper.Smethod15(closeShapeTool0);
        }

        public static void AddGeneratedCurvesExtended(CloseShapeTool closeShapeTool0, double double1)
        {
            ArgumentNullException.ThrowIfNull(closeShapeTool0);
            if (closeShapeTool0.CloseShapeParam.DrawingObjects.All(drawObject9 => drawObject9.ShapeParam.SpExtendedDistance == 0.0 && drawObject9.ShapeParam.EpExtendedDistance == 0.0))
            {
                return;
            }
            closeShapeTool0.CloseShapeParam.DrawingObjects = ShapeHelper.ArrangeShapesInContinuousOrder(closeShapeTool0.CloseShapeParam.DrawingObjects, CommonEnums.EArc3PDirection.kCW, bool0: true);
            List<IDrawObject> list_ = closeShapeTool0.CloseShapeParam.DrawingObjects;
            UnitPoint[] shapePoints = [.. ShapeHelper.GetShapePoints(list_)];
            if (shapePoints.Length < 2)
            {
                return;
            }
            CommonEnums.EArc3PDirection eArc3PDirection = ShapeHelper.GetDirection(
                shapePoints[0].IsEqual(shapePoints[^1]) ? shapePoints[..^1] : shapePoints);
            if (eArc3PDirection == CommonEnums.EArc3PDirection.kCCW)
            {
                eArc3PDirection = CommonEnums.EArc3PDirection.kCW;
                ShapeHelper.ReverseShapes(ref list_);
            }
            List<IDrawObject> list_2 = list_.CloneWithSameId();
            CloseShapeTool closeShapeTool_1 = CloseShapeTool.CreateCloseShapeFromShapes(list_2)
                ?? throw new InvalidOperationException("Generated curve source must not be empty.");
            List<IDrawObject> list = list_.CloneWithSameId();
            List<IDrawObject> collection = list_.CloneWithSameId();
            _ = list_.RemoveAll(drawObject9 => drawObject9.ShapeParam.IsReplacementObject);
            _ = list.RemoveAll(drawObject9 => drawObject9.ShapeParam.IsReplacementObject);
            InsertGeneratedCurves(list_, list, closeShapeTool_1, eArc3PDirection, double1);
            if (list != null && list.Count > 0)
            {
                List<IDrawObject> list2 = [];
                list = ShapeHelper.ArrangeShapesInContinuousOrder(list, eArc3PDirection);
                foreach (IDrawObject item6 in list)
                {
                    if (item6.ObjectType == CommonEnums.EShape.Curve)
                    {
                        ArcTool item5 = ArcHelper.ConvertCurveToArc((CurveTool)item6);
                        list2.Add(item5);
                    }
                    else
                    {
                        list2.Add(item6);
                    }
                }
                closeShapeTool0.CloseShapeParam.DrawingObjects.Clear();
                closeShapeTool0.CloseShapeParam.DrawingObjects.AddRange(list2);
            }
            else
            {
                closeShapeTool0.CloseShapeParam.DrawingObjects.Clear();
                closeShapeTool0.CloseShapeParam.DrawingObjects.AddRange(collection);
            }
        }

        private static void InsertGeneratedCurves(List<IDrawObject> source, List<IDrawObject> destination,
            CloseShapeTool boundary, CommonEnums.EArc3PDirection direction, double kerf)
        {
            for (int num = 0; num < source.Count; num++)
            {
                int nextIndex = ShapeHelper.GetNextIndex(num, source.Count);
                IDrawObject incoming = source[num];
                IDrawObject outgoing = source[nextIndex];
                if (incoming.ShapeParam.EpExtendedDistance == 0.0 && outgoing.ShapeParam.SpExtendedDistance == 0.0)
                {
                    continue;
                }
                if (incoming.ObjectType == CommonEnums.EShape.Line && outgoing.ObjectType == CommonEnums.EShape.Line)
                {
                    UnitPoint iP = UnitPoint.Empty;
                    LineTool lineTool = (LineTool)ShapeFactory.CreateShape(CommonEnums.EShape.Line, incoming.ShapeParam);
                    LineTool lineTool2 = (LineTool)ShapeFactory.CreateShape(CommonEnums.EShape.Line, outgoing.ShapeParam);
                    LineTool lineTool3 = Smethod26((LineTool)lineTool.Clone(), kerf, boundary);
                    LineTool lineTool4 = Smethod26((LineTool)lineTool2.Clone(), kerf, boundary);
                    if (IntersectionHelper.LineLineIntersection(lineTool3.LineParam, lineTool4.LineParam, CommonConstants.IntersectionTestTolerance, ref iP) == 0 || iP == UnitPoint.Empty)
                    {
                        continue;
                    }
                    UnitPoint unitPoint = Smethod22(LineHelper.LineAngle(lineTool.LineParam.EndPoint, lineTool.LineParam.StartPoint), lineTool.LineParam.EpExtendedDistance, lineTool.LineParam.EndPoint);
                    UnitPoint unitPoint2 = Smethod22(LineHelper.LineAngle(lineTool2.LineParam.StartPoint, lineTool2.LineParam.EndPoint), lineTool2.LineParam.SpExtendedDistance, lineTool2.LineParam.StartPoint);
                    CurveTool item = CreateGeneratedCurve(direction, iP, unitPoint, unitPoint2, kerf);
                    if (destination.Find(shape => shape.Id == incoming.Id) is not LineTool drawObject
                        || destination.Find(shape => shape.Id == outgoing.Id) is not LineTool drawObject2)
                    {
                        continue;
                    }
                    drawObject.LineParam.EndPoint = unitPoint;
                    drawObject2.LineParam.StartPoint = unitPoint2;
                    drawObject.ShapeParam.EpExtendedDistance = 0.0;
                    drawObject2.ShapeParam.SpExtendedDistance = 0.0;
                    incoming.ShapeParam.EpExtendedDistance = 0.0;
                    outgoing.ShapeParam.SpExtendedDistance = 0.0;
                    int index = destination.IndexOf(drawObject2);
                    destination.Insert(index, item);
                }
                if (incoming.ObjectType == CommonEnums.EShape.Line && outgoing.ObjectType == CommonEnums.EShape.Curve)
                {
                    LineTool lineTool5 = (LineTool)ShapeFactory.CreateShape(CommonEnums.EShape.Line, incoming.ShapeParam);
                    CurveTool curveTool = (CurveTool)ShapeFactory.CreateShape(CommonEnums.EShape.Curve, outgoing.ShapeParam);
                    LineTool lineTool6 = Smethod26((LineTool)lineTool5.Clone(), kerf, boundary);
                    CurveTool curveTool2 = Smethod27((CurveTool)curveTool.Clone(), kerf, direction);
                    UnitPoint empty = UnitPoint.Empty;
                    UnitPoint empty2 = UnitPoint.Empty;
                    if (IntersectionHelper.CurveLineIntersection(curveTool2.CurveParam, lineTool6.LineParam, CommonConstants.IntersectionTestTolerance, ref empty, ref empty2) == 0)
                    {
                        continue;
                    }
                    UnitPoint unitPoint3 = Smethod22(LineHelper.LineAngle(lineTool5.LineParam.EndPoint, lineTool5.LineParam.StartPoint), lineTool5.LineParam.EpExtendedDistance, lineTool5.LineParam.EndPoint);
                    UnitPoint unitPoint4 = Smethod23(curveTool, CommonEnums.EArc3PDirection.kCW);
                    CurveTool item2 = CreateGeneratedCurve(direction, empty, unitPoint3, unitPoint4, kerf);
                    if (destination.Find(shape => shape.Id == incoming.Id) is not LineTool drawObject3
                        || destination.Find(shape => shape.Id == outgoing.Id) is not CurveTool drawObject4)
                    {
                        continue;
                    }
                    drawObject3.LineParam.EndPoint = unitPoint3;
                    drawObject4.CurveParam.StartPoint = unitPoint4;
                    drawObject3.ShapeParam.EpExtendedDistance = 0.0;
                    drawObject4.ShapeParam.SpExtendedDistance = 0.0;
                    incoming.ShapeParam.EpExtendedDistance = 0.0;
                    outgoing.ShapeParam.SpExtendedDistance = 0.0;
                    int index2 = destination.IndexOf(drawObject4);
                    destination.Insert(index2, item2);
                }
                if (incoming.ObjectType == CommonEnums.EShape.Curve && outgoing.ObjectType == CommonEnums.EShape.Line)
                {
                    CurveTool curveTool3 = (CurveTool)ShapeFactory.CreateShape(CommonEnums.EShape.Curve, incoming.ShapeParam);
                    LineTool lineTool7 = (LineTool)ShapeFactory.CreateShape(CommonEnums.EShape.Line, outgoing.ShapeParam);
                    CurveTool curveTool4 = Smethod27((CurveTool)curveTool3.Clone(), kerf, direction);
                    LineTool lineTool8 = Smethod26((LineTool)lineTool7.Clone(), kerf, boundary);
                    UnitPoint empty = UnitPoint.Empty;
                    UnitPoint empty2 = UnitPoint.Empty;
                    if (IntersectionHelper.CurveLineIntersection(curveTool4.CurveParam, lineTool8.LineParam, CommonConstants.IntersectionTestTolerance, ref empty, ref empty2) == 0)
                    {
                        continue;
                    }
                    UnitPoint unitPoint5 = Smethod23(curveTool3, CommonEnums.EArc3PDirection.kCCW);
                    UnitPoint unitPoint6 = Smethod22(LineHelper.LineAngle(lineTool7.LineParam.StartPoint, lineTool7.LineParam.EndPoint), lineTool7.LineParam.SpExtendedDistance, lineTool7.LineParam.StartPoint);
                    CurveTool item3 = CreateGeneratedCurve(direction, empty, unitPoint5, unitPoint6, kerf);
                    if (destination.Find(shape => shape.Id == incoming.Id) is not CurveTool drawObject5
                        || destination.Find(shape => shape.Id == outgoing.Id) is not LineTool drawObject6)
                    {
                        continue;
                    }
                    drawObject5.CurveParam.EndPoint = unitPoint5;
                    drawObject6.LineParam.StartPoint = unitPoint6;
                    drawObject5.ShapeParam.EpExtendedDistance = 0.0;
                    drawObject6.ShapeParam.SpExtendedDistance = 0.0;
                    incoming.ShapeParam.EpExtendedDistance = 0.0;
                    outgoing.ShapeParam.SpExtendedDistance = 0.0;
                    int index3 = destination.IndexOf(drawObject6);
                    destination.Insert(index3, item3);
                }
                if (incoming.ObjectType != CommonEnums.EShape.Curve || outgoing.ObjectType != CommonEnums.EShape.Curve)
                {
                    continue;
                }
                CurveTool curveTool5 = (CurveTool)ShapeFactory.CreateShape(CommonEnums.EShape.Curve, incoming.ShapeParam);
                CurveTool curveTool6 = (CurveTool)ShapeFactory.CreateShape(CommonEnums.EShape.Curve, outgoing.ShapeParam);
                CurveTool curveTool7 = Smethod27((CurveTool)curveTool5.Clone(), kerf, direction);
                CurveTool curveTool8 = Smethod27((CurveTool)curveTool6.Clone(), kerf, direction);
                UnitPoint intersection = UnitPoint.Empty;
                UnitPoint otherIntersection = UnitPoint.Empty;
                if (IntersectionHelper.CurveCurveIntersection(curveTool7.CurveParam, curveTool8.CurveParam, CommonConstants.IntersectionTestTolerance, ref intersection, ref otherIntersection) != 0)
                {
                    UnitPoint unitPoint7 = Smethod23(curveTool5, CommonEnums.EArc3PDirection.kCCW);
                    UnitPoint unitPoint8 = Smethod23(curveTool6, CommonEnums.EArc3PDirection.kCW);
                    CurveTool item4 = CreateGeneratedCurve(direction, intersection, unitPoint7, unitPoint8, kerf);
                    if (destination.Find(shape => shape.Id == incoming.Id) is not CurveTool drawObject7
                        || destination.Find(shape => shape.Id == outgoing.Id) is not CurveTool drawObject8)
                    {
                        continue;
                    }
                    drawObject7.CurveParam.EndPoint = unitPoint7;
                    drawObject8.CurveParam.StartPoint = unitPoint8;
                    drawObject7.ShapeParam.EpExtendedDistance = 0.0;
                    drawObject8.ShapeParam.SpExtendedDistance = 0.0;
                    incoming.ShapeParam.EpExtendedDistance = 0.0;
                    outgoing.ShapeParam.SpExtendedDistance = 0.0;
                    int index4 = destination.IndexOf(drawObject8);
                    destination.Insert(index4, item4);
                }
            }
        }

        public static void RemoveGeneratedCurves(CAMShapeTool camshapeTool0)
        {
            ArgumentNullException.ThrowIfNull(camshapeTool0);
            RemoveGeneratedCurves(camshapeTool0.CAMShapeParam.ClosedShapeOuterLayer);
            camshapeTool0.InvalidateOverlayGeometry();
        }

        public static void RemoveGeneratedCurves(CloseShapeTool? closeShapeTool0)
        {
            if (closeShapeTool0 != null && RemoveTransitionCurves(closeShapeTool0.CloseShapeParam.DrawingObjects))
            {
                closeShapeTool0.InvalidateContourRegion();
            }
        }

        public static void RemoveGeneratedObjects(IList<IDrawObject> list0)
        {
            if (list0.IsNullOrEmpty())
            {
                return;
            }
            for (int i = 0; i < list0.Count; i++)
            {
                if (list0[i].ShapeParam.IsGeneratedObject())
                {
                    list0.RemoveAt(i);
                    i--;
                }
            }
        }

        private static bool RemoveTransitionCurves(List<IDrawObject> contour)
        {
            if (contour.Count < 3)
            {
                return false;
            }

            List<IDrawObject> removed = [];
            for (int i = 0; i < contour.Count; i++)
            {
                IDrawObject transition = contour[i];
                if (!transition.ShapeParam.IsGeneratedObject() ||
                    transition.ObjectType is not (CommonEnums.EShape.Arc or CommonEnums.EShape.Curve) ||
                    AsIntersectionCurve(transition.Clone()) is not { } transitionProbe)
                {
                    continue;
                }

                IDrawObject previous = contour[ShapeHelper.GetPreviousIndex(i, contour.Count)];
                IDrawObject next = contour[ShapeHelper.GetNextIndex(i, contour.Count)];
                if (CloneRestorableNeighbor(previous) is not { } previousProbe ||
                    CloneRestorableNeighbor(next) is not { } nextProbe)
                {
                    continue;
                }

                UnitPoint intersection;
                if (previousProbe is LineTool previousLine && nextProbe is LineTool nextLine)
                {
                    if (CommonCutGuideHelper.CheckLinesAreParallelBasedOnGapDifference(previousLine, nextLine))
                    {
                        continue;
                    }
                    Smethod28(previousLine, transitionProbe, nextLine);
                    intersection = LineHelper.LinesIntersectPoint(previousLine.LineParam.StartPoint, previousLine.LineParam.EndPoint,
                        nextLine.LineParam.StartPoint, nextLine.LineParam.EndPoint, bool0: true, bool1: true);
                    if (!intersection.IsEmpty &&
                        (IsPastLineExtension(previousLine.LineParam, intersection) || IsPastLineExtension(nextLine.LineParam, intersection)))
                    {
                        continue;
                    }
                }
                else if (previousProbe is LineTool incomingLine && AsIntersectionCurve(nextProbe) is { } outgoingCurve)
                {
                    Smethod28(incomingLine, transitionProbe, outgoingCurve);
                    intersection = GetTransitionLineCurveIntersection(incomingLine, outgoingCurve, curveIsNext: true);
                    if (intersection.IsEmpty)
                    {
                        continue;
                    }
                }
                else if (nextProbe is LineTool outgoingLine && AsIntersectionCurve(previousProbe) is { } incomingCurve)
                {
                    Smethod28(incomingCurve, transitionProbe, outgoingLine);
                    intersection = GetTransitionLineCurveIntersection(outgoingLine, incomingCurve, curveIsNext: false);
                    if (intersection.IsEmpty)
                    {
                        continue;
                    }
                }
                else if (AsIntersectionCurve(previousProbe) is { } previousCurve && AsIntersectionCurve(nextProbe) is { } nextCurve)
                {
                    Smethod28(previousCurve, transitionProbe, nextCurve);
                    intersection = GetTransitionCurveIntersection(previousCurve, nextCurve);
                    if (intersection.IsEmpty)
                    {
                        continue;
                    }
                }
                else
                {
                    continue;
                }

                if (TryRestoreConnectedEndpoints(previous, next, transitionProbe, intersection))
                {
                    removed.Add(transition);
                }
            }

            if (removed.Count == 0)
            {
                return false;
            }
            foreach (IDrawObject transition in removed)
            {
                _ = contour.Remove(transition);
            }
            _ = ShapeHelper.RemoveVerySmallObjects(contour);
            return true;
        }

        private static IDrawObject? CloneRestorableNeighbor(IDrawObject original)
        {
            return (original, original.Clone()) switch
            {
                (LineTool { ObjectType: CommonEnums.EShape.Line }, LineTool { ObjectType: CommonEnums.EShape.Line } line) => line,
                (ArcTool { ObjectType: CommonEnums.EShape.Arc }, ArcTool { ObjectType: CommonEnums.EShape.Arc } arc) => arc,
                (CurveTool { ObjectType: CommonEnums.EShape.Curve }, CurveTool { ObjectType: CommonEnums.EShape.Curve } curve) => curve,
                _ => null
            };
        }

        private static CurveTool? AsIntersectionCurve(IDrawObject shape)
        {
            return shape switch
            {
                ArcTool { ObjectType: CommonEnums.EShape.Arc } arc => ArcHelper.ConvertArcToCurve(arc),
                CurveTool { ObjectType: CommonEnums.EShape.Curve } curve => curve,
                _ => null
            };
        }

        private static bool IsPastLineExtension(LineParameter line, UnitPoint intersection)
        {
            double startDistance = PointHelper.Distance(line.StartPoint, intersection);
            double endDistance = PointHelper.Distance(line.EndPoint, intersection);
            return (startDistance < endDistance ? startDistance : endDistance) > line.Length;
        }

        private static UnitPoint GetTransitionLineCurveIntersection(LineTool line, CurveTool curve, bool curveIsNext)
        {
            UnitPoint first = UnitPoint.Empty;
            UnitPoint second = UnitPoint.Empty;
            if (IntersectionHelper.CurveLineIntersection(curve, line, ref first, ref second, bool0: curveIsNext) == 0 || first.IsEmpty)
            {
                return UnitPoint.Empty;
            }
            UnitPoint intersection = IntersectionHelper.ChooseLineCurveIntersection(line, curve, first, second, bool_0: curveIsNext);
            return LineHelper.IsPointInLine(line.LineParam.StartPoint, line.LineParam.EndPoint, intersection, 0.0) ||
                ArcHelper.IsPointOnCurve(curve.CurveParam, intersection, CommonConstants.LineIntersectionTolerance)
                ? intersection
                : UnitPoint.Empty;
        }

        private static UnitPoint GetTransitionCurveIntersection(CurveTool previous, CurveTool next)
        {
            UnitPoint first = UnitPoint.Empty;
            UnitPoint second = UnitPoint.Empty;
            if (IntersectionHelper.CurveCurveIntersectionByConsideringCircles(previous, next, ref first, ref second) == 0 || first.IsEmpty)
            {
                return UnitPoint.Empty;
            }

            UnitPoint intersection = ChooseTransitionCurveIntersection(previous, next, first, second);
            return ArcHelper.IsPointOnCurve(previous.CurveParam, intersection, CommonConstants.LineIntersectionTolerance) ||
                ArcHelper.IsPointOnCurve(next.CurveParam, intersection, CommonConstants.LineIntersectionTolerance)
                ? intersection
                : UnitPoint.Empty;
        }

        private static UnitPoint ChooseTransitionCurveIntersection(CurveTool previous, CurveTool next, UnitPoint first, UnitPoint second)
        {
            UnitPoint connection = ShapeHelper.IsObjectsConnected(previous, next)
                ? ShapeHelper.GetConnectionPoint(previous, next, CommonConstants.CamCorrectCountourTolerance)
                : UnitPoint.Empty;
            bool useSecond = first.EqualsInPrecision(connection, 0.01) && !second.EqualsInPrecision(connection, 0.01);
            return connection.IsEmpty
                ? IntersectionHelper.ChooseCurveCurveIntersection(previous, next, first, second)
                : (useSecond ? second : first);
        }

        private static bool TryRestoreConnectedEndpoints(IDrawObject previous, IDrawObject next, CurveTool transition, UnitPoint intersection)
        {
            if (intersection.IsEmpty)
            {
                return false;
            }

            UnitPoint previousConnection = ShapeHelper.GetConnectionPoint(previous, transition, CommonConstants.CamCorrectCountourTolerance);
            UnitPoint nextConnection = ShapeHelper.GetConnectionPoint(next, transition, CommonConstants.CamCorrectCountourTolerance);
            if (previousConnection.IsEmpty || nextConnection.IsEmpty)
            {
                return false;
            }

            bool previousAtStart = ShapeHelper.IsStartPoint(previous, previousConnection);
            bool nextAtStart = ShapeHelper.IsStartPoint(next, nextConnection);
            double previousDistance = MeasureEndpointExtension(previous, intersection, previousConnection, previousAtStart);
            double nextDistance = MeasureEndpointExtension(next, intersection, nextConnection, nextAtStart);
            SetRestoredEndpoint(previous.ShapeParam, intersection, previousAtStart, previousDistance);
            SetRestoredEndpoint(next.ShapeParam, intersection, nextAtStart, nextDistance);
            return true;
        }

        private static double MeasureEndpointExtension(IDrawObject original, UnitPoint intersection, UnitPoint connection, bool atStart)
        {
            UnitPoint from = atStart ? intersection : connection;
            UnitPoint to = atStart ? connection : intersection;
            return original.ShapeParam switch
            {
                ArcParameter arc => Smethod21(from, to, arc.CenterPoint, arc.Radius, arc.Direction, original.ObjectType),
                CurveParameter curve => Smethod21(from, to, curve.CenterPoint, curve.Radius, curve.Direction, original.ObjectType),
                _ => PointHelper.Distance(from, to)
            };
        }

        private static void SetRestoredEndpoint(IShapeParameter parameter, UnitPoint point, bool atStart, double distance)
        {
            if (atStart)
            {
                parameter.SpExtendedDistance = distance;
            }
            else
            {
                parameter.EpExtendedDistance = distance;
            }

            switch ((parameter, atStart))
            {
                case (LineParameter line, true):
                    line.StartPoint = point;
                    break;
                case (LineParameter line, false):
                    line.EndPoint = point;
                    break;
                case (ArcParameter arc, true):
                    arc.StartPoint = point;
                    break;
                case (ArcParameter arc, false):
                    arc.EndPoint = point;
                    break;
                case (CurveParameter curve, true):
                    curve.StartPoint = point;
                    break;
                case (CurveParameter curve, false):
                    curve.EndPoint = point;
                    break;
                default:
                    break;
            }
        }

        public static void RemoveReplaceGeneratedCurvesWithFunc(CloseShapeTool? closeShapeTool0, Func<IDrawObject, bool>? func2 = null, bool bool0 = false)
        {
            if (closeShapeTool0 == null)
            {
                return;
            }
            if (bool0)
            {
                CommonEnums.EArc3PDirection eArc3PDirection_ = (!closeShapeTool0.IsOuterShape) ? CommonEnums.EArc3PDirection.kCCW : CommonEnums.EArc3PDirection.kCW;
                List<IDrawObject> list = ShapeHelper.ArrangeShapesInContinuousOrder(closeShapeTool0.CloseShapeParam.DrawingObjects, eArc3PDirection_, bool0: true);
                if (list != null)
                {
                    closeShapeTool0.CloseShapeParam.DrawingObjects.Clear();
                    closeShapeTool0.CloseShapeParam.DrawingObjects.AddRange(list);
                }
            }
            if (ReplaceGeneratedTransitions(closeShapeTool0.CloseShapeParam.DrawingObjects, func2))
            {
                closeShapeTool0.InvalidateContourRegion();
            }
            if (bool0)
            {
                ShapeHelper.ConvertCurveToArc(closeShapeTool0.CloseShapeParam.DrawingObjects, bool0: true);
            }
        }

        public static void RemoveReplaceGeneratedCurves(CloseShapeTool? closeShapeTool0, bool bool0 = false)
        {
            RemoveReplaceGeneratedCurvesWithFunc(closeShapeTool0, bool0: bool0);
        }

        private static bool ReplaceGeneratedTransitions(List<IDrawObject> contour, Func<IDrawObject, bool>? filter = null)
        {
            bool changed = false;
            foreach (IDrawObject transition in contour.ToList())
            {
                if (!transition.ShapeParam.IsGeneratedObject() ||
                    transition.ObjectType is not (CommonEnums.EShape.Curve or CommonEnums.EShape.Arc) ||
                    FindTransitionRun(transition, contour) is not { } run)
                {
                    continue;
                }

                if (filter != null ? filter(run.Previous) && filter(run.Next) : !Smethod3(run.Previous) && !Smethod3(run.Next))
                {
                    continue;
                }

                changed |= run.Transitions.Count == 1
                    ? ReplaceSingleTransition(transition, run.Previous, run.Next, contour)
                    : ReplaceTransitionRun(run.Previous, run.Next, run.Transitions, contour);
            }
            return changed;
        }

        private static bool Smethod3(IDrawObject idrawObject_0)
        {
            return idrawObject_0.ShapeParam.HasBevel() && idrawObject_0.ShapeParam.Bevel.SideHeight == 0.0 && idrawObject_0.ShapeParam.Bevel.AppliedOn != 2 && (idrawObject_0.ShapeParam.Bevel.TopHeight == 0.0
                    ? idrawObject_0.ShapeParam.Bevel.BottomHeight != 0.0
                    : idrawObject_0.ShapeParam.Bevel.BottomHeight == 0.0);
        }

        public static void RemoveReplaceGeneratedCurves(BevelCuttingType bevelCuttingType0, CloseShapeTool closeShapeTool0, bool bool0, bool bool1 = false)
        {
            ArgumentNullException.ThrowIfNull(closeShapeTool0);
            bool flag = ShouldRemoveTransitionsForBevel(bevelCuttingType0, closeShapeTool0.IsOuterShape);
            if (!bool0)
            {
                if (flag)
                {
                    RemoveReplaceGeneratedCurves(closeShapeTool0, bool1);
                }
            }
            else
            {
                if (!flag)
                {
                    return;
                }
                List<IDrawObject> list = [];
                List<IDrawObject> list_0 = closeShapeTool0.CloseShapeParam.DrawingObjects;
                foreach (IDrawObject item in list_0)
                {
                    if (item.ShapeParam.IsGeneratedObject() && (item.ObjectType == CommonEnums.EShape.Curve || item.ObjectType == CommonEnums.EShape.Arc))
                    {
                        list.Add(item);
                    }
                }
                if (list.Count > 0)
                {
                    list.ForEach(idrawObject_0 =>
                    {
                        _ = list_0.Remove(idrawObject_0);
                    });
                    closeShapeTool0.InvalidateContourRegion();
                }
            }
        }

        private static bool ReplaceSingleTransition(IDrawObject transition, IDrawObject previous, IDrawObject next, List<IDrawObject> contour)
        {
            int transitionIndex = contour.IndexOf(transition);
            int previousIndex = contour.IndexOf(previous);
            int nextIndex = contour.IndexOf(next);
            if (transitionIndex < 0 || previousIndex < 0 || nextIndex < 0 ||
                AsIntersectionCurve(transition.Clone()) is not { } transitionProbe ||
                CloneRestorableNeighbor(previous) is not { } previousProbe ||
                CloneRestorableNeighbor(next) is not { } nextProbe)
            {
                return false;
            }

            UnitPoint intersection;
            if (previousProbe is LineTool previousLine && nextProbe is LineTool nextLine)
            {
                if (CommonCutGuideHelper.CheckLinesAreParallelBasedOnGapDifference(previousLine, nextLine))
                {
                    return false;
                }
                Smethod28(previousLine, transitionProbe, nextLine);
                if (!Smethod8(previousLine, nextLine) &&
                    ReplaceWithTangents(transition, transitionProbe, previous, next, previousLine, nextLine, contour, transitionIndex))
                {
                    return true;
                }

                intersection = LineHelper.LinesIntersectPoint(previousLine.LineParam.StartPoint, previousLine.LineParam.EndPoint,
                    nextLine.LineParam.StartPoint, nextLine.LineParam.EndPoint, bool0: true, bool1: true);
                if (intersection.IsEmpty)
                {
                    return ReplaceWithTangents(transition, transitionProbe, previous, next, previousLine, nextLine, contour, transitionIndex);
                }
            }
            else if (nextProbe is LineTool outgoingLine && AsIntersectionCurve(previousProbe) is { } incomingCurve)
            {
                Smethod28(incomingCurve, transitionProbe, outgoingLine);
                if (!Smethod10(incomingCurve, outgoingLine) &&
                    ReplaceWithTangents(transition, transitionProbe, previous, next, incomingCurve, outgoingLine, contour, transitionIndex))
                {
                    return true;
                }

                UnitPoint first = UnitPoint.Empty;
                UnitPoint second = UnitPoint.Empty;
                if (IntersectionHelper.CurveLineIntersection(incomingCurve, outgoingLine, ref first, ref second, bool0: false) == 0 || first.IsEmpty)
                {
                    return ReplaceWithTangents(transition, transitionProbe, previous, next, incomingCurve, outgoingLine, contour, transitionIndex);
                }
                intersection = IntersectionHelper.ChooseLineCurveIntersection(outgoingLine, incomingCurve, first, second, bool_0: false);
            }
            else if (previousProbe is LineTool incomingLine && AsIntersectionCurve(nextProbe) is { } outgoingCurve)
            {
                Smethod28(incomingLine, transitionProbe, outgoingCurve);
                if (!Smethod9(incomingLine, outgoingCurve) &&
                    ReplaceWithTangents(transition, transitionProbe, previous, next, incomingLine, outgoingCurve, contour, transitionIndex))
                {
                    return true;
                }

                UnitPoint first = UnitPoint.Empty;
                UnitPoint second = UnitPoint.Empty;
                if (IntersectionHelper.CurveLineIntersection(outgoingCurve, incomingLine, ref first, ref second, bool0: true) == 0 || first.IsEmpty)
                {
                    return ReplaceWithTangents(transition, transitionProbe, previous, next, incomingLine, outgoingCurve, contour, transitionIndex);
                }
                intersection = IntersectionHelper.ChooseLineCurveIntersection(incomingLine, outgoingCurve, first, second, bool_0: true);
            }
            else if (AsIntersectionCurve(previousProbe) is { } previousCurve && AsIntersectionCurve(nextProbe) is { } nextCurve)
            {
                Smethod28(previousCurve, transitionProbe, nextCurve);
                if (!Smethod11(previousCurve, nextCurve) &&
                    ReplaceWithTangents(transition, transitionProbe, previous, next, previousCurve, nextCurve, contour, transitionIndex))
                {
                    return true;
                }

                UnitPoint first = UnitPoint.Empty;
                UnitPoint second = UnitPoint.Empty;
                if (IntersectionHelper.CurveCurveIntersectionByConsideringCircles(previousCurve, nextCurve, ref first, ref second) == 0 || first.IsEmpty)
                {
                    return ReplaceWithTangents(transition, transitionProbe, previous, next, previousCurve, nextCurve, contour, transitionIndex);
                }
                intersection = ChooseTransitionCurveIntersection(previousCurve, nextCurve, first, second);
            }
            else
            {
                return false;
            }

            return TryRestoreConnectedEndpoints(previous, next, transitionProbe, intersection)
                && contour.Remove(transition);
        }

        private static bool ReplaceTransitionRun(IDrawObject previous, IDrawObject next, List<IDrawObject> transitions, List<IDrawObject> contour)
        {
            int insertionIndex = contour.IndexOf(transitions[0]);
            if (insertionIndex < 0 || CloneRestorableNeighbor(previous) is not { } previousProbe ||
                CloneRestorableNeighbor(next) is not { } nextProbe)
            {
                return false;
            }

            List<LineTool> replacements = [];
            foreach (IDrawObject transition in transitions)
            {
                if (AsIntersectionCurve(transition.Clone()) is not { } curve ||
                    Smethod12(curve) is not { Count: > 0 } tangentLines)
                {
                    return false;
                }
                if (replacements.Count > 0)
                {
                    ConnectReplacementTangents(replacements[^1], tangentLines[0]);
                }
                replacements.AddRange(tangentLines);
            }

            if (!TryJoinReplacementTangents(previous, next, previousProbe, nextProbe, transitions[0], transitions[^1], replacements))
            {
                return false;
            }
            contour.InsertRange(insertionIndex, replacements);
            foreach (IDrawObject transition in transitions)
            {
                _ = contour.Remove(transition);
            }
            return true;
        }

        private static UnitPoint IntersectReplacementTangent(IDrawObject neighbor, LineTool tangent, bool neighborIsNext)
        {
            if (neighbor is LineTool line)
            {
                LineParameter first = neighborIsNext ? tangent.LineParam : line.LineParam;
                LineParameter second = neighborIsNext ? line.LineParam : tangent.LineParam;
                return LineHelper.LinesIntersectPoint(first.StartPoint, first.EndPoint, second.StartPoint, second.EndPoint, bool0: true, bool1: true);
            }
            if (AsIntersectionCurve(neighbor) is not { } curve)
            {
                return UnitPoint.Empty;
            }
            UnitPoint intersection = UnitPoint.Empty;
            UnitPoint unusedIntersection = UnitPoint.Empty;
            return IntersectionHelper.CurveLineIntersection(curve, tangent, ref intersection, ref unusedIntersection, bool0: neighborIsNext) != 0
                ? intersection
                : UnitPoint.Empty;
        }

        private static bool ReplaceWithTangents(IDrawObject transition, CurveTool transitionProbe, IDrawObject previous, IDrawObject next,
            IDrawObject previousProbe, IDrawObject nextProbe, List<IDrawObject> contour, int insertionIndex)
        {
            if (Smethod12(transitionProbe) is not { Count: > 1 } replacements ||
                !TryJoinReplacementTangents(previous, next, previousProbe, nextProbe, transitionProbe, transitionProbe, replacements))
            {
                return false;
            }

            contour.InsertRange(insertionIndex, replacements);
            return contour.Remove(transition);
        }

        private static bool TryJoinReplacementTangents(IDrawObject previous, IDrawObject next, IDrawObject previousProbe, IDrawObject nextProbe,
            IDrawObject firstTransition, IDrawObject lastTransition, List<LineTool> replacements)
        {
            LineTool first = replacements[0];
            LineTool last = replacements[^1];
            UnitPoint start = IntersectReplacementTangent(previousProbe, first, neighborIsNext: false);
            UnitPoint end = IntersectReplacementTangent(nextProbe, last, neighborIsNext: true);
            UnitPoint previousConnection = ShapeHelper.GetConnectionPoint(previous, firstTransition, CommonConstants.CamCorrectCountourTolerance);
            UnitPoint nextConnection = ShapeHelper.GetConnectionPoint(next, lastTransition, CommonConstants.CamCorrectCountourTolerance);
            if (start.IsEmpty || end.IsEmpty || previousConnection.IsEmpty || nextConnection.IsEmpty)
            {
                return false;
            }

            bool previousAtStart = ShapeHelper.IsStartPoint(previous, previousConnection);
            bool nextAtStart = ShapeHelper.IsStartPoint(next, nextConnection);
            SetRestoredEndpoint(previous.ShapeParam, start, previousAtStart, PointHelper.Distance(start, previousConnection));
            SetRestoredEndpoint(next.ShapeParam, end, nextAtStart, PointHelper.Distance(nextConnection, end));
            first.LineParam.StartPoint = start;
            last.LineParam.EndPoint = end;
            return true;
        }

        private static bool Smethod8(LineTool lineTool_0, LineTool lineTool_1)
        {
            LineTool lineTool_2 = (LineTool)lineTool_0.Clone();
            LineTool lineTool_3 = (LineTool)lineTool_1.Clone();
            double angleBetweenLines = LineHelper.GetAngleBetweenLines(lineTool_2, lineTool_3);
            return angleBetweenLines >= 45.0;
        }

        private static bool Smethod9(LineTool lineTool_0, CurveTool curveTool_0)
        {
            LineTool lineSegmentFragmentFromCurve = ShapeHelper.GetLineSegmentFragmentFromCurve(curveTool_0, bool0: true);
            return Smethod8(lineTool_0, lineSegmentFragmentFromCurve);
        }

        private static bool Smethod10(CurveTool curveTool_0, LineTool lineTool_0)
        {
            LineTool lineSegmentFragmentFromCurve = ShapeHelper.GetLineSegmentFragmentFromCurve(curveTool_0, bool0: false);
            return Smethod8(lineSegmentFragmentFromCurve, lineTool_0);
        }

        private static bool Smethod11(CurveTool curveTool_0, CurveTool curveTool_1)
        {
            LineTool lineSegmentFragmentFromCurve = ShapeHelper.GetLineSegmentFragmentFromCurve(curveTool_0, bool0: false);
            LineTool lineSegmentFragmentFromCurve2 = ShapeHelper.GetLineSegmentFragmentFromCurve(curveTool_1, bool0: true);
            return Smethod8(lineSegmentFragmentFromCurve, lineSegmentFragmentFromCurve2);
        }

        private static List<LineTool>? Smethod12(CurveTool curveTool_0)
        {
            List<CurveTool>? pieces = ArcHelper.BreakCurveAtBisectionalAngle(curveTool_0);
            if (pieces is not { Count: > 1 })
            {
                return null;
            }

            LineTool first = ArcHelper.GetTangentLineAtBisectorAngle(pieces[0]);
            LineTool second = ArcHelper.GetTangentLineAtBisectorAngle(pieces[^1]);
            UnitPoint intersection = LineHelper.LinesIntersectPoint(first.LineParam.StartPoint, first.LineParam.EndPoint,
                second.LineParam.StartPoint, second.LineParam.EndPoint, bool0: true, bool1: true);
            if (intersection.IsEmpty)
            {
                return null;
            }

            first.ShapeParam.Bevel = BevelShapeHelper.CloneBevelParameters(curveTool_0.CurveParam.Bevel);
            second.ShapeParam.Bevel = BevelShapeHelper.CloneBevelParameters(curveTool_0.CurveParam.Bevel);
            first.LineParam.IsReplacementObject = true;
            second.LineParam.IsReplacementObject = true;
            first.LineParam.EndPoint = intersection;
            second.LineParam.StartPoint = intersection;
            return [first, second];
        }

        private static void ConnectReplacementTangents(LineTool previous, LineTool next)
        {
            if (ShapeHelper.IsObjectsConnected(previous, next, CommonConstants.ConnectionTolerance))
            {
                return;
            }
            UnitPoint intersection = LineHelper.LinesIntersectPoint(previous.LineParam.StartPoint, previous.LineParam.EndPoint,
                next.LineParam.StartPoint, next.LineParam.EndPoint, bool0: true, bool1: true);
            if (!intersection.IsEmpty)
            {
                previous.LineParam.EndPoint = intersection;
                next.LineParam.StartPoint = intersection;
            }
        }

        private static (IDrawObject Previous, List<IDrawObject> Transitions, IDrawObject Next)? FindTransitionRun(IDrawObject transition, List<IDrawObject> contour)
        {
            int index = contour.IndexOf(transition);
            if (index < 0 || contour.Count < 2 ||
                contour[ShapeHelper.GetPreviousIndex(index, contour.Count)] is not { } previous ||
                previous.ShapeParam.IsGeneratedObject())
            {
                return null;
            }

            List<IDrawObject> run = [transition];
            int nextIndex = ShapeHelper.GetNextIndex(index, contour.Count);
            while (nextIndex != index && contour[nextIndex] is { } next)
            {
                if (!next.ShapeParam.IsGeneratedObject())
                {
                    return (previous, run, next);
                }
                run.Add(next);
                nextIndex = ShapeHelper.GetNextIndex(nextIndex, contour.Count);
            }
            return null;
        }

        private static double Smethod21(UnitPoint unitPoint_0, UnitPoint unitPoint_1, UnitPoint unitPoint_2, double double_1, CommonEnums.EArc3PDirection eArc3PDirection_0, CommonEnums.EShape eShape_0)
        {
            if (eShape_0 == CommonEnums.EShape.Curve)
            {
                CurveTool curve = CurveTool.GetCurve(new CurveParameter(unitPoint_2, double_1, unitPoint_0, unitPoint_1, eArc3PDirection_0));
                return ArcHelper.GetCurveLenght(curve.CurveParam);
            }
            ArcTool arc = ArcTool.GetArc(new ArcParameter(unitPoint_2, double_1, unitPoint_0, unitPoint_1, eArc3PDirection_0));
            return ArcHelper.GetArcLenght(arc.ArcParam);
        }

        private static UnitPoint Smethod22(double double_1, double double_2, UnitPoint unitPoint_0)
        {
            return HitUtil.LineEndpointFloating(unitPoint_0, ConversionHelper.DegressToRadians(double_1), double_2, bool0: false);
        }

        private static UnitPoint Smethod23(CurveTool curveTool_0, CommonEnums.EArc3PDirection eArc3PDirection_0)
        {
            if (eArc3PDirection_0 == CommonEnums.EArc3PDirection.kCW)
            {
                double arcSweepAngle = ArcHelper.GetArcSweepAngle(curveTool_0.CurveParam.Radius, curveTool_0.ShapeParam.SpExtendedDistance);
                double num = curveTool_0.CurveParam.StartAngle - arcSweepAngle;
                UnitPoint unitPoint = CircleHelper.PointOnCircle(curveTool_0.CurveParam.CenterPoint, curveTool_0.CurveParam.Radius, ConversionHelper.DegressToRadians(num));
                if (!ArcHelper.IsPointOnCurve(curveTool_0.CurveParam, unitPoint))
                {
                    num = curveTool_0.CurveParam.StartAngle + arcSweepAngle;
                    unitPoint = CircleHelper.PointOnCircle(curveTool_0.CurveParam.CenterPoint, curveTool_0.CurveParam.Radius, ConversionHelper.DegressToRadians(num));
                }
                return unitPoint;
            }
            double arcSweepAngle2 = ArcHelper.GetArcSweepAngle(curveTool_0.CurveParam.Radius, curveTool_0.ShapeParam.EpExtendedDistance);
            double num2 = curveTool_0.CurveParam.EndAngle - arcSweepAngle2;
            UnitPoint unitPoint2 = CircleHelper.PointOnCircle(curveTool_0.CurveParam.CenterPoint, curveTool_0.CurveParam.Radius, ConversionHelper.DegressToRadians(num2));
            if (!ArcHelper.IsPointOnCurve(curveTool_0.CurveParam, unitPoint2))
            {
                num2 = curveTool_0.CurveParam.EndAngle + arcSweepAngle2;
                unitPoint2 = CircleHelper.PointOnCircle(curveTool_0.CurveParam.CenterPoint, curveTool_0.CurveParam.Radius, ConversionHelper.DegressToRadians(num2));
            }
            return unitPoint2;
        }

        private static CurveTool CreateGeneratedCurve(CommonEnums.EArc3PDirection eArc3PDirection_0, UnitPoint unitPoint_0, UnitPoint unitPoint_1, UnitPoint unitPoint_2, double double_1)
        {
            CurveParameter curveParameter = new(unitPoint_0, double_1 / 2.0, unitPoint_1, unitPoint_2, eArc3PDirection_0)
            {
                IsGenerated = true
            };
            CurveParameter curveParameter_ = curveParameter;
            return CurveTool.GetCurve(curveParameter_);
        }

        private static LineTool Smethod26(LineTool lineTool_0, double double_1, CloseShapeTool closeShapeTool_0)
        {
            LineParameter lineParameter_ = OffsetHelper.OffsetLine(lineTool_0.LineParam, double_1 / 2.0, bool0: true, closeShapeTool_0);
            return LineTool.GetLine(lineParameter_);
        }

        private static CurveTool Smethod27(CurveTool curveTool_0, double double_1, CommonEnums.EArc3PDirection eArc3PDirection_0, bool bool_0 = true)
        {
            CurveParameter curveParameter_ = OffsetHelper.OffsetCurve(curveTool_0.CurveParam, double_1 / 2.0, bool_0, eArc3PDirection_0);
            return CurveTool.GetCurve(curveParameter_);
        }

        private static void Smethod28(IDrawObject idrawObject_0, IDrawObject idrawObject_1, IDrawObject idrawObject_2)
        {
            List<IDrawObject> list = [idrawObject_0, idrawObject_1, idrawObject_2];
            List<IDrawObject> list_ = list;
            ShapeHelper.ArrangeShapesInStartEndFormat(ref list_);
        }

        internal static bool ShouldRemoveTransitionsForBevel(BevelCuttingType bevel, bool isOuterContour)
        {
            return bevel switch
            {
                BevelCuttingType.Top => isOuterContour,
                BevelCuttingType.Bottom => !isOuterContour,
                BevelCuttingType.Side => true,
                _ => true
            };
        }
    }
}
