using SteelsFab.CadCam.CAM.Nesting;
using SteelsFab.CadCam.CAM.Parts;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.Graphics.Geometry;
using System;
using System.Collections.Generic;
using System.Linq;
using SteelsFab.CadCam.Shared.ShapeHelpers;

namespace SteelsFab.CadCam.CAM.Commands
{
    /// <summary>Geometry shared by the free and the rectangular common cut commands.</summary>
    internal static class CommonCutGeometry
    {
        // Extra line relations, outside the named values of IntersectionResult.
        public const IntersectionDetectionHelper.IntersectionResult SameSegment = (IntersectionDetectionHelper.IntersectionResult)9;
        public const IntersectionDetectionHelper.IntersectionResult Touching = (IntersectionDetectionHelper.IntersectionResult)10;
        public const IntersectionDetectionHelper.IntersectionResult Overlapping = (IntersectionDetectionHelper.IntersectionResult)11;

        /// <summary>The same outline, starting at its leftmost line.</summary>
        public static List<IDrawObject> StartAtLeftmostLine(List<IDrawObject> outline)
        {
            IDrawObject leftmost = outline.OfType<LineTool>()
                .Select(line => (Line: line, Bounds: line.GetBoundingRect()))
                .OrderBy(entry => entry.Bounds.X).ThenBy(entry => entry.Bounds.Y).ThenBy(entry => entry.Bounds.Width)
                .First().Line;
            int start = outline.IndexOf(leftmost);
            return start == 0 ? outline : [.. outline.Skip(start), .. outline.Take(start)];
        }

        /// <summary>The rectangle with its corners pulled inside the bounds.</summary>
        public static RectangleF ClampInside(RectangleF bounds, RectangleF rectangle)
        {
            UnitPoint topLeft = ClampInside(bounds, new UnitPoint(rectangle.Left, rectangle.Top));
            UnitPoint bottomLeft = ClampInside(bounds, new UnitPoint(rectangle.Left, rectangle.Bottom));
            UnitPoint topRight = ClampInside(bounds, new UnitPoint(rectangle.Right, rectangle.Top));
            return new RectangleF(topLeft.XWhole, topLeft.YWhole, topRight.XWhole - topLeft.XWhole, bottomLeft.YWhole - topLeft.YWhole);
        }

        public static UnitPoint ClampInside(RectangleF bounds, UnitPoint point)
        {
            double fromLeft = point.XWhole - bounds.Left;
            double fromRight = bounds.Right - point.XWhole;
            double fromTop = point.YWhole - bounds.Top;
            double fromBottom = bounds.Bottom - point.YWhole;
            UnitPoint result = point;
            if (fromTop < 0.0)
            {
                result.YWhole -= fromTop;
            }
            if (fromRight < 0.0)
            {
                result.XWhole += fromRight;
            }
            if (fromBottom < 0.0)
            {
                result.YWhole += fromBottom;
            }
            if (fromLeft < 0.0)
            {
                result.XWhole -= fromLeft;
            }
            return result;
        }

        public static ManualNestingCollisionResult ToNestingResult(CollisionStatus status)
        {
            return status.Intersection switch
            {
                CollisionStatus.IntersectionStatus.NoIntersection => new ManualNestingCollisionResult(IntersectionDetectionHelper.IntersectionResult.NoIntersection),
                CollisionStatus.IntersectionStatus.Intersection => new ManualNestingCollisionResult(IntersectionDetectionHelper.IntersectionResult.Intersection),
                CollisionStatus.IntersectionStatus.IsInside => new ManualNestingCollisionResult(IntersectionDetectionHelper.IntersectionResult.IsInside),
                _ => throw new InvalidOperationException("Unsupported common-cut option."),
            };
        }

