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
            double distance = 0.004;
            int num = 1;
            Point otherPoint;
            while (true)
            {
                if (num <= points.Count)
                {
                    Point point = points[num % points.Count];
                    Point thirdPoint = Midpoint(result.X, result.Y, point.X, point.Y);
                    double directionAngle = DirectionAngle(result.X, result.Y, point.X, point.Y, 0.0);
                    Point fourthPoint = OffsetPoint(thirdPoint.X, thirdPoint.Y, directionAngle + (Math.PI / 2.0), distance);
                    if (!IsInsidePolygon(points, fourthPoint))
                    {
                        otherPoint = OffsetPoint(thirdPoint.X, thirdPoint.Y, directionAngle - (Math.PI / 2.0), distance);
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

        private static Point Midpoint(double value6, double value7, double pointX, double pointY)
        {
            return new Point((value6 + pointX) / 2.0, (value7 + pointY) / 2.0);
        }

        private static double DirectionAngle(double value6, double value7, double pointX, double pointY, double value10)
        {
            if (value6 == pointX)
            {
                return !(value7 > pointY) ? !(value7 < pointY) ? 0.0 : Math.PI / 2.0 : 4.71238898038469;
            }
            double num = pointX - value6;
            double num2 = pointY - value7;
            double num3 = Math.Atan(num2 / num);
            if (num < 0.0)
            {
                num3 += Math.PI;
            }
            if (num > 0.0 && num2 < 0.0)
            {
                num3 += Math.PI * 2.0;
            }
            if (value10 != 0.0)
            {
                double num4 = Math.Round(num3 / value10);
                num3 = value10 * num4;
            }
            return num3;
        }

        private static bool IsInsidePolygon(IReadOnlyList<Point> points, Point point4)
        {
            int num = 0;
            Point point = points[0];
            for (int i = 1; i <= points.Count; i++)
            {
                Point otherPoint = points[i % points.Count];
                if (point4.Y > Math.Min(point.Y, otherPoint.Y) && point4.Y <= Math.Max(point.Y, otherPoint.Y) && point4.X <= Math.Max(point.X, otherPoint.X) && point.Y != otherPoint.Y)
                {
                    double num2 = ((point4.Y - point.Y) * (otherPoint.X - point.X) / (otherPoint.Y - point.Y)) + point.X;
                    if (point.X == otherPoint.X || point4.X <= num2)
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
