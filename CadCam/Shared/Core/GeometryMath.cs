using System;
using System.Collections.Generic;

namespace SteelsCAM.CadCam
{
    internal static class GeometryMath
    {
        internal static UnitPoint EvaluateBezier(IReadOnlyList<UnitPoint> controlPoints, double parameter)
        {
            if (controlPoints == null || controlPoints.Count == 0)
            {
                return UnitPoint.Empty;
            }

            parameter = Math.Clamp(parameter, 0.0, 1.0);
            UnitPoint[] points = new UnitPoint[controlPoints.Count];
            for (int i = 0; i < points.Length; i++)
            {
                points[i] = controlPoints[i];
            }

            for (int level = points.Length - 1; level > 0; level--)
            {
                for (int i = 0; i < level; i++)
                {
                    points[i] = new UnitPoint(
                        points[i].X + (points[i + 1].X - points[i].X) * parameter,
                        points[i].Y + (points[i + 1].Y - points[i].Y) * parameter);
                }
            }

            return points[0];
        }

        internal static UnitPoint[] SampleBezier(IReadOnlyList<UnitPoint> controlPoints, int segments = 64)
        {
            if (controlPoints == null || controlPoints.Count == 0)
            {
                return Array.Empty<UnitPoint>();
            }

            segments = Math.Clamp(segments, 1, 512);
            UnitPoint[] points = new UnitPoint[segments + 1];
            for (int i = 0; i <= segments; i++)
            {
                points[i] = EvaluateBezier(controlPoints, (double)i / segments);
            }

            return points;
        }

        internal static List<double> CreateClampedUnitKnots(int controlPointCount)
        {
            if (controlPointCount < 2)
            {
                return [];
            }

            List<double> knots = new(controlPointCount * 2);
            for (int i = 0; i < controlPointCount; i++)
            {
                knots.Add(0.0);
            }

            for (int i = 0; i < controlPointCount; i++)
            {
                knots.Add(1.0);
            }

            return knots;
        }

        internal static double SafeRatio(double numerator, double denominator, double fallback = 1.0)
        {
            if (!double.IsFinite(numerator) || !double.IsFinite(denominator) || Math.Abs(denominator) <= double.Epsilon)
            {
                return fallback;
            }

            double ratio = numerator / denominator;
            return double.IsFinite(ratio) ? ratio : fallback;
        }
    }
}