        /// <summary>
        /// Relation of the segments a1-a2 and b1-b2; <paramref name="crossing"/> is set only when they cross.
        /// </summary>
        public static IntersectionDetectionHelper.IntersectionResult LineLineIntersection(UnitPoint a1, UnitPoint a2, UnitPoint b1, UnitPoint b2, ref UnitPoint crossing)
        {
            if ((SamePoint(a1, b1) && SamePoint(a2, b2)) || (SamePoint(a1, b2) && SamePoint(a2, b1)))
            {
                return SameSegment;
            }

            double denominator = ((b2.Y - b1.Y) * (a2.X - a1.X)) - ((b2.X - b1.X) * (a2.Y - a1.Y));
            if (denominator.EqualsInPrecision(0.0, 0.01))
            {
                return a1.X.EqualsInPrecision4(a2.X) && b1.X.EqualsInPrecision4(b2.X) && a1.X.EqualsInPrecision4(b2.X)
                    ? CollinearRelation(a1.Y, a2.Y, b1.Y, b2.Y)
                    : a1.Y.EqualsInPrecision4(a2.Y) && b1.Y.EqualsInPrecision4(b2.Y) && a1.Y.EqualsInPrecision4(b2.Y)
                        ? CollinearRelation(a1.X, a2.X, b1.X, b2.X)
                        : IntersectionDetectionHelper.IntersectionResult.Parallel;
            }

            double alongA = (((b2.X - b1.X) * (a1.Y - b1.Y)) - ((b2.Y - b1.Y) * (a1.X - b1.X))) / denominator;
            double alongB = (((a2.X - a1.X) * (a1.Y - b1.Y)) - ((a2.Y - a1.Y) * (a1.X - b1.X))) / denominator;
            if ((float)alongA < 0f || (float)alongA > 1f || (float)alongB < 0f || !((float)alongB <= 1f))
            {
                return IntersectionDetectionHelper.IntersectionResult.NoIntersection;
            }
            double x = a1.X + (alongA * (a2.X - a1.X));
            if (!double.IsNaN(x))
            {
                crossing = new UnitPoint(x, a1.Y + (alongA * (a2.Y - a1.Y)));
            }
            return IntersectionDetectionHelper.IntersectionResult.Intersection;
        }

        // Two segments on one axis-parallel line, given by their ends along that axis.
        private static IntersectionDetectionHelper.IntersectionResult CollinearRelation(double a1, double a2, double b1, double b2)
        {
            double aMax = a1 > a2 ? a1 : a2;
            double aMin = a1 > a2 ? a2 : a1;
            double bMax = b1 > b2 ? b1 : b2;
            double bMin = b1 > b2 ? b2 : b1;
            bool meet = (aMax >= bMin && aMax <= bMax) || (aMin >= bMin && aMin <= bMax) || (bMin >= aMin && bMin <= aMax);
            return !meet ? IntersectionDetectionHelper.IntersectionResult.NoIntersection
                : aMax != bMin && bMax != aMin ? Overlapping
                : IntersectionDetectionHelper.IntersectionResult.Parallel;
        }

        public static bool SamePoint(UnitPoint a, UnitPoint b)
        {
            return a.XWhole.EqualsInPrecision4(b.XWhole) && a.YWhole.EqualsInPrecision4(b.YWhole);
        }

        public static bool SamePoint(UnitPoint a, UnitPoint b, double tolerance)
        {
            return a.XWhole.EqualsInPrecision(b.XWhole, tolerance) && a.YWhole.EqualsInPrecision(b.YWhole, tolerance);
        }

        public static bool Overlap(RectangleF a, RectangleF b, int precision)
        {
            return b.X.LessThanInPrecision(a.X + a.Width, precision) && a.X.LessThanInPrecision(b.X + b.Width, precision)
                && b.Y.LessThanInPrecision(a.Y + a.Height, precision) && a.Y.LessThanInPrecision(b.Y + b.Height, precision);
        }

        public static CAMShapeTool RoundOutline(CAMShapeTool shape, int digits)
        {
            CloseShapeTool outer = shape.CAMShapeParam.RequireClosedShapeOuterLayer();
            RoundPoints(outer.CloseShapeParam.DrawingObjects, digits);
            outer.ForceUpdate();
            shape.CAMShapeParam.ClosedShapeInnerObjects.ForEach(inner =>
            {
                RoundPoints(inner.CloseShapeParam.DrawingObjects, digits);
                inner.ForceUpdate();
            });
            RoundPoints(shape.CAMShapeParam.CommonCutObjects, digits);
            return shape;
        }

