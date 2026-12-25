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
            if (OrientClockwise(closeShapeTool0.CloseShapeParam.DrawingObjects) is not var (source, direction))
            {
                return;
            }
            CloseShapeTool boundary = CreateBoundary(source);
            List<IDrawObject> destination = source.CloneWithSameId();
            InsertGeneratedCurves(source, destination, boundary, direction, double1);
            if (destination.Count == 0)
            {
                return;
            }
            ReplaceWithArcs(closeShapeTool0, destination, direction);
            CutEdgeNotCutEdgeHelper.UpdateGeneratedEdges(closeShapeTool0);
        }

        public static void AddGeneratedCurvesExtended(CloseShapeTool closeShapeTool0, double double1)
        {
            ArgumentNullException.ThrowIfNull(closeShapeTool0);
            if (closeShapeTool0.CloseShapeParam.DrawingObjects.All(drawObject9 => drawObject9.ShapeParam.SpExtendedDistance == 0.0 && drawObject9.ShapeParam.EpExtendedDistance == 0.0))
            {
                return;
            }
            closeShapeTool0.CloseShapeParam.DrawingObjects = ShapeHelper.ArrangeShapesInContinuousOrder(closeShapeTool0.CloseShapeParam.DrawingObjects, CommonEnums.EArc3PDirection.kCW, bool0: true);
            if (OrientClockwise(closeShapeTool0.CloseShapeParam.DrawingObjects) is not var (source, direction))
            {
                return;
            }
            CloseShapeTool boundary = CreateBoundary(source);
            List<IDrawObject> destination = source.CloneWithSameId();
            List<IDrawObject> original = source.CloneWithSameId();
            _ = source.RemoveAll(shape => shape.ShapeParam.IsReplacementObject);
            _ = destination.RemoveAll(shape => shape.ShapeParam.IsReplacementObject);
            InsertGeneratedCurves(source, destination, boundary, direction, double1);
            if (destination.Count > 0)
            {
                ReplaceWithArcs(closeShapeTool0, destination, direction);
            }
            else
            {
                closeShapeTool0.CloseShapeParam.DrawingObjects.Clear();
                closeShapeTool0.CloseShapeParam.DrawingObjects.AddRange(original);
            }
        }

        /// <summary>The contour running clockwise, or null when it has too few points to tell.</summary>
        private static (List<IDrawObject> Contour, CommonEnums.EArc3PDirection Direction)? OrientClockwise(List<IDrawObject> contour)
        {
            UnitPoint[] points = [.. ShapeHelper.GetShapePoints(contour)];
            if (points.Length < 2)
            {
                return null;
            }
            CommonEnums.EArc3PDirection direction = ShapeHelper.GetDirection(points[0].IsEqual(points[^1]) ? points[..^1] : points);
            if (direction == CommonEnums.EArc3PDirection.kCCW)
            {
                direction = CommonEnums.EArc3PDirection.kCW;
                ShapeHelper.ReverseShapes(ref contour);
            }
            return (contour, direction);
        }

        private static CloseShapeTool CreateBoundary(List<IDrawObject> contour)
        {
            return CloseShapeTool.CreateCloseShapeFromShapes(contour.CloneWithSameId())
                ?? throw new InvalidOperationException("Generated curve source must not be empty.");
        }

        private static void ReplaceWithArcs(CloseShapeTool contour, List<IDrawObject> shapes, CommonEnums.EArc3PDirection direction)
        {
            List<IDrawObject> arranged = ShapeHelper.ArrangeShapesInContinuousOrder(shapes, direction);
            List<IDrawObject> result = [.. arranged.Select(shape => shape.ObjectType == CommonEnums.EShape.Curve ? ArcHelper.ConvertCurveToArc((CurveTool)shape) : shape)];
            contour.CloseShapeParam.DrawingObjects.Clear();
            contour.CloseShapeParam.DrawingObjects.AddRange(result);
        }

        /// <summary>Puts an arc into each extended corner of <paramref name="destination"/>, where the offset segments cross.</summary>
        private static void InsertGeneratedCurves(List<IDrawObject> source, List<IDrawObject> destination,
            CloseShapeTool boundary, CommonEnums.EArc3PDirection direction, double kerf)
        {
            for (int i = 0; i < source.Count; i++)
            {
                IDrawObject incoming = source[i];
                IDrawObject outgoing = source[ShapeHelper.GetNextIndex(i, source.Count)];
                if ((incoming.ShapeParam.EpExtendedDistance == 0.0 && outgoing.ShapeParam.SpExtendedDistance == 0.0)
                    || incoming.ObjectType is not (CommonEnums.EShape.Line or CommonEnums.EShape.Curve)
                    || outgoing.ObjectType is not (CommonEnums.EShape.Line or CommonEnums.EShape.Curve))
                {
                    continue;
                }
                IDrawObject first = ShapeFactory.CreateShape(incoming.ObjectType, incoming.ShapeParam);
                IDrawObject second = ShapeFactory.CreateShape(outgoing.ObjectType, outgoing.ShapeParam);
                if (FindOffsetIntersection(OffsetByHalfKerf(first, kerf, direction, boundary), OffsetByHalfKerf(second, kerf, direction, boundary)) is not { } center)
                {
                    continue;
                }
                UnitPoint end = ExtensionPoint(first, atStart: false);
                UnitPoint start = ExtensionPoint(second, atStart: true);
                CurveTool corner = CreateGeneratedCurve(direction, center, end, start, kerf);
                if (destination.Find(shape => shape.Id == incoming.Id) is not { } previous || previous.ObjectType != incoming.ObjectType
                    || destination.Find(shape => shape.Id == outgoing.Id) is not { } next || next.ObjectType != outgoing.ObjectType)
                {
                    continue;
                }
                SetRestoredEndpoint(previous.ShapeParam, end, atStart: false, 0.0);
                SetRestoredEndpoint(next.ShapeParam, start, atStart: true, 0.0);
                incoming.ShapeParam.EpExtendedDistance = 0.0;
                outgoing.ShapeParam.SpExtendedDistance = 0.0;
                destination.Insert(destination.IndexOf(next), corner);
            }
        }

        private static IDrawObject OffsetByHalfKerf(IDrawObject segment, double kerf, CommonEnums.EArc3PDirection direction, CloseShapeTool boundary)
        {
            return segment.Clone() switch
            {
                LineTool line => LineTool.GetLine(OffsetHelper.OffsetLine(line.LineParam, kerf / 2.0, bool0: true, boundary)),
                CurveTool curve => CurveTool.GetCurve(OffsetHelper.OffsetCurve(curve.CurveParam, kerf / 2.0, true, direction)),
                _ => throw new InvalidOperationException("Only lines and curves get generated corners.")
            };
        }

        private static UnitPoint? FindOffsetIntersection(IDrawObject first, IDrawObject second)
        {
            UnitPoint intersection = UnitPoint.Empty;
            UnitPoint other = UnitPoint.Empty;
            bool found = (first, second) switch
            {
                (LineTool a, LineTool b) => IntersectionHelper.LineLineIntersection(a.LineParam, b.LineParam, CommonConstants.IntersectionTestTolerance, ref intersection) != 0
                    && intersection != UnitPoint.Empty,
                (CurveTool a, CurveTool b) => IntersectionHelper.CurveCurveIntersection(a.CurveParam, b.CurveParam, CommonConstants.IntersectionTestTolerance, ref intersection, ref other) != 0,
                (CurveTool curve, LineTool line) => IntersectionHelper.CurveLineIntersection(curve.CurveParam, line.LineParam, CommonConstants.IntersectionTestTolerance, ref intersection, ref other) != 0,
                (LineTool line, CurveTool curve) => IntersectionHelper.CurveLineIntersection(curve.CurveParam, line.LineParam, CommonConstants.IntersectionTestTolerance, ref intersection, ref other) != 0,
                _ => false
            };
            return found ? intersection : null;
        }

        /// <summary>Where the segment's extension begins, measured back from its start or end.</summary>
        private static UnitPoint ExtensionPoint(IDrawObject segment, bool atStart)
        {
            if (segment is CurveTool curve)
            {
                return ArcExtensionPoint(curve, atStart);
            }
            LineParameter line = ((LineTool)segment).LineParam;
            UnitPoint endpoint = atStart ? line.StartPoint : line.EndPoint;
            double angle = atStart
                ? LineHelper.LineAngle(line.StartPoint, line.EndPoint)
                : LineHelper.LineAngle(line.EndPoint, line.StartPoint);
            double distance = atStart ? line.SpExtendedDistance : line.EpExtendedDistance;
            return HitUtil.LineEndpointFloating(endpoint, ConversionHelper.DegressToRadians(angle), distance, bool0: false);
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
                    ArrangeStartToEnd(previousLine, transitionProbe, nextLine);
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
                    ArrangeStartToEnd(incomingLine, transitionProbe, outgoingCurve);
                    intersection = GetTransitionLineCurveIntersection(incomingLine, outgoingCurve, curveIsNext: true);
                    if (intersection.IsEmpty)
                    {
                        continue;
                    }
                }
                else if (nextProbe is LineTool outgoingLine && AsIntersectionCurve(previousProbe) is { } incomingCurve)
                {
                    ArrangeStartToEnd(incomingCurve, transitionProbe, outgoingLine);
                    intersection = GetTransitionLineCurveIntersection(outgoingLine, incomingCurve, curveIsNext: false);
                    if (intersection.IsEmpty)
                    {
                        continue;
                    }
                }
                else if (AsIntersectionCurve(previousProbe) is { } previousCurve && AsIntersectionCurve(nextProbe) is { } nextCurve)
                {
                    ArrangeStartToEnd(previousCurve, transitionProbe, nextCurve);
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
                ArcParameter arc => MeasureArcLength(from, to, arc.CenterPoint, arc.Radius, arc.Direction, original.ObjectType),
                CurveParameter curve => MeasureArcLength(from, to, curve.CenterPoint, curve.Radius, curve.Direction, original.ObjectType),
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

                if (filter != null ? filter(run.Previous) && filter(run.Next) : !IsTopOrBottomBevelOnly(run.Previous) && !IsTopOrBottomBevelOnly(run.Next))
                {
                    continue;
                }

                changed |= run.Transitions.Count == 1
                    ? ReplaceSingleTransition(transition, run.Previous, run.Next, contour)
                    : ReplaceTransitionRun(run.Previous, run.Next, run.Transitions, contour);
            }
            return changed;
        }

        private static bool IsTopOrBottomBevelOnly(IDrawObject shape)
        {
            return shape.ShapeParam.HasBevel() && shape.ShapeParam.Bevel.SideHeight == 0.0 && shape.ShapeParam.Bevel.AppliedOn != 2
                && (shape.ShapeParam.Bevel.TopHeight == 0.0 ? shape.ShapeParam.Bevel.BottomHeight != 0.0 : shape.ShapeParam.Bevel.BottomHeight == 0.0);
        }

        public static void RemoveReplaceGeneratedCurves(BevelCuttingType bevelCuttingType0, CloseShapeTool closeShapeTool0, bool bool0, bool bool1 = false)
        {
            ArgumentNullException.ThrowIfNull(closeShapeTool0);
            if (!ShouldRemoveTransitionsForBevel(bevelCuttingType0, closeShapeTool0.IsOuterShape))
            {
                return;
            }
            if (!bool0)
            {
                RemoveReplaceGeneratedCurves(closeShapeTool0, bool1);
            }
            else if (closeShapeTool0.CloseShapeParam.DrawingObjects.RemoveAll(shape => shape.ShapeParam.IsGeneratedObject()
                && shape.ObjectType is CommonEnums.EShape.Curve or CommonEnums.EShape.Arc) > 0)
            {
                closeShapeTool0.InvalidateContourRegion();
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

            if (previousProbe is LineTool previousLine && nextProbe is LineTool nextLine
                && CommonCutGuideHelper.CheckLinesAreParallelBasedOnGapDifference(previousLine, nextLine))
            {
                return false;
            }
            // Arcs take part in the intersections as curves.
            IDrawObject incoming = AsIntersectionCurve(previousProbe) ?? previousProbe;
            IDrawObject outgoing = AsIntersectionCurve(nextProbe) ?? nextProbe;
            ArrangeStartToEnd(incoming, transitionProbe, outgoing);
            return (!TurnsSharply(incoming, outgoing) && ReplaceWithTangents(transition, transitionProbe, previous, next, incoming, outgoing, contour, transitionIndex))
                || (FindRestoredCorner(incoming, outgoing) is { } intersection
                    ? TryRestoreConnectedEndpoints(previous, next, transitionProbe, intersection) && contour.Remove(transition)
                    : ReplaceWithTangents(transition, transitionProbe, previous, next, incoming, outgoing, contour, transitionIndex));
        }

        private static bool TurnsSharply(IDrawObject incoming, IDrawObject outgoing)
        {
            LineTool first = incoming as LineTool ?? ShapeHelper.GetLineSegmentFragmentFromCurve((CurveTool)incoming, bool0: false);
            LineTool second = outgoing as LineTool ?? ShapeHelper.GetLineSegmentFragmentFromCurve((CurveTool)outgoing, bool0: true);
            return LineHelper.GetAngleBetweenLines((LineTool)first.Clone(), (LineTool)second.Clone()) >= 45.0;
        }

        /// <summary>The corner the two neighbors made before the transition, or null when they do not cross.</summary>
        private static UnitPoint? FindRestoredCorner(IDrawObject incoming, IDrawObject outgoing)
        {
            UnitPoint first = UnitPoint.Empty;
            UnitPoint second = UnitPoint.Empty;
            switch (incoming, outgoing)
            {
                case (LineTool a, LineTool b):
                    UnitPoint corner = LineHelper.LinesIntersectPoint(a.LineParam.StartPoint, a.LineParam.EndPoint,
                        b.LineParam.StartPoint, b.LineParam.EndPoint, bool0: true, bool1: true);
                    return corner.IsEmpty ? null : corner;
                case (CurveTool curve, LineTool line):
                    return IntersectionHelper.CurveLineIntersection(curve, line, ref first, ref second, bool0: false) == 0 || first.IsEmpty
                        ? null
                        : IntersectionHelper.ChooseLineCurveIntersection(line, curve, first, second, bool_0: false);
                case (LineTool line, CurveTool curve):
                    return IntersectionHelper.CurveLineIntersection(curve, line, ref first, ref second, bool0: true) == 0 || first.IsEmpty
                        ? null
                        : IntersectionHelper.ChooseLineCurveIntersection(line, curve, first, second, bool_0: true);
                case (CurveTool a, CurveTool b):
                    return IntersectionHelper.CurveCurveIntersectionByConsideringCircles(a, b, ref first, ref second) == 0 || first.IsEmpty
                        ? null
                        : ChooseTransitionCurveIntersection(a, b, first, second);
                default:
                    return null;
            }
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
                    BuildTangentPair(curve) is not { Count: > 0 } tangentLines)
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
            if (BuildTangentPair(transitionProbe) is not { Count: > 1 } replacements ||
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

        private static List<LineTool>? BuildTangentPair(CurveTool curveTool_0)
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

        private static double MeasureArcLength(UnitPoint unitPoint_0, UnitPoint unitPoint_1, UnitPoint unitPoint_2, double double_1, CommonEnums.EArc3PDirection eArc3PDirection_0, CommonEnums.EShape eShape_0)
        {
            if (eShape_0 == CommonEnums.EShape.Curve)
            {
                CurveTool curve = CurveTool.GetCurve(new CurveParameter(unitPoint_2, double_1, unitPoint_0, unitPoint_1, eArc3PDirection_0));
                return ArcHelper.GetCurveLenght(curve.CurveParam);
            }
            ArcTool arc = ArcTool.GetArc(new ArcParameter(unitPoint_2, double_1, unitPoint_0, unitPoint_1, eArc3PDirection_0));
            return ArcHelper.GetArcLenght(arc.ArcParam);
        }

        private static UnitPoint ArcExtensionPoint(CurveTool curve, bool atStart)
        {
            CurveParameter parameter = curve.CurveParam;
            double sweep = ArcHelper.GetArcSweepAngle(parameter.Radius, atStart ? curve.ShapeParam.SpExtendedDistance : curve.ShapeParam.EpExtendedDistance);
            double endpointAngle = atStart ? parameter.StartAngle : parameter.EndAngle;
            UnitPoint point = CircleHelper.PointOnCircle(parameter.CenterPoint, parameter.Radius, ConversionHelper.DegressToRadians(endpointAngle - sweep));
            return ArcHelper.IsPointOnCurve(parameter, point)
                ? point
                : CircleHelper.PointOnCircle(parameter.CenterPoint, parameter.Radius, ConversionHelper.DegressToRadians(endpointAngle + sweep));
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

        private static void ArrangeStartToEnd(IDrawObject previous, IDrawObject transition, IDrawObject next)
        {
            List<IDrawObject> shapes = [previous, transition, next];
            ShapeHelper.ArrangeShapesInStartEndFormat(ref shapes);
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
