using SteelsFab.CadCam.Shared.Core;
using System;
using System.Collections.Generic;

namespace SteelsFab.CadCam.CAM.ImportExport
{
    internal static class CAngleProcessor
    {
        public static bool Process(IList<List<CAngleData>> cAngleDatas)
        {
            ArgumentNullException.ThrowIfNull(cAngleDatas);
            bool result = false;
            for (int i = 0; i < cAngleDatas.Count; i++)
            {
                List<CAngleData> otherCAngleDatas = cAngleDatas[i];
                List<CAngleData> value = ProcessForward(otherCAngleDatas, out bool flag9);
                if (flag9)
                {
                    value = ProcessBackward(otherCAngleDatas, out flag9);
                }
                if (!flag9)
                {
                    result = true;
                    cAngleDatas[i] = value;
                }
            }
            return result;
        }

        public static List<CAngleData> ProcessForward(List<CAngleData> cAngleDatas, out bool bool0)
        {
            List<CAngleData> list = CAngleData.CloneCAngleDataList(cAngleDatas);
            int num = 0;
            while (true)
            {
                if (num < list.Count - 1)
                {
                    double endAngle = list[num].EndAngle;
                    if (!IsWithinTorchLimits(list[num].StartAngle) || !IsWithinTorchLimits(list[num].EndAngle))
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
                            bool0 = true;
                            return cAngleDatas;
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
                        if (!IsWithinTorchLimits(list[num2].StartAngle) || !IsWithinTorchLimits(list[num2].EndAngle))
                        {
                            break;
                        }
                        num2++;
                        continue;
                    }
                    bool0 = false;
                    return list;
                }
                bool0 = true;
                return cAngleDatas;
            }
            bool0 = true;
            return cAngleDatas;
        }

        private static bool IsWithinTorchLimits(double value6)
        {
            Configuration configuration = Configuration.GetConfiguration();
            return configuration.IsNewTorch || (value6 >= -90.0 && value6 <= 450.0);
        }

        public static List<CAngleData> ProcessBackward(List<CAngleData> cAngleDatas, out bool bool0)
        {
            List<CAngleData> list = CAngleData.CloneCAngleDataList(cAngleDatas);
            int num = list.Count - 1;
            while (true)
            {
                if (num > 0)
                {
                    double startAngle = list[num].StartAngle;
                    if (!IsWithinTorchLimits(list[num].StartAngle) || !IsWithinTorchLimits(list[num].EndAngle))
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
                            bool0 = true;
                            return cAngleDatas;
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
                        if (!IsWithinTorchLimits(list[num2].StartAngle) || !IsWithinTorchLimits(list[num2].EndAngle))
                        {
                            break;
                        }
                        num2++;
                        continue;
                    }
                    bool0 = false;
                    return list;
                }
                bool0 = true;
                return cAngleDatas;
            }
            bool0 = true;
            return cAngleDatas;
        }

        public static void UpdateNext(IReadOnlyList<CAngleData> cAngleDatas, int int0)
        {
            ArgumentNullException.ThrowIfNull(cAngleDatas);
            double startAngle = cAngleDatas[int0].StartAngle;
            double endAngle = cAngleDatas[int0 - 1].EndAngle;
            double num = Math.Abs(startAngle + 360.0 - endAngle);
            double num2 = Math.Abs(startAngle - 360.0 - endAngle);
            if (num < num2)
            {
                if (cAngleDatas[int0].IsArc)
                {
                    double num3 = cAngleDatas[int0].EndAngle - cAngleDatas[int0].StartAngle;
                    cAngleDatas[int0].StartAngle = startAngle + 360.0;
                    cAngleDatas[int0].EndAngle = startAngle + 360.0 + num3;
                }
                else
                {
                    cAngleDatas[int0].StartAngle = startAngle + 360.0;
                    cAngleDatas[int0].EndAngle = startAngle + 360.0;
                }
            }
            else if (cAngleDatas[int0].IsArc)
            {
                double num4 = cAngleDatas[int0].EndAngle - cAngleDatas[int0].StartAngle;
                cAngleDatas[int0].StartAngle = startAngle - 360.0;
                cAngleDatas[int0].EndAngle = startAngle - 360.0 + num4;
            }
            else
            {
                cAngleDatas[int0].StartAngle = startAngle - 360.0;
                cAngleDatas[int0].EndAngle = startAngle - 360.0;
            }
            cAngleDatas[int0].IsChanged = true;
        }

        public static void UpdatePrev(IReadOnlyList<CAngleData> cAngleDatas, int int0)
        {
            ArgumentNullException.ThrowIfNull(cAngleDatas);
            double startAngle = cAngleDatas[int0 + 1].StartAngle;
            double endAngle = cAngleDatas[int0].EndAngle;
            double num = Math.Abs(endAngle + 360.0 - startAngle);
            double num2 = Math.Abs(endAngle - 360.0 - startAngle);
            if (num < num2)
            {
                if (cAngleDatas[int0].IsArc)
                {
                    double num3 = cAngleDatas[int0].StartAngle - cAngleDatas[int0].EndAngle;
                    cAngleDatas[int0].EndAngle = endAngle + 360.0;
                    cAngleDatas[int0].StartAngle = endAngle + 360.0 + num3;
                }
                else
                {
                    cAngleDatas[int0].StartAngle = endAngle + 360.0;
                    cAngleDatas[int0].EndAngle = endAngle + 360.0;
                }
            }
            else if (cAngleDatas[int0].IsArc)
            {
                double num4 = cAngleDatas[int0].StartAngle - cAngleDatas[int0].EndAngle;
                cAngleDatas[int0].EndAngle = endAngle - 360.0;
                cAngleDatas[int0].StartAngle = endAngle - 360.0 + num4;
            }
            else
            {
                cAngleDatas[int0].StartAngle = endAngle - 360.0;
                cAngleDatas[int0].EndAngle = endAngle - 360.0;
            }
            cAngleDatas[int0].IsChanged = true;
        }
    }
}
