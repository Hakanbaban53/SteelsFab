using SteelsFab.CadCam.Shared.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace SteelsFab.CadCam.Shared.ShapeHelpers
{
    /// <summary>Finds the contours that are copies of a reference contour, moved or rotated.</summary>
    internal static class CompareShapeHelper
    {
        /// <summary>The kinds of segment, in the order they are preferred for finding the rotation.</summary>
        private enum Kind
        {
            Line,
            Curve,
            Circle,
            Ellipse
        }

        /// <summary>One segment of a contour. <paramref name="Angle"/> is what the rotation is read from.</summary>
        private sealed record Segment(IDrawObject Shape, Kind Kind, double Size, double SecondSize, double Angle);

        /// <summary>
        /// Returns the reference and every contour congruent to it, and sets the <c>RotationAngle</c> of each copy.
        /// </summary>
        internal static List<CloseShapeTool> FindMatchingContours(List<CloseShapeTool> contours, CloseShapeTool reference)
        {
            if (reference == null || contours.IsNullOrEmpty() || Describe(reference) is not { } segments)
            {
                return [];
            }
            ILookup<Kind, Segment> referenceKinds = SortByKind(segments);
            IGrouping<Kind, Segment>[] kinds = [.. referenceKinds.OrderBy(group => group.Key)];
            // A kind with one segment gives the rotation directly; otherwise the rarest kind is tried segment by segment.
            IGrouping<Kind, Segment>? single = kinds.FirstOrDefault(group => group.Count() == 1);
            IGrouping<Kind, Segment>? rarest = kinds.MinBy(group => group.Count());

            List<CloseShapeTool> matches = [];
            foreach (CloseShapeTool contour in contours)
            {
                if (contour == reference)
                {
                    matches.Add(contour);
                    continue;
                }
                if (reference.CloseShapeParam.DrawingObjects.Count != contour.CloseShapeParam.DrawingObjects.Count
                    || Describe(contour) is not { } candidates)
                {
                    continue;
                }
                ILookup<Kind, Segment> candidateKinds = SortByKind(candidates);
                if (!Enum.GetValues<Kind>().All(kind => SameSizes([.. referenceKinds[kind]], [.. candidateKinds[kind]])))
                {
                    continue;
                }
                if (single != null)
                {
                    contour.RotationAngle = single.First().Angle - candidateKinds[single.Key].First().Angle;
                }
                else if (rarest == null
                    || !TryMatchRotation(reference, segments, rarest.First(), contour, candidates, candidateKinds[rarest.Key]))
                {
                    continue;
                }
                matches.Add(contour);
            }
            return matches;
        }

        /// <summary>The segments in drawing order, or null when the contour has a shape that cannot be compared.</summary>
        private static List<Segment>? Describe(CloseShapeTool contour)
        {
            List<Segment> segments = [];
            foreach (IDrawObject shape in contour.CloseShapeParam.DrawingObjects.Where(shape => !shape.ShapeParam.IsGenerated))
            {
                double PointAngle()
                {
                    return LineHelper.LineAngle(contour.CenterOfGravityPoint, shape.ShapeParam.Points[0]);
                }

                Segment? segment = shape switch
                {
                    { ObjectType: CommonEnums.EShape.Line } =>
                        new(shape, Kind.Line, ((LineParameter)shape.ShapeParam).Length, 0.0, PointAngle()),
                    ArcTool arc when shape.ObjectType == CommonEnums.EShape.Arc =>
                        new(shape, Kind.Curve, arc.ArcParam.Radius, ArcHelper.GetCurveLenght(arc.ArcParam.Radius, Math.Abs(arc.ArcParam.SweepAngle) % 360.0), PointAngle()),
                    CurveTool curve when shape.ObjectType == CommonEnums.EShape.Curve =>
                        new(shape, Kind.Curve, curve.CurveParam.Radius, ArcHelper.GetCurveLenght(curve.CurveParam), curve.CurveParam.StartAngle),
                    { ObjectType: CommonEnums.EShape.Circle } =>
                        new(shape, Kind.Circle, ((CircleParameter)shape.ShapeParam).Radius, 0.0, PointAngle()),
                    EllipseTool ellipse when shape.ObjectType == CommonEnums.EShape.Ellipse =>
                        new(shape, Kind.Ellipse, ellipse.EllipseParam.XRadius, ellipse.EllipseParam.YRadius, PointAngle()),
                    _ => null
                };
                if (segment == null)
                {
                    return null;
                }
                segments.Add(segment);
            }
            return segments;
        }

        /// <summary>Groups by kind, largest first; lines and curves of one size are ordered by angle too.</summary>
        private static ILookup<Kind, Segment> SortByKind(List<Segment> segments)
        {
            Precision4ComparerDescending comparer = new();
            return segments
                .OrderByDescending(segment => segment.Size, comparer)
                .ThenByDescending(segment => segment.SecondSize, comparer)
                .ThenByDescending(segment => segment.Kind is Kind.Line or Kind.Curve ? segment.Angle : 0.0, comparer)
                .ToLookup(segment => segment.Kind);
        }

        private static bool SameSizes(Segment[] first, Segment[] second)
        {
            return first.Length == second.Length
                && first.Zip(second).All(pair => pair.First.Size.EqualsInPrecision4(pair.Second.Size)
                    && pair.First.SecondSize.EqualsInPrecision4(pair.Second.SecondSize));
        }

        /// <summary>
        /// Looks for a candidate segment whose rotation against <paramref name="first"/> also brings the following segment into place.
        /// </summary>
        private static bool TryMatchRotation(CloseShapeTool reference, List<Segment> segments, Segment first,
            CloseShapeTool contour, List<Segment> candidates, IEnumerable<Segment> sameKind)
        {
            double followingAngle = FollowingAngle(reference, segments, first);
            foreach (Segment candidate in sameKind)
            {
                double rotation = Turn(first.Angle, candidate.Angle);
                if (Turn(followingAngle, FollowingAngle(contour, candidates, candidate)).EqualsInPrecision4Rounded(rotation))
                {
                    contour.RotationAngle = rotation;
                    return true;
                }
            }
            return false;
        }

        private static double FollowingAngle(CloseShapeTool contour, List<Segment> segments, Segment segment)
        {
            Segment following = segments[(segments.IndexOf(segment) + 1) % segments.Count];
            return LineHelper.LineAngle(contour.CenterOfGravityPoint, following.Shape.ShapeParam.Points[0]);
        }

        /// <summary>The angle from <paramref name="from"/> back to <paramref name="to"/>, in [0, 360).</summary>
        private static double Turn(double to, double from)
        {
            double turn = (to < from) ? (to - (from - 360.0)) : (to - from);
            if (turn < 0.0)
            {
                turn += 360.0;
            }
            return turn % 360.0;
        }
    }
}
