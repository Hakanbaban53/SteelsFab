using System;
using System.Collections.Generic;
using System.Linq;
using SteelsFab.CadCam.Shared.Graphics.Geometry;

namespace SteelsFab.CadCam.Shared.Core
{
    /// <summary>
    /// A rectangle with one radius on all four corners. With a radius it is an ordinary joined contour of
    /// lines and arcs, so files, exports and toolpaths need no new shape; it is recognised by its geometry.
    /// </summary>
    internal static class RoundedRectangle
    {
        private const double Tolerance = 1e-4;

        /// <summary>
        /// The radius is kept between zero, a plain rectangle, and half the shorter side.
        /// The new shape takes the layer, colour and operation of the one it replaces.
        /// </summary>
        public static IDrawObject Create(RectangleF bounds, double radius, IDrawObject source)
        {
            radius = Math.Clamp(radius, 0, Math.Min(bounds.Width, bounds.Height) / 2);
            IDrawObject shape = radius <= Tolerance
                ? RectangleTool.GetRectangle(new RectangleParameter(new UnitPoint(bounds.X, bounds.Y), bounds.Width, bounds.Height))
                : JoinTool.GetJoinTool(new JointToolParameter { DrawingObjects = Edges(bounds, radius) });
            shape.SetProperties(source);
            if (shape.ShapeParam is JointToolParameter joined)
            {
                joined.DrawingObjects.ForEach(edge => edge.SetProperties(source));
            }
            return shape;
        }

        /// <summary>True for an upright rectangle, sharp or rounded.</summary>
        public static bool TryRead(IDrawObject shape, out RectangleF bounds, out double radius)
        {
            radius = 0;
            bounds = shape.GetBoundingRectWOThreshold();
            if (shape is RectangleTool rectangle)
            {
                double left = bounds.X, right = bounds.X + bounds.Width, bottom = bounds.Y, top = bounds.Y + bounds.Height;
                return rectangle.RectangleParam.Points.All(point =>
                    (Near(point.XWhole, left) || Near(point.XWhole, right)) && (Near(point.YWhole, bottom) || Near(point.YWhole, top)));
            }

            if (shape is not JoinTool join || join.JointToolParameter.DrawingObjects.OfType<ArcTool>().FirstOrDefault() is not { } corner)
            {
                return false;
            }

            radius = corner.ArcParam.Radius;
            if (radius <= Tolerance || radius > (Math.Min(bounds.Width, bounds.Height) / 2) + Tolerance)
            {
                return false;
            }

            List<IDrawObject> edges = join.JointToolParameter.DrawingObjects;
            List<IDrawObject> expected = Edges(bounds, radius);
            return edges.Count == expected.Count && expected.All(edge => edges.Any(actual => Matches(actual, join.GeometryOffset, edge)));
        }

        /// <summary>Counter-clockwise from the bottom edge. A side taken up wholly by its two corners has no line.</summary>
        private static List<IDrawObject> Edges(RectangleF bounds, double radius)
        {
            double left = bounds.X, right = bounds.X + bounds.Width, bottom = bounds.Y, top = bounds.Y + bounds.Height;
            List<IDrawObject> edges = [];

            void Side(double fromX, double fromY, double toX, double toY)
            {
                if (!Near(fromX, toX) || !Near(fromY, toY))
                {
                    edges.Add(LineTool.GetLine(new LineParameter(new UnitPoint(fromX, fromY), new UnitPoint(toX, toY))));
                }
            }

            void Corner(double centerX, double centerY, double fromX, double fromY, double toX, double toY)
            {
                edges.Add(ArcTool.GetArc(new ArcParameter(new UnitPoint(centerX, centerY), radius,
                    new UnitPoint(fromX, fromY), new UnitPoint(toX, toY), CommonEnums.EArc3PDirection.kCCW)));
            }

            Side(left + radius, bottom, right - radius, bottom);
            Corner(right - radius, bottom + radius, right - radius, bottom, right, bottom + radius);
            Side(right, bottom + radius, right, top - radius);
            Corner(right - radius, top - radius, right, top - radius, right - radius, top);
            Side(right - radius, top, left + radius, top);
            Corner(left + radius, top - radius, left + radius, top, left, top - radius);
            Side(left, top - radius, left, bottom + radius);
            Corner(left + radius, bottom + radius, left, bottom + radius, left + radius, bottom);
            return edges;
        }

        private static bool Matches(IDrawObject actual, UnitPoint offset, IDrawObject expected)
        {
            bool Same(UnitPoint a, UnitPoint b)
            {
                return Near(a.XWhole + offset.XWhole, b.XWhole) && Near(a.YWhole + offset.YWhole, b.YWhole);
            }

            bool Ends(UnitPoint a1, UnitPoint a2, UnitPoint b1, UnitPoint b2)
            {
                return (Same(a1, b1) && Same(a2, b2)) || (Same(a1, b2) && Same(a2, b1));
            }

            return (actual, expected) switch
            {
                (LineTool a, LineTool b) => Ends(a.LineParam.StartPoint, a.LineParam.EndPoint, b.LineParam.StartPoint, b.LineParam.EndPoint),
                (ArcTool a, ArcTool b) => Same(a.ArcParam.CenterPoint, b.ArcParam.CenterPoint) &&
                    Near(Math.Abs(a.ArcParam.SweepAngle), 90) &&
                    Ends(a.ArcParam.StartPoint, a.ArcParam.EndPoint, b.ArcParam.StartPoint, b.ArcParam.EndPoint),
                _ => false
            };
        }

        private static bool Near(double a, double b)
        {
            return Math.Abs(a - b) <= Tolerance;
        }
    }
}
