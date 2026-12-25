using SteelsFab.CadCam.Shared.Graphics.Geometry;
using System.Diagnostics.CodeAnalysis;
using System;
using System.Collections.Generic;

namespace SteelsFab.CadCam.Shared.Core
{
    internal static class LineToArcHelper
    {
        public static Arc3Tool? LineToArc(LineParameter lineParameter0, LineParameter lineParameter1)
        {
            Arc3Tool? result = null;
            UnitPoint unitPoint_;
            UnitPoint unitPoint_2;
            UnitPoint unitPoint_3;
            ArgumentNullException.ThrowIfNull(lineParameter0);
            ArgumentNullException.ThrowIfNull(lineParameter1);
            if (lineParameter0.StartPoint == lineParameter1.StartPoint)
            {
                unitPoint_ = lineParameter0.EndPoint;
                unitPoint_2 = lineParameter0.StartPoint;
                unitPoint_3 = lineParameter1.EndPoint;
            }
            else if (lineParameter0.StartPoint == lineParameter1.EndPoint)
            {
                unitPoint_ = lineParameter0.EndPoint;
                unitPoint_2 = lineParameter0.StartPoint;
                unitPoint_3 = lineParameter1.StartPoint;
            }
            else if (lineParameter0.EndPoint == lineParameter1.StartPoint)
            {
                unitPoint_ = lineParameter0.StartPoint;
                unitPoint_2 = lineParameter0.EndPoint;
                unitPoint_3 = lineParameter1.EndPoint;
            }
            else
            {
                if (!(lineParameter0.EndPoint == lineParameter1.EndPoint))
                {
                    _ = Common.ShowMessage(lineParameter0.ToString() + "\n" + lineParameter1.ToString() + "\nLine 1 and Line 2 above are not connected lines");
                    return result;
                }
                unitPoint_ = lineParameter0.StartPoint;
                unitPoint_2 = lineParameter0.EndPoint;
                unitPoint_3 = lineParameter1.StartPoint;
            }
            return Smethod0(unitPoint_, unitPoint_2, unitPoint_3);
        }

        private static Arc3Tool Smethod0(UnitPoint unitPoint_0, UnitPoint unitPoint_1, UnitPoint unitPoint_2)
        {
            return (Arc3Tool)ShapeFactory.CreateShape(CommonEnums.EShape.Arc3, new Arc3Parameter(CommonEnums.EArc3Type.kArc3P123, unitPoint_0, unitPoint_1, unitPoint_2));
        }

        [return: NotNullIfNotNull(nameof(list0))]
        public static IReadOnlyList<PointF>? DouglasPeuckerReduction(IReadOnlyList<PointF>? list0, double double0)
        {
            if (list0 != null && list0.Count >= 3)
            {
                int num = 0;
                int num2 = list0.Count - 1;
                List<int> list_1 = [0, num2];
                while (list0[num].Equals(list0[num2]))
                {
                    num2--;
                }
                Smethod1(list0, num, num2, double0, ref list_1);
                List<PointF> list = [];
                list_1.Sort();
                {
                    foreach (int item in list_1)
                    {
                        list.Add(list0[item]);
                    }
                    return list;
                }
            }
            return list0;
        }

        private static void Smethod1(IReadOnlyList<PointF> list_0, int int_0, int int_1, double double_0, ref List<int> list_1)
        {
            double num = 0.0;
            int num2 = 0;
            for (int i = int_0; i < int_1; i++)
            {
                double num3 = PerpendicularDistance(list_0[int_0], list_0[int_1], list_0[i]);
                if (num3 > num)
                {
                    num = num3;
                    num2 = i;
                }
            }
            if (num > double_0 && num2 != 0)
            {
                list_1.Add(num2);
                Smethod1(list_0, int_0, num2, double_0, ref list_1);
                Smethod1(list_0, num2, int_1, double_0, ref list_1);
            }
        }

        public static double PerpendicularDistance(PointF pointF0, PointF pointF1, PointF pointF2)
        {
            double num = Math.Abs(0.5 * ((pointF0.X * pointF1.Y) + (pointF1.X * pointF2.Y) + (pointF2.X * pointF0.Y) - (pointF1.X * pointF0.Y) - (pointF2.X * pointF1.Y) - (pointF0.X * pointF2.Y)));
            double num2 = Math.Sqrt(Math.Pow(pointF0.X - pointF1.X, 2.0) + Math.Pow(pointF0.Y - pointF1.Y, 2.0));
            return num / num2 * 2.0;
        }
    }
}
