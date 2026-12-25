using SteelsFab.CadCam.Shared.Graphics.Geometry;
using System.Diagnostics.CodeAnalysis;
using System;
using System.Collections.Generic;

namespace SteelsFab.CadCam.Shared.Core
{
    internal static class LineToArcHelper
    {
        public static Arc3Tool? LineToArc(LineParameter firstLine, LineParameter secondLine)
        {
            Arc3Tool? result = null;
            UnitPoint start;
            UnitPoint corner;
            UnitPoint end;
            ArgumentNullException.ThrowIfNull(firstLine);
            ArgumentNullException.ThrowIfNull(secondLine);
            if (firstLine.StartPoint == secondLine.StartPoint)
            {
                start = firstLine.EndPoint;
                corner = firstLine.StartPoint;
                end = secondLine.EndPoint;
            }
            else if (firstLine.StartPoint == secondLine.EndPoint)
            {
                start = firstLine.EndPoint;
                corner = firstLine.StartPoint;
                end = secondLine.StartPoint;
            }
            else if (firstLine.EndPoint == secondLine.StartPoint)
            {
                start = firstLine.StartPoint;
                corner = firstLine.EndPoint;
                end = secondLine.EndPoint;
            }
            else
            {
                if (!(firstLine.EndPoint == secondLine.EndPoint))
                {
                    _ = Common.ShowMessage(firstLine.ToString() + "\n" + secondLine.ToString() + "\nLine 1 and Line 2 above are not connected lines");
                    return result;
                }
                start = firstLine.StartPoint;
                corner = firstLine.EndPoint;
                end = secondLine.StartPoint;
            }
            return CreateArc(start, corner, end);
        }

        private static Arc3Tool CreateArc(UnitPoint start, UnitPoint middle, UnitPoint end)
        {
            return (Arc3Tool)ShapeFactory.CreateShape(CommonEnums.EShape.Arc3, new Arc3Parameter(CommonEnums.EArc3Type.kArc3P123, start, middle, end));
        }

        [return: NotNullIfNotNull(nameof(points))]
        public static IReadOnlyList<PointF>? DouglasPeuckerReduction(IReadOnlyList<PointF>? points, double tolerance)
        {
            if (points != null && points.Count >= 3)
            {
                int first = 0;
                int last = points.Count - 1;
                List<int> keptIndices = [0, last];
                while (points[first].Equals(points[last]))
                {
                    last--;
                }
                KeepSignificantPoints(points, first, last, tolerance, ref keptIndices);
                List<PointF> reduced = [];
                keptIndices.Sort();
                {
                    foreach (int index in keptIndices)
                    {
                        reduced.Add(points[index]);
                    }
                    return reduced;
                }
            }
            return points;
        }

        private static void KeepSignificantPoints(IReadOnlyList<PointF> points, int first, int last, double tolerance, ref List<int> keptIndices)
        {
            double maxDistance = 0.0;
            int farthest = 0;
            for (int i = first; i < last; i++)
            {
                double distance = PerpendicularDistance(points[first], points[last], points[i]);
                if (distance > maxDistance)
                {
                    maxDistance = distance;
                    farthest = i;
                }
            }
            if (maxDistance > tolerance && farthest != 0)
            {
                keptIndices.Add(farthest);
                KeepSignificantPoints(points, first, farthest, tolerance, ref keptIndices);
                KeepSignificantPoints(points, farthest, last, tolerance, ref keptIndices);
            }
        }

        public static double PerpendicularDistance(PointF lineStart, PointF lineEnd, PointF point)
        {
            double area = Math.Abs(0.5 * ((lineStart.X * lineEnd.Y) + (lineEnd.X * point.Y) + (point.X * lineStart.Y) - (lineEnd.X * lineStart.Y) - (point.X * lineEnd.Y) - (lineStart.X * point.Y)));
            double lineLength = Math.Sqrt(Math.Pow(lineStart.X - lineEnd.X, 2.0) + Math.Pow(lineStart.Y - lineEnd.Y, 2.0));
            return area / lineLength * 2.0;
        }
    }
}
