using System;
using System.Collections.Generic;
using Point = Avalonia.Point;

namespace SteelsFab.CadCam.Shared.ShapeHelpers
{
    internal static class GeometryHelper
    {
        public static Point GetAnyPointInside(IReadOnlyList<Point> points)
        {
            ArgumentNullException.ThrowIfNull(points);
            Point result = points[0];
            double double_ = 0.004;
            int num = 1;
            Point otherPoint;
            while (true)
            {
                if (num <= points.Count)
                {
                    Point point = points[num % points.Count];
                    Point thirdPoint = Midpoint(result.X, result.Y, point.X, point.Y);
                    double directionAngle = DirectionAngle(result.X, result.Y, point.X, point.Y, 0.0);
                    Point fourthPoint = OffsetPoint(thirdPoint.X, thirdPoint.Y, directionAngle + (Math.PI / 2.0), double_);
                    if (!IsInsidePolygon(points, fourthPoint))
                    {
                        otherPoint = OffsetPoint(thirdPoint.X, thirdPoint.Y, directionAngle - (Math.PI / 2.0), double_);
                        if (IsInsidePolygon(points, otherPoint))
                        {
                            break;
                        }
                        result = point;
                        num++;
                        continue;
                    }
                    return fourthPoint;
                }
                return result;
            }
            return otherPoint;
        }

        private static Point OffsetPoint(double x, double y, double angle, double distance)
        {
            return new Point(x + Math.Round(Math.Cos(angle) * distance, 3), y + Math.Round(Math.Sin(angle) * distance, 3));
        }

        private static Point Midpoint(double double_0, double double_1, double double_2, double double_3)
        {
            return new Point((double_0 + double_2) / 2.0, (double_1 + double_3) / 2.0);
        }

        private static double DirectionAngle(double double_0, double double_1, double double_2, double double_3, double double_4)
        {
            if (double_0 == double_2)
            {
                return !(double_1 > double_3) ? !(double_1 < double_3) ? 0.0 : Math.PI / 2.0 : 4.71238898038469;
            }
            double num = double_2 - double_0;
            double num2 = double_3 - double_1;
            double num3 = Math.Atan(num2 / num);
            if (num < 0.0)
            {
                num3 += Math.PI;
            }
            if (num > 0.0 && num2 < 0.0)
            {
                num3 += Math.PI * 2.0;
            }
            if (double_4 != 0.0)
            {
                double num4 = Math.Round(num3 / double_4);
                num3 = double_4 * num4;
            }
            return num3;
        }

        private static bool IsInsidePolygon(IReadOnlyList<Point> points, Point point_0)
        {
            int num = 0;
            Point point = points[0];
            for (int i = 1; i <= points.Count; i++)
            {
                Point otherPoint = points[i % points.Count];
                if (point_0.Y > Math.Min(point.Y, otherPoint.Y) && point_0.Y <= Math.Max(point.Y, otherPoint.Y) && point_0.X <= Math.Max(point.X, otherPoint.X) && point.Y != otherPoint.Y)
                {
                    double num2 = ((point_0.Y - point.Y) * (otherPoint.X - point.X) / (otherPoint.Y - point.Y)) + point.X;
                    if (point.X == otherPoint.X || point_0.X <= num2)
                    {
                        num++;
                    }
                }
                point = otherPoint;
            }
            return num % 2 != 0;
        }
    }
}
