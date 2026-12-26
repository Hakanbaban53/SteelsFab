using SteelsFab.CadCam.Shared.Core;
using System;
using System.Collections.Generic;

namespace SteelsFab.CadCam.Shared.RotatingCalipers
{
    internal class CCOMBB
    {
        private List<UnitPoint>? points;

        private double value;

        private List<UnitPoint>? points2;

        private readonly int number = 15;

        public static UnitPoint IntersectLines(UnitPoint firstUnitPoint, UnitPoint secondUnitPoint, UnitPoint thirdUnitPoint, UnitPoint fourthUnitPoint)
        {
            double num = (secondUnitPoint.XWhole * fourthUnitPoint.YWhole) - (secondUnitPoint.YWhole * fourthUnitPoint.XWhole);
            double deltaX = thirdUnitPoint.XWhole - firstUnitPoint.XWhole;
            double deltaY = thirdUnitPoint.YWhole - firstUnitPoint.YWhole;
            double num4 = ((deltaX * fourthUnitPoint.YWhole) - (deltaY * fourthUnitPoint.XWhole)) / num;
            return new UnitPoint(firstUnitPoint.XWhole + (num4 * secondUnitPoint.XWhole), firstUnitPoint.YWhole + (num4 * secondUnitPoint.YWhole));
        }

