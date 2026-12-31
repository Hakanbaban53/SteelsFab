using System;
using System.Collections.Generic;
using System.Linq;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.Graphics.Geometry;
using SteelsFab.CadCam.Shared.ShapeHelpers;

namespace SteelsFab.CadCam.CAD.Canvases
{
    /// <summary>The frame around the selection. It leans with the shapes, so that its handles stay with them after a turn.</summary>
    internal readonly record struct SelectionFrame(UnitPoint Center, double Width, double Height, double Angle)
    {
        /// <summary>A place on the frame, from (-1, -1) at its lower left corner to (1, 1) at its upper right one.</summary>
        public UnitPoint At(double across, double up)
        {
            return PointHelper.GetRotatedPoint(new UnitPoint(Center.XWhole + (across * Width / 2), Center.YWhole + (up * Height / 2)), Center, Angle);
        }

        /// <summary>How far a point lies from another along the frame and up it.</summary>
        public (double Across, double Up) Between(UnitPoint from, UnitPoint to)
        {
            (double sin, double cos) = Math.SinCos(Angle * Math.PI / 180);
            double x = to.XWhole - from.XWhole, y = to.YWhole - from.YWhole;
            return ((x * cos) + (y * sin), (y * cos) - (x * sin));
        }

        /// <summary>
        /// A single shape, or a plate with everything in it, gets a frame along its edges; shapes beside each other an upright one.
        /// The side that was on top when the shape was turned by hand stays the top.
        /// </summary>
        public static SelectionFrame Of(IReadOnlyList<IDrawObject> shapes, (IDrawObject Shape, double Angle)? turned = null)
        {
            RectangleF bounds = RectangleHelper.GetExactBounds(shapes);
            SelectionFrame upright = new(new UnitPoint(bounds.X + (bounds.Width / 2), bounds.Y + (bounds.Height / 2)), bounds.Width, bounds.Height, 0);
            IDrawObject outer = shapes.MaxBy(shape => shape.GetBoundingRectWOThreshold() is var box ? (double)box.Width * box.Height : 0)!;
            UnitPoint[] outline = Outline(outer);
            double lean = Lean(outer, outline);
            double angle = turned is { } last && last.Shape == outer ? lean + (90 * Math.Round((last.Angle - lean) / 90)) : lean;
            if (Math.Abs(Math.IEEERemainder(angle, 90)) < 1e-3)
            {
                angle = 90 * Math.Round(angle / 90);
                return Math.Round(angle / 90) % 2 == 0 ? upright with { Angle = angle } : upright with { Width = upright.Height, Height = upright.Width, Angle = angle };
            }

            SelectionFrame axes = upright with { Angle = angle };
            (double left, double right, double bottom, double top) = (double.MaxValue, double.MinValue, double.MaxValue, double.MinValue);
            foreach (UnitPoint point in outline)
            {
                (double across, double up) = axes.Between(upright.Center, point);
                (left, right) = (Math.Min(left, across), Math.Max(right, across));
                (bottom, top) = (Math.Min(bottom, up), Math.Max(top, up));
            }

            double slack = 1e-3 * Math.Max(right - left, top - bottom);
            foreach (UnitPoint point in shapes.Where(shape => shape != outer).SelectMany(Outline))
            {
                (double across, double up) = axes.Between(upright.Center, point);
                if (across < left - slack || across > right + slack || up < bottom - slack || up > top + slack)
                {
                    return upright;
                }
            }

            UnitPoint middle = new(upright.Center.XWhole + ((left + right) / 2), upright.Center.YWhole + ((bottom + top) / 2));
            return new SelectionFrame(PointHelper.GetRotatedPoint(middle, upright.Center, angle), right - left, top - bottom, angle);
        }

        private static UnitPoint[] Outline(IDrawObject shape)
        {
            UnitPoint[]? points = shape.GetPolylinePoints(isAllPoints: true);
            if (points is { Length: > 1 })
            {
                return points;
            }

            RectangleF box = shape.GetBoundingRectWOThreshold();
            return [new(box.X, box.Y), new(box.X + box.Width, box.Y), new(box.X + box.Width, box.Y + box.Height), new(box.X, box.Y + box.Height)];
        }

        /// <summary>How far a shape leans, from -45 to 45 degrees: the direction in which most of its straight edges run.</summary>
        private static double Lean(IDrawObject shape, UnitPoint[] outline)
        {
            switch (shape.ShapeParam)
            {
                case EllipseParameter ellipse:
                    return Math.IEEERemainder(ellipse.Angle, 90);
                case TextParameter text:
                    return Math.IEEERemainder(text.Angle, 90);
                case MTextParameter text:
                    return Math.IEEERemainder(text.Angle, 90);
                default:
                    break;
            }

            Dictionary<int, (double Length, double Angle)> edges = [];
            for (int i = 1; i < outline.Length; i++)
            {
                double x = outline[i].XWhole - outline[i - 1].XWhole, y = outline[i].YWhole - outline[i - 1].YWhole;
                double angle = Math.IEEERemainder(Math.Atan2(y, x) * 180 / Math.PI, 90);
                // Tenths of a degree, set off a little so that edges at whole degrees do not fall on both sides of a limit.
                int direction = (int)Math.Floor((angle + 0.037) * 10);
                double length = Math.Sqrt((x * x) + (y * y));
                edges[direction] = edges.TryGetValue(direction, out (double Length, double Angle) known) ? (known.Length + length, known.Angle) : (length, angle);
            }
            if (edges.Count == 0)
            {
                return 0;
            }

            double longest = edges.Values.Max(edge => edge.Length);
            RectangleF box = shape.GetBoundingRectWOThreshold();
            // Curves are many short pieces in as many directions and say nothing about how the shape stands.
            return longest < 0.2 * Math.Max(box.Width, box.Height)
                ? 0
                : edges.Values.Where(edge => edge.Length >= longest * 0.999).MinBy(edge => Math.Abs(edge.Angle)).Angle;
        }
    }
}
