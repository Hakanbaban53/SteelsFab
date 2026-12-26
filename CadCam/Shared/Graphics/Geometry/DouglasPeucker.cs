using SteelsFab.CadCam.Shared.Core;
using System.Diagnostics.CodeAnalysis;
using System;
using System.Collections.Generic;

namespace SteelsFab.CadCam.Shared.Graphics.Geometry
{
    internal static class DouglasPeucker
    {
        public static IReadOnlyList<IDrawObject> DouglasPeuckerSimplify(IReadOnlyList<IDrawObject> drawObjects, float simplifyTolerance)
        {
            List<UnitPoint> list = [];
            List<IDrawObject> otherDrawObjects = [];
            List<IDrawObject> thirdDrawObjects = [];
            ArgumentNullException.ThrowIfNull(drawObjects);
            foreach (IDrawObject item in drawObjects)
            {
                if (item is not LineTool and not PolyLineTool)
                {
                    if (list.Count > 0)
                    {
                        otherDrawObjects.Add(PolyLineTool.GetPolyLine([.. DouglasPeuckerReduction(list, simplifyTolerance)]));
                        list.Clear();
                    }
                    otherDrawObjects.Add(item);
                }
                else
                {
                    list.AddRange([.. item.GetPolylinePoints(isAllPoints: true)]);
                    thirdDrawObjects.Add(item);
                }
            }
            if (list.Count > 0)
            {
                otherDrawObjects.Add(PolyLineTool.GetPolyLine([.. DouglasPeuckerReduction(list, simplifyTolerance)]));
                list.Clear();
            }
            return otherDrawObjects;
        }

        [return: NotNullIfNotNull(nameof(unitPoints))]
        public static List<UnitPoint>? DouglasPeuckerReduction(List<UnitPoint>? unitPoints, double simplifyTolerance)
        {
            if (unitPoints != null && unitPoints.Count >= 3)
            {
                int num = unitPoints.Count - 1;
                List<int> numbers = [0, num];
                Reduce(unitPoints, 0, num, simplifyTolerance, ref numbers);
                List<UnitPoint> list = [];
                numbers.Sort();
                {
                    foreach (int item in numbers)
                    {
                        list.Add(unitPoints[item]);
                    }
                    return list;
                }
            }
            return unitPoints;
        }

        private static void Reduce(List<UnitPoint> unitPoints, int index, int otherIndex, double simplifyTolerance, ref List<int> numbers)
        {
            double num = 0.0;
            int farthestIndex = 0;
            for (int i = index; i < otherIndex; i++)
            {
                double deviation = PerpendicularDistance(unitPoints[index], unitPoints[otherIndex], unitPoints[i]);
                if (deviation > num)
                {
                    num = deviation;
                    farthestIndex = i;
                }
            }
            if (num > simplifyTolerance && farthestIndex != 0)
            {
                numbers.Add(farthestIndex);
                Reduce(unitPoints, index, farthestIndex, simplifyTolerance, ref numbers);
                Reduce(unitPoints, farthestIndex, otherIndex, simplifyTolerance, ref numbers);
            }
        }

        private static double PerpendicularDistance(UnitPoint firstUnitPoint, UnitPoint secondUnitPoint, UnitPoint thirdUnitPoint)
        {
            return DistanceToSegment(thirdUnitPoint, firstUnitPoint, secondUnitPoint);
        }

        private static double DistanceToSegment(UnitPoint firstUnitPoint, UnitPoint secondUnitPoint, UnitPoint thirdUnitPoint)
        {
            double num = thirdUnitPoint.X - secondUnitPoint.X;
            double deltaY = thirdUnitPoint.Y - secondUnitPoint.Y;
            if (num == 0.0 && deltaY == 0.0)
            {
                num = firstUnitPoint.X - secondUnitPoint.X;
                deltaY = firstUnitPoint.Y - secondUnitPoint.Y;
                return Math.Sqrt((num * num) + (deltaY * deltaY));
            }
            double projection = (((firstUnitPoint.X - secondUnitPoint.X) * num) + ((firstUnitPoint.Y - secondUnitPoint.Y) * deltaY)) / ((num * num) + (deltaY * deltaY));
            UnitPoint empty = projection < 0.0
                ? new UnitPoint(secondUnitPoint.X, secondUnitPoint.Y)
                : (!(projection > 1.0)) ? new UnitPoint(secondUnitPoint.X + (projection * num), secondUnitPoint.Y + (projection * deltaY)) : new UnitPoint(thirdUnitPoint.X, thirdUnitPoint.Y);
            num = firstUnitPoint.X - empty.X;
            deltaY = firstUnitPoint.Y - empty.Y;
            return Math.Sqrt((num * num) + (deltaY * deltaY));
        }
    }
}