        private static void RoundPoints(List<IDrawObject> drawObjects, int digits)
        {
            foreach (IDrawObject drawObject in drawObjects)
            {
                drawObject.ShapeParam.Points = [.. drawObject.ShapeParam.Points.Select(point => new UnitPoint(point.XWhole.Round(digits), point.YWhole.Round(digits)))];
            }
        }

        /// <summary>The area from the shape to the point, grown to whole multiples of the shape's size.</summary>
        public static RectangleF GridAreaTowards(CAMShapeTool shape, UnitPoint point)
        {
            double width = point.XWhole - shape.CurrentLocation.X;
            double height = point.YWhole - shape.CurrentLocation.Y;
            if (width > 0.0 && height > 0.0)
            {
                height += shape.BoundingBox.Height - (height % shape.BoundingBox.Height);
                width += shape.BoundingBox.Width - (width % shape.BoundingBox.Width);
                return new RectangleF(shape.CurrentLocation.X, shape.CurrentLocation.Y, width, height);
            }
            if (width > 0.0 && height < 0.0)
            {
                double left = shape.CurrentLocation.Left;
                double y = point.YWhole;
                height = Math.Abs(shape.CurrentLocation.Bottom - point.YWhole);
                double extraHeightUp = shape.BoundingBox.Height - (height % shape.BoundingBox.Height);
                height += extraHeightUp;
                y -= extraHeightUp;
                width += shape.BoundingBox.Width - (width % shape.BoundingBox.Width);
                return new RectangleF(left, y, width, height);
            }
            if (width < 0.0 && height > 0.0)
            {
                double x = point.XWhole;
                double top = shape.CurrentLocation.Top;
                width = shape.CurrentLocation.Right - point.XWhole;
                height = point.YWhole - shape.CurrentLocation.Top;
                height += shape.BoundingBox.Height - (height % shape.BoundingBox.Height);
                double extraWidthLeft = shape.BoundingBox.Width - (width % shape.BoundingBox.Width);
                width += extraWidthLeft;
                x -= extraWidthLeft;
                return new RectangleF(x, top, width, height);
            }
            double x2 = point.XWhole;
            double y2 = point.YWhole;
            width = shape.CurrentLocation.Right - point.XWhole;
            height = shape.CurrentLocation.Bottom - point.YWhole;
            double extraWidth = shape.BoundingBox.Width - (width % shape.BoundingBox.Width);
            double extraHeight = shape.BoundingBox.Height - (height % shape.BoundingBox.Height);
            width += extraWidth;
            height += extraHeight;
            x2 -= extraWidth;
            y2 -= extraHeight;
            return new RectangleF(x2, y2, width, height);
        }

        /// <summary>
        /// How far the furthest parallel line beside the given one lies, among those whose span overlaps it.
        /// </summary>
        public static double DistanceAcrossParallelLines(IEnumerable<LineTool> others, LineTool line, bool horizontal)
        {
            double Along(UnitPoint point)
            {
                return horizontal ? point.YWhole : point.XWhole;
            }

            double Across(UnitPoint point)
            {
                return horizontal ? point.XWhole : point.YWhole;
            }

            static double Angle(LineTool tool)
            {
                return LineHelper.LineAngle(tool.LineParam.StartPoint, tool.LineParam.EndPoint) % 180.0;
            }

            static UnitPoint Middle(LineTool tool)
            {
                return LineHelper.LineMidpointWhole(tool.LineParam.StartPoint, tool.LineParam.EndPoint);
            }

            double low = Math.Min(Along(line.LineParam.StartPoint), Along(line.LineParam.EndPoint));
            double high = Math.Max(Along(line.LineParam.StartPoint), Along(line.LineParam.EndPoint));
            double angle = Angle(line);
            double middle = Across(Middle(line));
            return others
                .Where(other => other != line && Angle(other) == angle
                    && Math.Min(Along(other.LineParam.StartPoint), Along(other.LineParam.EndPoint)) <= high
                    && Math.Max(Along(other.LineParam.StartPoint), Along(other.LineParam.EndPoint)) >= low)
                .Select(other => Math.Abs(Across(Middle(other)) - middle))
                .DefaultIfEmpty(0.0)
                .Max();
        }
    }
}
