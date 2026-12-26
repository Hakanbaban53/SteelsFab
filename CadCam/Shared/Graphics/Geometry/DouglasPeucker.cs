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

        private static void Reduce(List<UnitPoint> unitPoints, int index3, int index4, double simplifyTolerance, ref List<int> numbers)
        {
            double num = 0.0;
            int num2 = 0;
            for (int i = index3; i < index4; i++)
            {
                double num3 = PerpendicularDistance(unitPoints[index3], unitPoints[index4], unitPoints[i]);
                if (num3 > num)
                {
                    num = num3;
                    num2 = i;
                }
            }
            if (num > simplifyTolerance && num2 != 0)
            {
                numbers.Add(num2);
                Reduce(unitPoints, index3, num2, simplifyTolerance, ref numbers);
                Reduce(unitPoints, num2, index4, simplifyTolerance, ref numbers);
            }
        }

        private static double PerpendicularDistance(UnitPoint firstUnitPoint, UnitPoint secondUnitPoint, UnitPoint thirdUnitPoint)
        {
            return DistanceToSegment(thirdUnitPoint, firstUnitPoint, secondUnitPoint);
        }

        private static double DistanceToSegment(UnitPoint firstUnitPoint, UnitPoint secondUnitPoint, UnitPoint thirdUnitPoint)
        {
            double num = thirdUnitPoint.X - secondUnitPoint.X;
            double num2 = thirdUnitPoint.Y - secondUnitPoint.Y;
            if (num == 0.0 && num2 == 0.0)
            {
                num = firstUnitPoint.X - secondUnitPoint.X;
                num2 = firstUnitPoint.Y - secondUnitPoint.Y;
                return Math.Sqrt((num * num) + (num2 * num2));
            }
            double num3 = (((firstUnitPoint.X - secondUnitPoint.X) * num) + ((firstUnitPoint.Y - secondUnitPoint.Y) * num2)) / ((num * num) + (num2 * num2));
            UnitPoint empty = num3 < 0.0
                ? new UnitPoint(secondUnitPoint.X, secondUnitPoint.Y)
                : (!(num3 > 1.0)) ? new UnitPoint(secondUnitPoint.X + (num3 * num), secondUnitPoint.Y + (num3 * num2)) : new UnitPoint(thirdUnitPoint.X, thirdUnitPoint.Y);
            num = firstUnitPoint.X - empty.X;
            num2 = firstUnitPoint.Y - empty.Y;
            return Math.Sqrt((num * num) + (num2 * num2));
        }
    }
}
