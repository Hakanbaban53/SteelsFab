using SteelsFab.CadCam.Shared.ShapeHelpers;
using System.Collections.Generic;

namespace SteelsFab.CadCam.Shared.Core
{
    /// <summary>Mirrors points and contours across the line of a line shape, leaving the line unchanged.</summary>
    internal static class LineMirror
    {
        /// <summary>
        /// The line turned about <paramref name="Pivot"/> by <paramref name="Angle"/> degrees is the axis
        /// <paramref name="Position"/> flips across; a horizontal or vertical line needs no turning.
        /// </summary>
        private readonly record struct Axis(double Angle, UnitPoint Pivot, CommonEnums.EFlipType Flip, double Position);

        internal static UnitPoint Mirror(UnitPoint point, LineTool line)
        {
            Axis axis = AxisOf(line);
            if (axis.Angle != 0.0)
            {
                point = PointHelper.GetRotatedPoint(point, axis.Pivot, 0.0 - axis.Angle);
            }
            point = Flip(point, axis);
            return axis.Angle != 0.0 ? PointHelper.GetRotatedPoint(point, axis.Pivot, axis.Angle) : point;
        }

        internal static void Mirror(CloseShapeTool contour, LineTool line)
        {
            List<IDrawObject> shapes = contour.CloseShapeParam.DrawingObjects;
            Mirror(shapes, line);
            contour.CloseShapeParam.DrawingObjects = shapes;
        }

        internal static void Mirror(List<IDrawObject> shapes, LineTool line)
        {
            Axis axis = AxisOf(line);
            if (axis.Angle != 0.0)
            {
                shapes.ForEach(shape => shape.RotateShape(0.0 - axis.Angle, axis.Pivot));
            }
            foreach (IDrawObject shape in shapes)
            {
                UnitPoint[] points = shape.ShapeParam.Points;
                UnitPoint[] mirrored = new UnitPoint[points.Length];
                for (int i = 0; i < points.Length; i++)
                {
                    // Mirroring turns an arc around, so its points are taken in reverse.
                    mirrored[shape is ArcTool ? points.Length - i - 1 : i] = Flip(points[i], axis);
                }
                shape.ShapeParam.Points = mirrored;
            }
            if (axis.Angle != 0.0)
            {
                shapes.ForEach(shape => shape.RotateShape(axis.Angle, axis.Pivot));
            }
        }

        private static Axis AxisOf(LineTool line)
        {
            UnitPoint start = line.LineParam.StartPoint;
            UnitPoint end = line.LineParam.EndPoint;
            if (start.XWhole.EqualsInPrecision4(end.XWhole))
            {
                return new Axis(0.0, start, CommonEnums.EFlipType.XFlip, LineHelper.LineMidpoint(start, end).XWhole);
            }
            if (start.YWhole.EqualsInPrecision4(end.YWhole))
            {
                return new Axis(0.0, start, CommonEnums.EFlipType.YFlip, LineHelper.LineMidpoint(start, end).YWhole);
            }
            double angle = LineHelper.LineAngle(start, end);
            LineTool level = (LineTool)line.Clone();
            level.RotateShape(0.0 - angle, start);
            return new Axis(angle, start, CommonEnums.EFlipType.YFlip, LineHelper.LineMidpoint(level.LineParam.StartPoint, level.LineParam.EndPoint).YWhole);
        }

        private static UnitPoint Flip(UnitPoint point, Axis axis)
        {
            UnitPoint foot = axis.Flip == CommonEnums.EFlipType.XFlip
                ? new UnitPoint(axis.Position, point.Y)
                : new UnitPoint(point.X, axis.Position);
            return PointHelper.GetRotatedPoint(point, foot, 180.0);
        }
    }
}
