using System;
using System.Collections.Generic;

namespace SteelsCAM.CadCam.ImportExport
{
    public class CAngleProcessor
    {
        public static bool Process(List<List<CAngleData>> list_0)
        {
            bool result = false;
            for (int i = 0; i < list_0.Count; i++)
            {
                List<CAngleData> list_1 = list_0[i];
                List<CAngleData> value = ProcessForward(list_1, out bool bool_);
                if (bool_)
                {
                    value = ProcessBackward(list_1, out bool_);
                }
                if (!bool_)
                {
                    result = true;
                    list_0[i] = value;
                }
            }
            return result;
        }

        public static List<CAngleData> ProcessForward(List<CAngleData> list_0, out bool bool_0)
        {
            List<CAngleData> list = CAngleData.CloneCAngleDataList(list_0);
            int num = 0;
            while (true)
            {
                if (num < list.Count - 1)
                {
                    double endAngle = list[num].EndAngle;
                    if (!smethod_0(list[num].StartAngle) || !smethod_0(list[num].EndAngle))
                    {
                        break;
                    }
                    double startAngle = list[num + 1].StartAngle;
                    if (Math.Abs(startAngle - endAngle) > 200.0)
                    {
                        UpdateNext(list, num + 1);
                        startAngle = list[num + 1].StartAngle;
                        if (!(Math.Abs(startAngle - endAngle) <= 200.0))
                        {
                            bool_0 = true;
                            return list_0;
                        }
                    }
                    num++;
                    continue;
                }
                int num2 = 0;
                while (true)
                {
                    if (num2 < list.Count)
                    {
                        if (!smethod_0(list[num2].StartAngle) || !smethod_0(list[num2].EndAngle))
                        {
                            break;
                        }
                        num2++;
                        continue;
                    }
                    bool_0 = false;
                    return list;
                }
                bool_0 = true;
                return list_0;
            }
            bool_0 = true;
            return list_0;
        }

        private static bool smethod_0(double double_0)
        {
            Configuration configuration = Configuration.GetConfiguration();
            if (configuration.IsNewTorch)
            {
                return true;
            }
            if (double_0 >= -90.0)
            {
                return double_0 <= 450.0;
            }
            return false;
        }

        public static List<CAngleData> ProcessBackward(List<CAngleData> list_0, out bool bool_0)
        {
            List<CAngleData> list = CAngleData.CloneCAngleDataList(list_0);
            int num = list.Count - 1;
            while (true)
            {
                if (num > 0)
                {
                    double startAngle = list[num].StartAngle;
                    if (!smethod_0(list[num].StartAngle) || !smethod_0(list[num].EndAngle))
                    {
                        break;
                    }
                    double endAngle = list[num - 1].EndAngle;
                    if (Math.Abs(endAngle - startAngle) > 200.0)
                    {
                        UpdatePrev(list, num - 1);
                        endAngle = list[num - 1].EndAngle;
                        if (!(Math.Abs(endAngle - startAngle) <= 200.0))
                        {
                            bool_0 = true;
                            return list_0;
                        }
                    }
                    num--;
                    continue;
                }
                int num2 = 0;
                while (true)
                {
                    if (num2 < list.Count)
                    {
                        if (!smethod_0(list[num2].StartAngle) || !smethod_0(list[num2].EndAngle))
                        {
                            break;
                        }
                        num2++;
                        continue;
                    }
                    bool_0 = false;
                    return list;
                }
                bool_0 = true;
                return list_0;
            }
            bool_0 = true;
            return list_0;
        }

        public static void UpdateNext(List<CAngleData> list_0, int int_0)
        {
            double startAngle = list_0[int_0].StartAngle;
            double endAngle = list_0[int_0 - 1].EndAngle;
            double num = Math.Abs(startAngle + 360.0 - endAngle);
            double num2 = Math.Abs(startAngle - 360.0 - endAngle);
            if (num < num2)
            {
                if (list_0[int_0].IsArc)
                {
                    double num3 = list_0[int_0].EndAngle - list_0[int_0].StartAngle;
                    list_0[int_0].StartAngle = startAngle + 360.0;
                    list_0[int_0].EndAngle = startAngle + 360.0 + num3;
                }
                else
                {
                    list_0[int_0].StartAngle = startAngle + 360.0;
                    list_0[int_0].EndAngle = startAngle + 360.0;
                }
            }
            else if (list_0[int_0].IsArc)
            {
                double num4 = list_0[int_0].EndAngle - list_0[int_0].StartAngle;
                list_0[int_0].StartAngle = startAngle - 360.0;
                list_0[int_0].EndAngle = startAngle - 360.0 + num4;
            }
            else
            {
                list_0[int_0].StartAngle = startAngle - 360.0;
                list_0[int_0].EndAngle = startAngle - 360.0;
            }
            list_0[int_0].IsChanged = true;
        }

        public static void UpdatePrev(List<CAngleData> list_0, int int_0)
        {
            double startAngle = list_0[int_0 + 1].StartAngle;
            double endAngle = list_0[int_0].EndAngle;
            double num = Math.Abs(endAngle + 360.0 - startAngle);
            double num2 = Math.Abs(endAngle - 360.0 - startAngle);
            if (num < num2)
            {
                if (list_0[int_0].IsArc)
                {
                    double num3 = list_0[int_0].StartAngle - list_0[int_0].EndAngle;
                    list_0[int_0].EndAngle = endAngle + 360.0;
                    list_0[int_0].StartAngle = endAngle + 360.0 + num3;
                }
                else
                {
                    list_0[int_0].StartAngle = endAngle + 360.0;
                    list_0[int_0].EndAngle = endAngle + 360.0;
                }
            }
            else if (list_0[int_0].IsArc)
            {
                double num4 = list_0[int_0].StartAngle - list_0[int_0].EndAngle;
                list_0[int_0].EndAngle = endAngle - 360.0;
                list_0[int_0].StartAngle = endAngle - 360.0 + num4;
            }
            else
            {
                list_0[int_0].StartAngle = endAngle - 360.0;
                list_0[int_0].EndAngle = endAngle - 360.0;
            }
            list_0[int_0].IsChanged = true;
        }
    }
}
