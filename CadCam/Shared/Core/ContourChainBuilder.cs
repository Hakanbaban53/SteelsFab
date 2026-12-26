using SteelsFab.CadCam.Shared.ShapeHelpers;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace SteelsFab.CadCam.Shared.Core
{
    /// <summary>
    /// Joins loose segments into chains, first inside each quadrant and then chain to chain, and reads closed contours from them.
    /// </summary>
    internal static class ContourChainBuilder
    {
        /// <summary>How another chain attaches to the chain being built.</summary>
        private enum Join
        {
            None,
            PrependReversed,
            Prepend,
            Append,
            AppendReversed
        }

        private readonly record struct ChainMatch(Join Join, int Index, double Gap);

        private readonly record struct SegmentMatch(QuadrantDrawingObject Segment, int Index, double Gap);

        public static CloseShapeTestResult IsCloseShape(double tolerance, QuadrantMatrix quadrantMatrix)
        {
            System.ArgumentNullException.ThrowIfNull(quadrantMatrix);
            return quadrantMatrix.Quadrants.IsNullOrEmpty() ? new CloseShapeTestResult() : Test(tolerance, quadrantMatrix);
        }

        /// <summary>The segments of each contour, followed by the shapes that are closed on their own.</summary>
        public static List<List<IDrawObject>>? GetContours(bool keepOpenChains, double tolerance, QuadrantMatrix quadrantMatrix, CancellationToken cancellationToken)
        {
            System.ArgumentNullException.ThrowIfNull(quadrantMatrix);
            Dictionary<string, IDrawObject> closedShapes = [];
            if (ChainQuadrants(tolerance, quadrantMatrix, closedShapes, cancellationToken) is not { } pieces
                || !MergeChains(keepOpenChains, tolerance, pieces, out List<List<QuadrantDrawingObject>> contours, cancellationToken)
                || contours.Count == 0)
            {
                return null;
            }
            List<List<IDrawObject>> result = [.. contours.Select(Shapes)];
            result.AddRange(closedShapes.Values.Select(shape => new List<IDrawObject> { shape }));
            return result;
        }

        public static List<CloseShapeTool>? GetCloseShapes(IReadOnlyList<IDrawObject> shapes)
        {
            return GetCloseShapes(Configuration.GetConfiguration().ToleranceValue, shapes);
        }

        public static List<CloseShapeTool>? GetCloseShapes(double tolerance, IReadOnlyList<IDrawObject> shapes)
        {
            return GetCloseShapes(tolerance, includeMarking: false, includeOpenShapes: false, shapes);
        }

        public static List<CloseShapeTool>? GetCloseShapes(double tolerance, bool includeMarking, bool includeOpenShapes, IReadOnlyList<IDrawObject> shapes)
        {
            List<IDrawObject> selected = (includeMarking, includeOpenShapes) switch
            {
                (false, false) => shapes.ExcludeDrawingObjects(CommonEnums.EOperationMode.Marking, CommonEnums.EOperationMode.OpenShape),
                (false, true) => shapes.ExcludeDrawingObjects(CommonEnums.EOperationMode.Marking),
                (true, false) => shapes.ExcludeDrawingObjects(CommonEnums.EOperationMode.OpenShape),
                _ => shapes.ExcludeDrawingObjects(CommonEnums.EShape.Dimension, CommonEnums.EShape.Insert, CommonEnums.EShape.MText)
            };
            if (selected.IsNullOrEmpty())
            {
                return null;
            }
            List<QuadrantDrawingObject>? segments = QuadrantDrawingObjectHelper.ConvertDrawingObjectsToQuadrantDrawingObjects(CommonEnums.QuadrantWiseOperationType.CreateCloseShape, selected);
            if (segments.IsNullOrEmpty() || QuadrantMatrixHelper.DistributeDrawingObjects(segments) is not { } matrix)
            {
                return null;
            }
            CloseShapeTestResult result = Test(tolerance, matrix);
            return result.IsPassed ? result.CloseShapes : null;
        }

        /// <summary>Passes when every segment belongs to a closed contour that does not cross itself.</summary>
        private static CloseShapeTestResult Test(double tolerance, QuadrantMatrix quadrantMatrix)
        {
            CloseShapeTestResult result = new();
            Dictionary<string, IDrawObject> closedShapes = [];
            List<List<QuadrantDrawingObject>> pieces = ChainQuadrants(tolerance, quadrantMatrix, closedShapes, CancellationToken.None)!;
            if (!MergeChains(keepOpenChains: false, tolerance, pieces, out List<List<QuadrantDrawingObject>> contours, CancellationToken.None)
                || pieces.Count > 0)
            {
                return result;
            }
            result.SelftIntersectingObjects = [.. contours
                .Select(contour => FindSelfIntersections(tolerance, contour))
                .Where(found => found.Count > 0)];
            result.IsPassed = result.SelftIntersectingObjects.Count == 0;
            if (result.IsPassed)
            {
                result.CloseShapes = CreateContours(contours);
                result.CloseShapes.AddRange(CreateContours([.. closedShapes.Values]));
            }
            return result;
        }

        /// <summary>The chains found inside the quadrants, or null when cancelled.</summary>
        private static List<List<QuadrantDrawingObject>>? ChainQuadrants(double tolerance, QuadrantMatrix quadrantMatrix,
            Dictionary<string, IDrawObject> closedShapes, CancellationToken cancellationToken)
        {
            List<List<QuadrantDrawingObject>> chains = [];
            foreach (Quadrant quadrant in quadrantMatrix.Quadrants.Values)
            {
                quadrant.IsProcessed = true;
                if (!quadrant.QuadrantDrawingObjects.IsNullOrEmpty())
                {
                    if (cancellationToken.IsCancelled())
                    {
                        return null;
                    }
                    ChainQuadrant(tolerance, quadrant, closedShapes, chains, cancellationToken);
                }
            }
            return chains;
        }

        private static void ChainQuadrant(double tolerance, Quadrant quadrant, Dictionary<string, IDrawObject> closedShapes,
            List<List<QuadrantDrawingObject>> chains, CancellationToken cancellationToken)
        {
            List<QuadrantDrawingObject> waiting = [.. quadrant.QuadrantDrawingObjects.Values];
            Dictionary<string, object> ownIds = waiting.ToDictionary(segment => segment.Id, segment => (object)segment);
            List<QuadrantDrawingObject> chain = [];
            QuadrantDrawingObject? tip = null;

            void EndChain()
            {
                if (chain.Count > 0)
                {
                    chains.Add([.. chain]);
                }
                chain.Clear();
                tip = null;
            }

            while (waiting.Count > 0)
            {
                if (cancellationToken.IsCancelled())
                {
                    return;
                }
                if (tip == null)
                {
                    QuadrantDrawingObject start = waiting[0];
                    waiting.RemoveAt(0);
                    if (start.CloseShapeData.IsAlreadyCloseShape)
                    {
                        _ = closedShapes.TryAdd(start.Id, start.DrawingObject);
                        continue;
                    }
                    if (start.CloseShapeData.IsLeftOverObject)
                    {
                        continue;
                    }
                    start.CloseShapeData.IsLeftOverObject = true;
                    chain.Add(start);
                    tip = start;
                }

                // A segment from a neighboring quadrant closes this chain; the chains are merged later.
                List<QuadrantDrawingObject> neighbors = QuadrantMatrixHelper.GetSharedQuadrantDrawingObjects(quadrant, tip, ownIds);
                if (FindNextSegment(tolerance, tip, waiting, neighbors) is not var (next, fromThisQuadrant))
                {
                    EndChain();
                    continue;
                }
                next.Segment.CloseShapeData.IsLeftOverObject = true;
                chain.Add(next.Segment);
                if (fromThisQuadrant)
                {
                    waiting.RemoveAt(next.Index);
                    tip = next.Segment;
                }
                else
                {
                    EndChain();
                }
            }
            EndChain();
        }

        /// <summary>A segment that touches exactly wins, then the nearest one; this quadrant wins ties.</summary>
        private static (SegmentMatch Match, bool FromThisQuadrant)? FindNextSegment(double tolerance, QuadrantDrawingObject tip,
            List<QuadrantDrawingObject> waiting, List<QuadrantDrawingObject> neighbors)
        {
            if (FindTouching(tip, waiting) is { } touching)
            {
                return (touching, true);
            }
            if (FindTouching(tip, neighbors) is { } touchingNeighbor)
            {
                return (touchingNeighbor, false);
            }
            SegmentMatch? nearest = FindNearest(tolerance, tip, waiting);
            SegmentMatch? nearestNeighbor = FindNearest(tolerance, tip, neighbors);
            return nearest is { } own && !(nearestNeighbor?.Gap < own.Gap)
                ? (own, true)
                : nearestNeighbor is { } other ? (other, false) : null;
        }

        private static bool CanJoinChain(QuadrantDrawingObject segment)
        {
            return !segment.CloseShapeData.IsLeftOverObject && !segment.CloseShapeData.IsAlreadyCloseShape;
        }

        private static SegmentMatch? FindTouching(QuadrantDrawingObject tip, List<QuadrantDrawingObject> candidates)
        {
            ParallelLoopResult search = Parallel.For(0, candidates.Count, (index, loop) =>
            {
                if (CanJoinChain(candidates[index]) && Touch(tip, candidates[index]))
                {
                    loop.Break();
                }
            });
            return search.LowestBreakIteration is long first ? new SegmentMatch(candidates[(int)first], (int)first, 0.0) : null;
        }

        private static SegmentMatch? FindNearest(double tolerance, QuadrantDrawingObject tip, List<QuadrantDrawingObject> candidates)
        {
            SegmentMatch?[] matches = new SegmentMatch?[candidates.Count];
            _ = Parallel.For(0, candidates.Count, index =>
            {
                if (CanJoinChain(candidates[index]) && FindGap(tolerance, tip, candidates[index]) is { } gap)
                {
                    matches[index] = new SegmentMatch(candidates[index], index, gap);
                }
            });
            return matches.Where(match => match != null).MinBy(match => match!.Value.Gap);
        }

        /// <summary>
        /// Merges the pieces into contours, removing them from <paramref name="pieces"/>. An open chain stays in
        /// <paramref name="pieces"/>; unless open chains are kept, one that stops in the middle of the work fails the merge.
        /// </summary>
        private static bool MergeChains(bool keepOpenChains, double tolerance, List<List<QuadrantDrawingObject>> pieces,
            out List<List<QuadrantDrawingObject>> contours, CancellationToken cancellationToken)
        {
            contours = [];
            List<QuadrantDrawingObject>? chain = null;
            while (pieces.Count > 0)
            {
                if (cancellationToken.IsCancelled())
                {
                    return false;
                }
                if (chain == null)
                {
                    chain = pieces[0];
                    pieces.RemoveAt(0);
                }
                ChainMatch match = FindNextChain(tolerance, chain, pieces);
                if (cancellationToken.IsCancelled())
                {
                    return false;
                }
                if (match.Join == Join.None)
                {
                    if (!keepOpenChains && !IsClosed(tolerance, chain))
                    {
                        return false;
                    }
                    if (chain.Count > 0)
                    {
                        contours.Add([.. chain]);
                    }
                    chain = null;
                    continue;
                }
                Attach(chain, pieces[match.Index], match.Join);
                pieces.RemoveAt(match.Index);
            }
            if (chain is { Count: > 0 })
            {
                (keepOpenChains || IsClosed(tolerance, chain) ? contours : pieces).Add([.. chain]);
            }
            return true;
        }

        private static void Attach(List<QuadrantDrawingObject> chain, List<QuadrantDrawingObject> other, Join join)
        {
            IEnumerable<QuadrantDrawingObject> ordered = join is Join.PrependReversed or Join.AppendReversed
                ? Enumerable.Reverse(other)
                : other;
            chain.InsertRange(join is Join.PrependReversed or Join.Prepend ? 0 : chain.Count, ordered);
        }

        /// <summary>The first chain that touches exactly, else the one with the smallest gap.</summary>
        private static ChainMatch FindNextChain(double tolerance, List<QuadrantDrawingObject> chain, List<List<QuadrantDrawingObject>> candidates)
        {
            ChainMatch[] matches = new ChainMatch[candidates.Count];
            ParallelLoopResult search = Parallel.For(0, candidates.Count, (index, loop) =>
            {
                // In the order of the Join values.
                (QuadrantDrawingObject Mine, QuadrantDrawingObject Theirs)[] ends =
                [
                    (chain[0], candidates[index][0]),
                    (chain[0], candidates[index][^1]),
                    (chain[^1], candidates[index][0]),
                    (chain[^1], candidates[index][^1])
                ];
                for (int i = 0; i < ends.Length; i++)
                {
                    if (Touch(ends[i].Mine, ends[i].Theirs))
                    {
                        matches[index] = new ChainMatch((Join)(i + 1), index, 0.0);
                        loop.Break();
                        return;
                    }
                }
                for (int i = 0; i < ends.Length; i++)
                {
                    // On equal gaps the later pair wins.
                    if (FindGap(tolerance, ends[i].Mine, ends[i].Theirs) is { } gap
                        && (matches[index].Join == Join.None || gap <= matches[index].Gap))
                    {
                        matches[index] = new ChainMatch((Join)(i + 1), index, gap);
                    }
                }
            });
            return search.LowestBreakIteration is long exact
                ? matches[exact]
                : matches.Where(match => match.Join != Join.None).OrderBy(match => match.Gap).FirstOrDefault();
        }

        private static bool IsClosed(double tolerance, List<QuadrantDrawingObject> chain)
        {
            if (chain.Count == 0 || (chain.Count == 1 && !ShapeHelper.CanArcOrCurveMakeCircle(tolerance, chain[0].DrawingObject)))
            {
                return false;
            }
            if (chain[0].CloseShapeData.StartPointEndPointPair is not { } first
                || chain[^1].CloseShapeData.StartPointEndPointPair is not { } last)
            {
                return false;
            }
            UnitPoint start = first.StartPoint;
            UnitPoint end = first.EndPoint;
            if (chain.Count == 2)
            {
                // With two segments both ends have to meet.
                return ((start.IsConnected(last.EndPoint) || start.IsConnected(last.StartPoint))
                        && (end.IsConnected(last.StartPoint) || end.IsConnected(last.EndPoint)))
                    || ((start.IsConnected(last.EndPoint, tolerance) || start.IsConnected(last.StartPoint, tolerance))
                        && (end.IsConnected(last.StartPoint, tolerance) || end.IsConnected(last.EndPoint, tolerance)));
            }
            if (start.IsConnected(last.EndPoint) || start.IsConnected(last.StartPoint)
                || end.IsConnected(last.StartPoint) || end.IsConnected(last.EndPoint))
            {
                return true;
            }
            if (chain[1].CloseShapeData.StartPointEndPointPair is not { } second
                || chain[^2].CloseShapeData.StartPointEndPointPair is not { } penultimate)
            {
                return false;
            }
            // The free end of an end segment is the one that does not touch its neighbor in the chain.
            UnitPoint freeStart = StartTouches(tolerance, first, second) ? end : start;
            UnitPoint freeEnd = StartTouches(tolerance, last, penultimate) ? last.EndPoint : last.StartPoint;
            return freeStart.IsConnected(freeEnd, tolerance);
        }

        private static bool StartTouches(double tolerance, StartPointEndPointPair segment, StartPointEndPointPair neighbor)
        {
            UnitPoint start = segment.StartPoint;
            return start.IsConnected(neighbor.EndPoint) || start.IsConnected(neighbor.StartPoint)
                || start.IsConnected(neighbor.EndPoint, tolerance) || start.IsConnected(neighbor.StartPoint, tolerance);
        }

        private static bool Touch(QuadrantDrawingObject first, QuadrantDrawingObject second)
        {
            return first.CloseShapeData.StartPointEndPointPair is { } a && second.CloseShapeData.StartPointEndPointPair is { } b
                && (a.EndPoint.IsConnected(b.StartPoint) || a.EndPoint.IsConnected(b.EndPoint)
                    || a.StartPoint.IsConnected(b.EndPoint) || a.StartPoint.IsConnected(b.StartPoint));
        }

        /// <summary>The smallest distance between two ends that is within the tolerance.</summary>
        private static double? FindGap(double tolerance, QuadrantDrawingObject first, QuadrantDrawingObject second)
        {
            if (first.CloseShapeData.StartPointEndPointPair is not { } a || second.CloseShapeData.StartPointEndPointPair is not { } b)
            {
                return null;
            }
            double? smallest = null;
            foreach ((UnitPoint from, UnitPoint to) in new[]
            {
                (a.EndPoint, b.StartPoint),
                (a.EndPoint, b.EndPoint),
                (a.StartPoint, b.EndPoint),
                (a.StartPoint, b.StartPoint)
            })
            {
                double distance = double.NaN;
                if (from.IsConnected(to, tolerance, ref distance) && !(distance >= smallest))
                {
                    smallest = distance;
                }
            }
            return smallest;
        }

        /// <summary>The segments of a contour that cross a later segment, and the ones they cross.</summary>
        private static List<IShapeParameter> FindSelfIntersections(double tolerance, List<QuadrantDrawingObject> contour)
        {
            IShapeParameter[] parameters = [.. contour.SelectMany(segment => segment.CloseShapeData.LightWeightShapeParameters)];
            HashSet<IShapeParameter> found = [];
            for (int i = 0; i < parameters.Length; i++)
            {
                IShapeParameter target = parameters[i];
                IShapeParameter[] crossing = [.. parameters.Skip(i + 1).AsParallel().AsOrdered().Where(other => Cross(tolerance, target, other))];
                if (crossing.Length > 0)
                {
                    _ = found.Add(target);
                    found.UnionWith(crossing);
                }
            }
            return [.. found];
        }

        private static bool Cross(double tolerance, IShapeParameter first, IShapeParameter second)
        {
            return (first, second) switch
            {
                (LightLineParameter a, LightLineParameter b) => !ShapeIntersectionHelper.IsValidLineLineIntersectionExtended(a, b, tolerance),
                (LightLineParameter line, LightCurveParameter curve) => !ShapeIntersectionHelper.IsValidLineCurveIntersetionExtended(line, curve, tolerance),
                (LightCurveParameter curve, LightLineParameter line) => !ShapeIntersectionHelper.IsValidLineCurveIntersetionExtended(line, curve, tolerance),
                (LightCurveParameter a, LightCurveParameter b) => !ShapeIntersectionHelper.IsValidCurveCurveIntersectionExtended(a, b, tolerance),
                _ => false
            };
        }

        private static List<IDrawObject> Shapes(List<QuadrantDrawingObject> contour)
        {
            return [.. contour.Select(segment => segment.DrawingObject)];
        }

        private static List<CloseShapeTool> CreateContours(List<List<QuadrantDrawingObject>> contours)
        {
            return [.. contours.AsParallel().AsOrdered()
                .Select(contour => CloseShapeTool.CreateCloseShapeFromShapes(isSilent: false, Shapes(contour)))
                .OfType<CloseShapeTool>()];
        }

        private static List<CloseShapeTool> CreateContours(List<IDrawObject> closedShapes)
        {
            return [.. closedShapes.AsParallel().AsOrdered().Select(CloseShapeTool.CreateCloseShapeFromDrawObject)];
        }
    }
}
