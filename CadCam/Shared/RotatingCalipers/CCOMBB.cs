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

        public static UnitPoint IntersectLines(UnitPoint unitPoint0, UnitPoint unitPoint1, UnitPoint unitPoint2, UnitPoint unitPoint3)
        {
            double num = (unitPoint1.XWhole * unitPoint3.YWhole) - (unitPoint1.YWhole * unitPoint3.XWhole);
            double num2 = unitPoint2.XWhole - unitPoint0.XWhole;
            double num3 = unitPoint2.YWhole - unitPoint0.YWhole;
            double num4 = ((num2 * unitPoint3.YWhole) - (num3 * unitPoint3.XWhole)) / num;
            return new UnitPoint(unitPoint0.XWhole + (num4 * unitPoint1.XWhole), unitPoint0.YWhole + (num4 * unitPoint1.YWhole));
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
            UnitPoint unitPoint2 = new(double.NegativeInfinity, double.NegativeInfinity);
            int num = 0;
            int num2 = 0;
            int num3 = 0;
            int num4 = 0;
            for (int j = 0; j < unitPoints.Count; j++)
            {
                UnitPoint unitPoint3 = unitPoints[j];
                if (unitPoint3.XWhole < unitPoint.XWhole)
                {
                    unitPoint.XWhole = unitPoint3.XWhole;
                    num = j;
                }
                if (unitPoint3.XWhole > unitPoint2.XWhole)
                {
                    unitPoint2.XWhole = unitPoint3.XWhole;
                    num2 = j;
                }
                if (unitPoint3.YWhole < unitPoint.YWhole)
                {
                    unitPoint.YWhole = unitPoint3.YWhole;
                    num4 = j;
                }
                if (unitPoint3.YWhole > unitPoint2.YWhole)
                {
                    unitPoint2.YWhole = unitPoint3.YWhole;
                    num3 = j;
                }
            }
            UnitPoint unitPoint_ = new(0.0, -1.0);
            UnitPoint unitPoint_2 = new(0.0, 1.0);
            UnitPoint unitPoint_3 = new(-1.0, 0.0);
            UnitPoint unitPoint_4 = new(1.0, 0.0);
            double[] array = new double[4];
            for (int k = 0; k < unitPoints.Count; k++)
            {
                UnitPoint unitPoint4 = list_1[num];
                UnitPoint unitPoint5 = list_1[num2];
                UnitPoint unitPoint6 = list_1[num3];
                UnitPoint unitPoint7 = list_1[num4];
                array[0] = Math.Acos(Math.Round((unitPoint_.XWhole * unitPoint4.XWhole) + (unitPoint_.YWhole * unitPoint4.YWhole), int_0));
                array[1] = Math.Acos(Math.Round((unitPoint_2.XWhole * unitPoint5.XWhole) + (unitPoint_2.YWhole * unitPoint5.YWhole), int_0));
                array[2] = Math.Acos(Math.Round((unitPoint_3.XWhole * unitPoint6.XWhole) + (unitPoint_3.YWhole * unitPoint6.YWhole), int_0));
                array[3] = Math.Acos(Math.Round((unitPoint_4.XWhole * unitPoint7.XWhole) + (unitPoint_4.YWhole * unitPoint7.YWhole), int_0));
                double num5 = array[0];
                if (double.IsNaN(num5))
                {
                    Method0(unitPoints[num], unitPoint_, unitPoints[num2], unitPoint_2, unitPoints[num3], unitPoint_3, unitPoints[num4], unitPoint_4);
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
                            unitPoint_3 = unitPoint_.Orthogonal();
                            unitPoint_4 = unitPoint_3.Clone();
                            unitPoint_4.Negate();
                            num = (num + 1) % unitPoints.Count;
                            break;
                        case 1:
                            unitPoint_2 = list_1[num2].Clone();
                            unitPoint_ = unitPoint_2.Clone();
                            unitPoint_.Negate();
                            unitPoint_3 = unitPoint_.Orthogonal();
                            unitPoint_4 = unitPoint_3.Clone();
                            unitPoint_4.Negate();
                            num2 = (num2 + 1) % unitPoints.Count;
                            break;
                        case 2:
                            unitPoint_3 = list_1[num3].Clone();
                            unitPoint_4 = unitPoint_3.Clone();
                            unitPoint_4.Negate();
                            unitPoint_ = unitPoint_4.Orthogonal();
                            unitPoint_2 = unitPoint_.Clone();
                            unitPoint_2.Negate();
                            num3 = (num3 + 1) % unitPoints.Count;
                            break;
                        case 3:
                            unitPoint_4 = list_1[num4].Clone();
                            unitPoint_3 = unitPoint_4.Clone();
                            unitPoint_3.Negate();
                            unitPoint_ = unitPoint_4.Orthogonal();
                            unitPoint_2 = unitPoint_.Clone();
                            unitPoint_2.Negate();
                            num4 = (num4 + 1) % unitPoints.Count;
                            break;
                        default:
                            break;
                    }
                    break;
                }
                Method0(unitPoints[num], unitPoint_, unitPoints[num2], unitPoint_2, unitPoints[num3], unitPoint_3, unitPoints[num4], unitPoint_4);
            }
            return list_0;
        }

        private void Method0(UnitPoint unitPoint_0, UnitPoint unitPoint_1, UnitPoint unitPoint_2, UnitPoint unitPoint_3, UnitPoint unitPoint_4, UnitPoint unitPoint_5, UnitPoint unitPoint_6, UnitPoint unitPoint_7)
        {
            UnitPoint item = IntersectLines(unitPoint_0, unitPoint_1, unitPoint_4, unitPoint_5);
            UnitPoint unitPoint = IntersectLines(unitPoint_2, unitPoint_3, unitPoint_4, unitPoint_5);
            UnitPoint unitPoint2 = IntersectLines(unitPoint_6, unitPoint_7, unitPoint_0, unitPoint_1);
            UnitPoint item2 = IntersectLines(unitPoint_6, unitPoint_7, unitPoint_2, unitPoint_3);
            double num = item.Distance(unitPoint);
            double num2 = item.Distance(unitPoint2);
            double num3 = num * num2;
            if (num3 < double_0)
            {
                list_0 = [item, unitPoint2, item2, unitPoint];
                double_0 = num3;
            }
        }
    }
}
