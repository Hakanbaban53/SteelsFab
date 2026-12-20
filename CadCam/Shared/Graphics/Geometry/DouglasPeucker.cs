using System;
using System.Collections.Generic;

namespace SteelsCAM.CadCam.CAMHelper
{
    public class DouglasPeucker
    {
        public static List<IDrawObject> DouglasPeuckerSimplify(List<IDrawObject> list_0, float float_0)
        {
            List<UnitPoint> list = new();
            List<IDrawObject> list2 = new();
            List<IDrawObject> list3 = new();
            foreach (IDrawObject item in list_0)
            {
                if (!(item is LineTool) && !(item is PolyLineTool))
                {
                    if (list.Count > 0)
                    {
                        list2.Add(PolyLineTool.GetPolyLine(DouglasPeuckerReduction(list, float_0).ToArray()));
                        list.Clear();
                    }
                    list2.Add(item);
                }
                else
                {
                    list.AddRange(item.GetPolylinePoints(isAllPoints: true).ToList());
                    list3.Add(item);
                }
            }
            if (list.Count > 0)
            {
                list2.Add(PolyLineTool.GetPolyLine(DouglasPeuckerReduction(list, float_0).ToArray()));
                list.Clear();
            }
            return list2;
        }

        public static List<UnitPoint> DouglasPeuckerReduction(List<UnitPoint> list_0, double double_0)
        {
            if (list_0 != null && list_0.Count >= 3)
            {
                int num = list_0.Count - 1;
                List<int> list_1 = new();
                list_1.Add(0);
                list_1.Add(num);
                smethod_0(list_0, 0, num, double_0, ref list_1);
                List<UnitPoint> list = new();
                list_1.Sort();
                {
                    foreach (int item in list_1)
                    {
                        list.Add(list_0[item]);
                    }
                    return list;
                }
            }
            return list_0;
        }

        private static void smethod_0(List<UnitPoint> list_0, int int_0, int int_1, double double_0, ref List<int> list_1)
        {
            double num = 0.0;
            int num2 = 0;
            for (int i = int_0; i < int_1; i++)
            {
                double num3 = smethod_1(list_0[int_0], list_0[int_1], list_0[i]);
                if (num3 > num)
                {
                    num = num3;
                    num2 = i;
                }
            }
            if (num > double_0 && num2 != 0)
            {
                list_1.Add(num2);
                smethod_0(list_0, int_0, num2, double_0, ref list_1);
                smethod_0(list_0, num2, int_1, double_0, ref list_1);
            }
        }

        private static double smethod_1(UnitPoint unitPoint_0, UnitPoint unitPoint_1, UnitPoint unitPoint_2)
        {
            return smethod_2(unitPoint_2, unitPoint_0, unitPoint_1);
        }

        private static double smethod_2(UnitPoint unitPoint_0, UnitPoint unitPoint_1, UnitPoint unitPoint_2)
        {
            double num = unitPoint_2.X - unitPoint_1.X;
            double num2 = unitPoint_2.Y - unitPoint_1.Y;
            if (num == 0.0 && num2 == 0.0)
            {
                num = unitPoint_0.X - unitPoint_1.X;
                num2 = unitPoint_0.Y - unitPoint_1.Y;
                return Math.Sqrt(num * num + num2 * num2);
            }
            double num3 = ((unitPoint_0.X - unitPoint_1.X) * num + (unitPoint_0.Y - unitPoint_1.Y) * num2) / (num * num + num2 * num2);
            UnitPoint empty;
            if (num3 < 0.0)
            {
                empty = new UnitPoint(unitPoint_1.X, unitPoint_1.Y);
            }
            else
            {
                empty = (!(num3 > 1.0)) ? new UnitPoint(unitPoint_1.X + num3 * num, unitPoint_1.Y + num3 * num2) : new UnitPoint(unitPoint_2.X, unitPoint_2.Y);
            }
            num = unitPoint_0.X - empty.X;
            num2 = unitPoint_0.Y - empty.Y;
            return Math.Sqrt(num * num + num2 * num2);
        }
    }
}
