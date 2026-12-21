using System;
using System.Collections.Generic;
using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using SteelsCAM.CadCam.CAM.Lead;
using SteelsCAM.CadCam.DrawingDialogs;

namespace SteelsCAM.CadCam.CAM.DrawingDialogs
{
    internal static class CuttingStrategyPreview
    {
        private static readonly int[] HoleRows = [4, 6, 8, 8, 10, 10, 8, 8, 6, 4];
        private static readonly (double Radius, int Holes, double HoleRadius)[] HoleRings =
        [
            (54, 32, 3.1), (42, 32, 2.2), (33, 30, 1.7), (26, 28, 1.35)
        ];

        internal static void Update(Image image, bool inner, RadioButton[] strategies, RadioButton[] directions, bool dark)
        {
            int strategy = Array.FindIndex(strategies, button => button.IsChecked == true) + 1;
            if (strategy == 0 || directions.FirstOrDefault(button => button.IsChecked == true)?.Tag is not string corner)
            {
                return;
            }

            const double width = 264;
            const double height = 134;
            DrawingGroup drawing = new();
            using (DrawingContext context = drawing.Open())
            {
                SolidColorBrush surface = Brush(dark ? 0xFF192A38 : 0xFFF0F5FA);
                SolidColorBrush material = Brush(inner ? (dark ? 0xFF644995 : 0xFFAA8EDA) : (dark ? 0xFF496497 : 0xFFA8B7E5));
                Pen outline = new(Brush(dark ? 0xFFA3B6D5 : 0xFF4E6086), 0.8);
                SolidColorBrush path = Brush(dark ? 0xFFFFA49C : 0xFFAA2526);
                context.FillRectangle(surface, new Rect(0, 0, width, height));
                context.DrawRectangle(outline, new Rect(1, 1, width - 2, height - 2));

                bool right = corner.StartsWith("right", StringComparison.Ordinal);
                // The corner tags name the axis directions. "left-top" starts at the lower left.
                bool fromTop = corner.EndsWith("bottom", StringComparison.Ordinal);
                Matrix direction = new(right ? -1 : 1, 0, 0, fromTop ? -1 : 1,
                    right ? width : 0, fromTop ? height : 0);
                using DrawingContext.PushedState orientation = context.PushTransform(direction);
                List<Point> holes = [];
                if (inner)
                {
                    Point center = new(71, 67);
                    context.DrawEllipse(material, outline, center, 60, 59);
                    if (strategy == 5)
                    {
                        DrawNearestNeighborOrder(context, center, direction, right, fromTop, surface, outline, path);
                    }
                    else
                    {
                        for (int row = 0; row < HoleRows.Length; row++)
                        {
                            for (int column = 0; column < HoleRows[row]; column++)
                            {
                                Point hole = new(center.X + ((column - ((HoleRows[row] - 1) / 2.0)) * 11.2),
                                center.Y + ((row - 4.5) * 11));
                                holes.Add(hole);
                                context.DrawEllipse(surface, outline, hole, 1.8, 1.8);
                            }
                        }
                    }
                }
                else
                {
                    const double columnPitch = 17.45;
                    const double rowPitch = 9.1;
                    for (int row = 0; row < 12; row++)
                    {
                        for (int column = 0; column < (row < 9 ? 9 : 10); column++)
                        {
                            Point hole = new(14.4 + (column * columnPitch), 18.5 + (row * rowPitch));
                            holes.Add(hole);
                            context.DrawRectangle(material, outline, new Rect(hole.X - 12.5, hole.Y - (rowPitch / 2), columnPitch, rowPitch));
                            context.DrawEllipse(surface, outline, hole, 2.35, 2.35);
                        }
                    }
                }

                if (strategy != 5)
                {
                    DrawLanes(context, holes, strategy, inner, path);
                }
            }
            image.Source = new DrawingImage(drawing);
        }

