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

        private static Point Midpoint(double startX, double startY, double pointX, double pointY)
        {
            return new Point((startX + pointX) / 2.0, (startY + pointY) / 2.0);
        }

        private static double DirectionAngle(double startX, double startY, double pointX, double pointY, double angleStep)
        {
            if (startX == pointX)
            {
                return !(startY > pointY) ? !(startY < pointY) ? 0.0 : Math.PI / 2.0 : 4.71238898038469;
            }
            double num = pointX - startX;
            double deltaY = pointY - startY;
            double angle = Math.Atan(deltaY / num);
            if (num < 0.0)
            {
                angle += Math.PI;
            }
            if (num > 0.0 && deltaY < 0.0)
            {
                angle += Math.PI * 2.0;
            }
            if (angleStep != 0.0)
            {
                double stepCount = Math.Round(angle / angleStep);
                angle = angleStep * stepCount;
            }
            return angle;
        }

        private static bool IsInsidePolygon(IReadOnlyList<Point> points, Point testPoint)
        {
            int num = 0;
            Point point = points[0];
            for (int i = 1; i <= points.Count; i++)
            {
                Point otherPoint = points[i % points.Count];
                if (testPoint.Y > Math.Min(point.Y, otherPoint.Y) && testPoint.Y <= Math.Max(point.Y, otherPoint.Y) && testPoint.X <= Math.Max(point.X, otherPoint.X) && point.Y != otherPoint.Y)
                {
                    double crossingX = ((testPoint.Y - point.Y) * (otherPoint.X - point.X) / (otherPoint.Y - point.Y)) + point.X;
                    if (point.X == otherPoint.X || testPoint.X <= crossingX)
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
