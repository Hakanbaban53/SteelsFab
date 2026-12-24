using System;
using System.Collections.Generic;
using System.Linq;

namespace SteelsCAM.CadCam.Shared.Core
{
    internal partial class SplineParameter
    {
        private const int MaxCamSubdivisionDepth = 32;
        private const int MaxCamPolylineSegments = 32_768;

        internal UnitPoint[]? ApproximateForCam(double maxDeviation)
        {
            int count = mControlPoints?.Count ?? 0;
            if (mControlPoints == null || mDegree is < 1 or > MaxDegree || count <= mDegree || count > MaxCamPolylineSegments)
            {
                return null;
            }

            IReadOnlyList<double> knots = NurbsKnots;
            IReadOnlyList<double> sourceWeights = NurbsWeights;
            if (knots.Count != count + mDegree + 1 || sourceWeights.Count != count ||
                sourceWeights.Any(weight => !(weight > 0) || !double.IsFinite(weight)))
            {
                return null;
            }

            // A common weight scale leaves the curve unchanged and keeps blends out of the subnormal range.
            double largestWeight = sourceWeights.Max();
            double[] weights = [.. sourceWeights.Select(weight => weight / largestWeight)];
            if (weights.Any(weight => weight < 1e-150) || !double.IsFinite(knots[^1] - knots[0]))
            {
                return null;
            }

            // Reject coordinates where rounding during extraction can use the tolerance budget.
            double coordinateLimit = maxDeviation / 1e-12;
            if (mControlPoints.Any(point => !(Math.Abs(point.XWhole) <= coordinateLimit) ||
                !(Math.Abs(point.YWhole) <= coordinateLimit)))
            {
                return null;
            }

            for (int i = 1; i < knots.Count; i++)
            {
                if (!double.IsFinite(knots[i] - knots[i - 1]) || knots[i] < knots[i - 1])
                {
                    return null;
                }
            }

            int lastSpan = count - 1;
            while (lastSpan >= mDegree && knots[lastSpan] == knots[lastSpan + 1])
            {
                lastSpan--;
            }

            // Budget for the floating-point calculations and reuse of a shared span endpoint.
            double chordTolerance = maxDeviation * 0.95;
            double joinTolerance = maxDeviation * 0.01;
            List<UnitPoint> points = [];
            Span<WeightedPoint> controls = stackalloc WeightedPoint[mDegree + 1];
            Span<WeightedPoint> work = stackalloc WeightedPoint[mDegree + 1];
            for (int span = mDegree; span <= lastSpan; span++)
            {
                double start = knots[span], end = knots[span + 1];
                if (start == end)
                {
                    continue;
                }
                // A Bézier control point is the blossom at degree - i copies of start and i copies of end.
                for (int i = 0; i <= mDegree; i++)
                {
                    controls[i] = EvaluateBlossom(knots, weights, span, start, end, i, work);
                    if (!controls[i].IsFinite)
                    {
                        return null;
                    }
                }
                UnitPoint first = controls[0].Position;
                if (points.Count == 0)
                {
                    points.Add(first);
                }

                if (Distance(first, points[^1]) > joinTolerance)
                {
                    return null;
                }

                UnitPoint last = controls[^1].Position;
                if (IsPeriodic && span == lastSpan)
                {
                    if (Distance(last, points[0]) > joinTolerance)
                    {
                        return null;
                    }

                    last = points[0];
                }
                if (!AppendCamChords(controls, points[^1], last, chordTolerance, 0, points))
                {
                    return null;
                }
            }
            return points.Count > 1 ? [.. points] : null;
        }

        private static bool AppendCamChords(ReadOnlySpan<WeightedPoint> controls, UnitPoint start, UnitPoint end,
            double tolerance, int depth, List<UnitPoint> points)
        {
            if (points.Count > MaxCamPolylineSegments)
            {
                return false;
            }

            if (HullFitsChord(controls, start, end, tolerance))
            {
                if (start.XWhole != end.XWhole || start.YWhole != end.YWhole)
                {
                    points.Add(end);
                }

                return true;
            }
            if (depth == MaxCamSubdivisionDepth)
            {
                return false;
            }

            Span<WeightedPoint> left = stackalloc WeightedPoint[controls.Length];
            Span<WeightedPoint> right = stackalloc WeightedPoint[controls.Length];
            Span<WeightedPoint> work = stackalloc WeightedPoint[controls.Length];
            controls.CopyTo(work);
            left[0] = work[0];
            right[^1] = work[^1];
            for (int level = 1; level < controls.Length; level++)
            {
                int last = controls.Length - 1 - level;
                for (int i = 0; i <= last; i++)
                {
                    work[i] = WeightedPoint.Blend(work[i], work[i + 1], 0.5);
                }

                left[level] = work[0];
                right[last] = work[last];
            }

            WeightedPoint middle = left[^1];
            return middle.IsFinite &&
                AppendCamChords(left, start, middle.Position, tolerance, depth + 1, points) &&
                AppendCamChords(right, middle.Position, end, tolerance, depth + 1, points);
        }

        private static bool HullFitsChord(ReadOnlySpan<WeightedPoint> controls, UnitPoint start, UnitPoint end, double tolerance)
        {
            double dx = end.XWhole - start.XWhole;
            double dy = end.YWhole - start.YWhole;
            double length = double.Hypot(dx, dy);
            if (length == 0)
            {
                tolerance = 0; // A closed span with distinct controls needs at least two chords.
            }

            double ux = length > 0 ? dx / length : 0;
            double uy = length > 0 ? dy / length : 0;
            // The rational curve lies in its control hull. A chord's tolerance capsule is convex.
            foreach (WeightedPoint control in controls)
            {
                double x = control.X - start.XWhole;
                double y = control.Y - start.YWhole;
                double along = Math.Clamp((x * ux) + (y * uy), 0, length);
                if (!(double.Hypot(x - (along * ux), y - (along * uy)) <= tolerance))
                {
                    return false;
                }
            }
            return true;
        }

        private static double Distance(UnitPoint a, UnitPoint b)
        {
            return double.Hypot(a.XWhole - b.XWhole, a.YWhole - b.YWhole);
        }
    }
}