        private static void DrawLanes(DrawingContext context, List<Point> holes, int strategy, bool inner, IBrush path)
        {
            bool vertical = strategy <= 2;
            bool alternating = strategy % 2 == 0;
            Pen route = new(path, inner ? 1.1 : 1.75);
            Pen turnPen = new(path, inner ? 1.6 : 1.9);
            Vector offset = vertical ? new Vector(inner ? 1.2 : -6.55, 0) : new Vector(inner ? 0 : -6.55, 1.2);
            (Point Start, Point End)[] lanes = [.. holes.GroupBy(point => vertical ? point.X : point.Y)
                .OrderBy(group => vertical ? group.Key : -group.Key)
                .Take(inner ? 4 : 5)
                .Select(group => vertical
                    ? (Start: group.Last() + offset, End: group.First() + offset)
                    : (Start: group.First() + offset, End: group.Last() + offset))];
            double turnInset = inner ? 3.5 : vertical ? 9 : 5.5;
            double turnReach = inner ? 10.5 : vertical ? 10 : 7.5;
            Point previousEnd = default;
            for (int index = 0; index < lanes.Length; index++)
            {
                (Point start, Point end) = lanes[index];
                if (alternating && index % 2 != 0)
                {
                    (start, end) = (end, start);
                }

                Vector direction = end - start;
                Vector axis = direction / direction.Length;
                if (alternating && index < lanes.Length - 1)
                {
                    end -= axis * turnInset;
                }

                if (alternating && index > 0)
                {
                    start += axis * turnInset;
                    Point turnStart = previousEnd - (axis * 1.8);
                    Point turnEnd = start - (axis * 1.8);
                    StreamGeometry turn = new();
                    using (StreamGeometryContext segment = turn.Open())
                    {
                        segment.BeginFigure(turnStart, false);
                        segment.CubicBezierTo(turnStart - (axis * turnReach), turnEnd - (axis * turnReach), turnEnd);
                        segment.EndFigure(false);
                    }
                    context.DrawGeometry(null, turnPen, turn);
                    DrawArrow(context, path, turnEnd, axis, 3.8);
                }
                else
                {
                    context.DrawEllipse(path, null, start, 2.65, 2.65);
                }
                DrawArrow(context, path, end, axis, inner ? 4.7 : 6.2);
                context.DrawLine(route, start, end - (axis * 2.8));
                previousEnd = end;
            }
        }

        private static void DrawNearestNeighborOrder(DrawingContext context, Point center, Matrix orientation,
            bool right, bool fromTop, IBrush surface, Pen outline, IBrush path)
        {
            Dictionary<CloseShapeTool, Point> locations = [];
            foreach ((double radius, int holeCount, double holeRadius) in HoleRings)
            {
                for (int index = 0; index < holeCount; index++)
                {
                    double angle = (index * 2 * Math.PI / holeCount) + (Math.PI / holeCount);
                    Point point = center + new Vector(radius * Math.Cos(angle), radius * Math.Sin(angle));
                    context.DrawEllipse(surface, outline, point, holeRadius, holeRadius);
                    Point screen = point.Transform(orientation);
                    CircleTool circle = CircleTool.GetCircle(new CircleParameter(new UnitPoint(screen.X, -screen.Y), holeRadius));
                    locations.Add(CloseShapeTool.GetClosedShape(new CloseShapeParameter(circle)), point);
                }
            }
            List<CloseShapeTool> order = CuttingOrderHelper.OrderShapesAccordingToNearestNeighborAlgorithm(
                right ? CommonEnums.AxisDirection.Negetive : CommonEnums.AxisDirection.Positive,
                fromTop ? CommonEnums.AxisDirection.Negetive : CommonEnums.AxisDirection.Positive, [.. locations.Keys]);
            Pen route = new(path, 0.95);
            Pen arrow = new(path, 1.35);
            Point first = locations[order[0]];
            context.DrawEllipse(path, null, first, 2.4, 2.4);
            double distanceSinceArrow = 0;
            for (int index = 1; index < order.Count; index++)
            {
                Point start = locations[order[index - 1]];
                Point end = locations[order[index]];
                context.DrawLine(route, start, end);
                Vector segment = end - start;
                double length = segment.Length;
                distanceSinceArrow += length;
                if (distanceSinceArrow >= 42 || index == order.Count - 1)
                {
                    Vector axis = segment / length;
                    Point tip = start + (segment * 0.75);
                    Point root = tip - (axis * 6.5);
                    Vector across = new Vector(-axis.Y, axis.X) * 3.2;
                    context.DrawLine(arrow, root + across, tip);
                    context.DrawLine(arrow, root - across, tip);
                    distanceSinceArrow = 0;
                }
            }
        }

        private static void DrawArrow(DrawingContext context, IBrush brush, Point tip, Vector axis, double length)
        {
            Vector across = new Vector(-axis.Y, axis.X) * (length * 0.51);
            Point root = tip - (axis * length);
            StreamGeometry head = new();
            using (StreamGeometryContext shape = head.Open())
            {
                shape.BeginFigure(tip, true);
                shape.LineTo(root + across);
                shape.LineTo(root - across);
                shape.EndFigure(true);
            }
            context.DrawGeometry(brush, null, head);
        }

        private static SolidColorBrush Brush(uint color)
        {
            return new(Color.FromUInt32(color));
        }
    }
}
