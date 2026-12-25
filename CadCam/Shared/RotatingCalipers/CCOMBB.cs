using SteelsFab.CadCam.Shared.Core;
using System;
using System.Collections.Generic;

namespace SteelsFab.CadCam.Shared.RotatingCalipers
{
    internal class CCOMBB
    {
        private List<UnitPoint>? list_0;

        private double double_0;

        private List<UnitPoint>? list_1;

        private readonly int int_0 = 15;

        public static UnitPoint IntersectLines(UnitPoint firstUnitPoint, UnitPoint secondUnitPoint, UnitPoint thirdUnitPoint, UnitPoint fourthUnitPoint)
        {
            double num = (secondUnitPoint.XWhole * fourthUnitPoint.YWhole) - (secondUnitPoint.YWhole * fourthUnitPoint.XWhole);
            double num2 = thirdUnitPoint.XWhole - firstUnitPoint.XWhole;
            double num3 = thirdUnitPoint.YWhole - firstUnitPoint.YWhole;
            double num4 = ((num2 * fourthUnitPoint.YWhole) - (num3 * fourthUnitPoint.XWhole)) / num;
            return new UnitPoint(firstUnitPoint.XWhole + (num4 * secondUnitPoint.XWhole), firstUnitPoint.YWhole + (num4 * secondUnitPoint.YWhole));
        }

        public List<UnitPoint> CalcOmbb(IReadOnlyList<UnitPoint> unitPoints)
        {
            double_0 = double.MaxValue;
            list_0 = [];
            list_1 = [];
            ArgumentNullException.ThrowIfNull(unitPoints);
            for (int i = 0; i < unitPoints.Count; i++)
            {
                list_1.Add(unitPoints[(i + 1) % unitPoints.Count].Difference(unitPoints[i]));
                list_1[i] = list_1[i].Normalize();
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
            UnitPoint unitPoint_ = new(0.0, -1.0);
            UnitPoint unitPoint_2 = new(0.0, 1.0);
            UnitPoint fourthUnitPoint = new(-1.0, 0.0);
            UnitPoint secondUnitPoint = new(1.0, 0.0);
            double[] array = new double[4];
            for (int k = 0; k < unitPoints.Count; k++)
            {
                UnitPoint unitPoint4 = list_1[num];
                UnitPoint unitPoint5 = list_1[num2];
                UnitPoint unitPoint6 = list_1[num3];
                UnitPoint unitPoint7 = list_1[num4];
                array[0] = Math.Acos(Math.Round((unitPoint_.XWhole * unitPoint4.XWhole) + (unitPoint_.YWhole * unitPoint4.YWhole), int_0));
                array[1] = Math.Acos(Math.Round((unitPoint_2.XWhole * unitPoint5.XWhole) + (unitPoint_2.YWhole * unitPoint5.YWhole), int_0));
                array[2] = Math.Acos(Math.Round((fourthUnitPoint.XWhole * unitPoint6.XWhole) + (fourthUnitPoint.YWhole * unitPoint6.YWhole), int_0));
                array[3] = Math.Acos(Math.Round((secondUnitPoint.XWhole * unitPoint7.XWhole) + (secondUnitPoint.YWhole * unitPoint7.YWhole), int_0));
                double num5 = array[0];
                if (double.IsNaN(num5))
                {
                    Method0(unitPoints[num], unitPoint_, unitPoints[num2], unitPoint_2, unitPoints[num3], fourthUnitPoint, unitPoints[num4], secondUnitPoint);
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
                            unitPoint_ = list_1[num].Clone();
                            unitPoint_2 = unitPoint_.Clone();
                            unitPoint_2.Negate();
                            fourthUnitPoint = unitPoint_.Orthogonal();
                            secondUnitPoint = fourthUnitPoint.Clone();
                            secondUnitPoint.Negate();
                            num = (num + 1) % unitPoints.Count;
                            break;
                        case 1:
                            unitPoint_2 = list_1[num2].Clone();
                            unitPoint_ = unitPoint_2.Clone();
                            unitPoint_.Negate();
                            fourthUnitPoint = unitPoint_.Orthogonal();
                            secondUnitPoint = fourthUnitPoint.Clone();
                            secondUnitPoint.Negate();
                            num2 = (num2 + 1) % unitPoints.Count;
                            break;
                        case 2:
                            fourthUnitPoint = list_1[num3].Clone();
                            secondUnitPoint = fourthUnitPoint.Clone();
                            secondUnitPoint.Negate();
                            unitPoint_ = secondUnitPoint.Orthogonal();
                            unitPoint_2 = unitPoint_.Clone();
                            unitPoint_2.Negate();
                            num3 = (num3 + 1) % unitPoints.Count;
                            break;
                        case 3:
                            secondUnitPoint = list_1[num4].Clone();
                            fourthUnitPoint = secondUnitPoint.Clone();
                            fourthUnitPoint.Negate();
                            unitPoint_ = secondUnitPoint.Orthogonal();
                            unitPoint_2 = unitPoint_.Clone();
                            unitPoint_2.Negate();
                            num4 = (num4 + 1) % unitPoints.Count;
                            break;
                        default:
                            break;
                    }
                    break;
                }
                Method0(unitPoints[num], unitPoint_, unitPoints[num2], unitPoint_2, unitPoints[num3], fourthUnitPoint, unitPoints[num4], secondUnitPoint);
            }
            return list_0;
        }

        private void Method0(UnitPoint unitPoint_0, UnitPoint unitPoint_1, UnitPoint unitPoint_2, UnitPoint unitPoint_3, UnitPoint thirdUnitPoint, UnitPoint fourthUnitPoint, UnitPoint firstUnitPoint, UnitPoint secondUnitPoint)
        {
            UnitPoint item = IntersectLines(unitPoint_0, unitPoint_1, thirdUnitPoint, fourthUnitPoint);
            UnitPoint unitPoint = IntersectLines(unitPoint_2, unitPoint_3, thirdUnitPoint, fourthUnitPoint);
            UnitPoint otherUnitPoint = IntersectLines(firstUnitPoint, secondUnitPoint, unitPoint_0, unitPoint_1);
            UnitPoint item2 = IntersectLines(firstUnitPoint, secondUnitPoint, unitPoint_2, unitPoint_3);
            double num = item.Distance(unitPoint);
            double distance = item.Distance(otherUnitPoint);
            double num3 = num * distance;
            if (num3 < double_0)
            {
                list_0 = [item, otherUnitPoint, item2, unitPoint];
                double_0 = num3;
            }
        }
    }
}