        public List<UnitPoint> CalcOmbb(IReadOnlyList<UnitPoint> unitPoints)
        {
            value = double.MaxValue;
            points = [];
            points2 = [];
            ArgumentNullException.ThrowIfNull(unitPoints);
            for (int i = 0; i < unitPoints.Count; i++)
            {
                points2.Add(unitPoints[(i + 1) % unitPoints.Count].Difference(unitPoints[i]));
                points2[i] = points2[i].Normalize();
            }
            UnitPoint unitPoint = new(double.PositiveInfinity, double.PositiveInfinity);
            UnitPoint otherUnitPoint = new(double.NegativeInfinity, double.NegativeInfinity);
            int num = 0;
            int num2 = 0;
            int num3 = 0;
            int num4 = 0;
            for (int j = 0; j < unitPoints.Count; j++)
            {
                UnitPoint thirdUnitPoint = unitPoints[j];
                if (thirdUnitPoint.XWhole < unitPoint.XWhole)
                {
                    unitPoint.XWhole = thirdUnitPoint.XWhole;
                    num = j;
                }
                if (thirdUnitPoint.XWhole > otherUnitPoint.XWhole)
                {
                    otherUnitPoint.XWhole = thirdUnitPoint.XWhole;
                    num2 = j;
                }
                if (thirdUnitPoint.YWhole < unitPoint.YWhole)
                {
                    unitPoint.YWhole = thirdUnitPoint.YWhole;
                    num4 = j;
                }
                if (thirdUnitPoint.YWhole > otherUnitPoint.YWhole)
                {
                    otherUnitPoint.YWhole = thirdUnitPoint.YWhole;
                    num3 = j;
                }
            }
            UnitPoint point4 = new(0.0, -1.0);
            UnitPoint point5 = new(0.0, 1.0);
            UnitPoint fourthUnitPoint = new(-1.0, 0.0);
            UnitPoint secondUnitPoint = new(1.0, 0.0);
            double[] array = new double[4];
            for (int k = 0; k < unitPoints.Count; k++)
            {
                UnitPoint unitPoint4 = points2[num];
                UnitPoint unitPoint5 = points2[num2];
                UnitPoint unitPoint6 = points2[num3];
                UnitPoint unitPoint7 = points2[num4];
                array[0] = Math.Acos(Math.Round((point4.XWhole * unitPoint4.XWhole) + (point4.YWhole * unitPoint4.YWhole), number));
                array[1] = Math.Acos(Math.Round((point5.XWhole * unitPoint5.XWhole) + (point5.YWhole * unitPoint5.YWhole), number));
                array[2] = Math.Acos(Math.Round((fourthUnitPoint.XWhole * unitPoint6.XWhole) + (fourthUnitPoint.YWhole * unitPoint6.YWhole), number));
                array[3] = Math.Acos(Math.Round((secondUnitPoint.XWhole * unitPoint7.XWhole) + (secondUnitPoint.YWhole * unitPoint7.YWhole), number));
                double num5 = array[0];
                if (double.IsNaN(num5))
                {
                    AddBoundingBoxCandidate(unitPoints[num], point4, unitPoints[num2], point5, unitPoints[num3], fourthUnitPoint, unitPoints[num4], secondUnitPoint);
                    continue;
                }
                int num6 = 0;
                int num7 = 1;
                while (true)
                {
                    if (num7 < array.Length)
                    {
                        double num8 = array[num7];
                        if (!double.IsNaN(num8))
                        {
                            if (num8 < num5)
                            {
                                num5 = num8;
                                num6 = num7;
                            }
                            num7++;
                            continue;
                        }

                        break;
                    }
                    switch (num6)
                    {
                        case 0:
                            point4 = points2[num].Clone();
                            point5 = point4.Clone();
                            point5.Negate();
                            fourthUnitPoint = point4.Orthogonal();
                            secondUnitPoint = fourthUnitPoint.Clone();
                            secondUnitPoint.Negate();
                            num = (num + 1) % unitPoints.Count;
                            break;
                        case 1:
                            point5 = points2[num2].Clone();
                            point4 = point5.Clone();
                            point4.Negate();
                            fourthUnitPoint = point4.Orthogonal();
                            secondUnitPoint = fourthUnitPoint.Clone();
                            secondUnitPoint.Negate();
                            num2 = (num2 + 1) % unitPoints.Count;
                            break;
                        case 2:
                            fourthUnitPoint = points2[num3].Clone();
                            secondUnitPoint = fourthUnitPoint.Clone();
                            secondUnitPoint.Negate();
                            point4 = secondUnitPoint.Orthogonal();
                            point5 = point4.Clone();
                            point5.Negate();
                            num3 = (num3 + 1) % unitPoints.Count;
                            break;
                        case 3:
                            secondUnitPoint = points2[num4].Clone();
                            fourthUnitPoint = secondUnitPoint.Clone();
                            fourthUnitPoint.Negate();
                            point4 = secondUnitPoint.Orthogonal();
                            point5 = point4.Clone();
                            point5.Negate();
                            num4 = (num4 + 1) % unitPoints.Count;
                            break;
                        default:
                            break;
                    }
                    break;
                }
                AddBoundingBoxCandidate(unitPoints[num], point4, unitPoints[num2], point5, unitPoints[num3], fourthUnitPoint, unitPoints[num4], secondUnitPoint);
            }
            return points;
        }

        private void AddBoundingBoxCandidate(UnitPoint firstUnitPoint2, UnitPoint secondUnitPoint2, UnitPoint firstUnitPoint3, UnitPoint secondUnitPoint3, UnitPoint thirdUnitPoint, UnitPoint fourthUnitPoint, UnitPoint firstUnitPoint, UnitPoint secondUnitPoint)
        {
            UnitPoint item = IntersectLines(firstUnitPoint2, secondUnitPoint2, thirdUnitPoint, fourthUnitPoint);
            UnitPoint unitPoint = IntersectLines(firstUnitPoint3, secondUnitPoint3, thirdUnitPoint, fourthUnitPoint);
            UnitPoint otherUnitPoint = IntersectLines(firstUnitPoint, secondUnitPoint, firstUnitPoint2, secondUnitPoint2);
            UnitPoint item2 = IntersectLines(firstUnitPoint, secondUnitPoint, firstUnitPoint3, secondUnitPoint3);
            double num = item.Distance(unitPoint);
            double distance = item.Distance(otherUnitPoint);
            double num3 = num * distance;
            if (num3 < value)
            {
                points = [item, otherUnitPoint, item2, unitPoint];
                value = num3;
            }
        }
    }
}
