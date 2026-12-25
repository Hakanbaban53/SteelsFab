using SteelsFab.CadCam.Shared.Core;
using System.Diagnostics.CodeAnalysis;
using System;
using System.Collections.Generic;

namespace SteelsFab.CadCam.Shared.Graphics.Geometry
{
    internal static class DouglasPeucker
    {
        public static IReadOnlyList<IDrawObject> DouglasPeuckerSimplify(IReadOnlyList<IDrawObject> list0, float float0)
        {
            List<UnitPoint> list = [];
            List<IDrawObject> list2 = [];
            List<IDrawObject> list3 = [];
            ArgumentNullException.ThrowIfNull(list0);
            foreach (IDrawObject item in list0)
            {
                if (item is not LineTool and not PolyLineTool)
                {
                    if (list.Count > 0)
                    {
                        list2.Add(PolyLineTool.GetPolyLine([.. DouglasPeuckerReduction(list, float0)]));
                        list.Clear();
                    }
                    list2.Add(item);
                }
                else
                {
                    list.AddRange([.. item.GetPolylinePoints(isAllPoints: true)]);
                    list3.Add(item);
                }
            }
            if (list.Count > 0)
            {
                list2.Add(PolyLineTool.GetPolyLine([.. DouglasPeuckerReduction(list, float0)]));
                list.Clear();
            }
            return list2;
        }

        [return: NotNullIfNotNull(nameof(unitPoints))]
        public static List<UnitPoint>? DouglasPeuckerReduction(List<UnitPoint>? unitPoints, double double0)
        {
            if (unitPoints != null && unitPoints.Count >= 3)
            {
                int num = unitPoints.Count - 1;
                List<int> list_1 = [0, num];
                Smethod0(unitPoints, 0, num, double0, ref list_1);
                List<UnitPoint> list = [];
                list_1.Sort();
                {
                    foreach (int item in list_1)
                    {
                        list.Add(unitPoints[item]);
                    }
                    return list;
                }
            }
            return unitPoints;
        }

        private static void Smethod0(List<UnitPoint> unitPoints, int int_0, int int_1, double double_0, ref List<int> list_1)
        {
            double num = 0.0;
            int num2 = 0;
            for (int i = int_0; i < int_1; i++)
            {
                double num3 = Smethod1(unitPoints[int_0], unitPoints[int_1], unitPoints[i]);
                if (num3 > num)
                {
                    num = num3;
                    num2 = i;
                }
            }
            if (num > double_0 && num2 != 0)
            {
                list_1.Add(num2);
                Smethod0(unitPoints, int_0, num2, double_0, ref list_1);
                Smethod0(unitPoints, num2, int_1, double_0, ref list_1);
            }
        }

        private static double Smethod1(UnitPoint unitPoint_0, UnitPoint unitPoint_1, UnitPoint unitPoint_2)
        {
            return Smethod2(unitPoint_2, unitPoint_0, unitPoint_1);
        }

        private static double Smethod2(UnitPoint unitPoint_0, UnitPoint unitPoint_1, UnitPoint unitPoint_2)
        {
            double num = unitPoint_2.X - unitPoint_1.X;
            double num2 = unitPoint_2.Y - unitPoint_1.Y;
            if (num == 0.0 && num2 == 0.0)
            {
                num = unitPoint_0.X - unitPoint_1.X;
                num2 = unitPoint_0.Y - unitPoint_1.Y;
                return Math.Sqrt((num * num) + (num2 * num2));
            }
            double num3 = (((unitPoint_0.X - unitPoint_1.X) * num) + ((unitPoint_0.Y - unitPoint_1.Y) * num2)) / ((num * num) + (num2 * num2));
            UnitPoint empty = num3 < 0.0
                ? new UnitPoint(unitPoint_1.X, unitPoint_1.Y)
                : (!(num3 > 1.0)) ? new UnitPoint(unitPoint_1.X + (num3 * num), unitPoint_1.Y + (num3 * num2)) : new UnitPoint(unitPoint_2.X, unitPoint_2.Y);
            num = unitPoint_0.X - empty.X;
            num2 = unitPoint_0.Y - empty.Y;
            return Math.Sqrt((num * num) + (num2 * num2));
        }
    }
}
