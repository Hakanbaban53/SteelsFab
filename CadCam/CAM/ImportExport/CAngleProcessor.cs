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
                List<CAngleData> value = ProcessForward(otherCAngleDatas, out bool succeeded);
                if (succeeded)
                {
                    value = ProcessBackward(otherCAngleDatas, out succeeded);
                }
                if (!succeeded)
                {
                    result = true;
                    cAngleDatas[i] = value;
                }
            }
            return result;
        }

        public static List<CAngleData> ProcessForward(List<CAngleData> cAngleDatas, out bool succeeded)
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
                            succeeded = true;
                            return cAngleDatas;
                        }
                    }
                    num++;
                    continue;
                }
                int startIndex = 0;
                while (true)
                {
                    if (startIndex < list.Count)
                    {
                        if (!IsWithinTorchLimits(list[startIndex].StartAngle) || !IsWithinTorchLimits(list[startIndex].EndAngle))
                        {
                            break;
                        }
                        startIndex++;
                        continue;
                    }
                    succeeded = false;
                    return list;
                }
                succeeded = true;
                return cAngleDatas;
            }
            succeeded = true;
            return cAngleDatas;
        }

        private static bool IsWithinTorchLimits(double angle)
        {
            Configuration configuration = Configuration.GetConfiguration();
            return configuration.IsNewTorch || (angle >= -90.0 && angle <= 450.0);
        }

        public static List<CAngleData> ProcessBackward(List<CAngleData> cAngleDatas, out bool succeeded)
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
                            succeeded = true;
                            return cAngleDatas;
                        }
                    }
                    num--;
                    continue;
                }
                int startIndex = 0;
                while (true)
                {
                    if (startIndex < list.Count)
                    {
                        if (!IsWithinTorchLimits(list[startIndex].StartAngle) || !IsWithinTorchLimits(list[startIndex].EndAngle))
                        {
                            break;
                        }
                        startIndex++;
                        continue;
                    }
                    succeeded = false;
                    return list;
                }
                succeeded = true;
                return cAngleDatas;
            }
            succeeded = true;
            return cAngleDatas;
        }

        public static void UpdateNext(IReadOnlyList<CAngleData> cAngleDatas, int index)
        {
            ArgumentNullException.ThrowIfNull(cAngleDatas);
            double startAngle = cAngleDatas[index].StartAngle;
            double endAngle = cAngleDatas[index - 1].EndAngle;
            double num = Math.Abs(startAngle + 360.0 - endAngle);
            double wrapDifference = Math.Abs(startAngle - 360.0 - endAngle);
            if (num < wrapDifference)
            {
                if (cAngleDatas[index].IsArc)
                {
                    double sweep = cAngleDatas[index].EndAngle - cAngleDatas[index].StartAngle;
                    cAngleDatas[index].StartAngle = startAngle + 360.0;
                    cAngleDatas[index].EndAngle = startAngle + 360.0 + sweep;
                }
                else
                {
                    cAngleDatas[index].StartAngle = startAngle + 360.0;
                    cAngleDatas[index].EndAngle = startAngle + 360.0;
                }
            }
            else if (cAngleDatas[index].IsArc)
            {
                double reverseSweep = cAngleDatas[index].EndAngle - cAngleDatas[index].StartAngle;
                cAngleDatas[index].StartAngle = startAngle - 360.0;
                cAngleDatas[index].EndAngle = startAngle - 360.0 + reverseSweep;
            }
            else
            {
                cAngleDatas[index].StartAngle = startAngle - 360.0;
                cAngleDatas[index].EndAngle = startAngle - 360.0;
            }
            cAngleDatas[index].IsChanged = true;
        }

        public static void UpdatePrev(IReadOnlyList<CAngleData> cAngleDatas, int index)
        {
            ArgumentNullException.ThrowIfNull(cAngleDatas);
            double startAngle = cAngleDatas[index + 1].StartAngle;
            double endAngle = cAngleDatas[index].EndAngle;
            double num = Math.Abs(endAngle + 360.0 - startAngle);
            double wrapDifference = Math.Abs(endAngle - 360.0 - startAngle);
            if (num < wrapDifference)
            {
                if (cAngleDatas[index].IsArc)
                {
                    double sweep = cAngleDatas[index].StartAngle - cAngleDatas[index].EndAngle;
                    cAngleDatas[index].EndAngle = endAngle + 360.0;
                    cAngleDatas[index].StartAngle = endAngle + 360.0 + sweep;
                }
                else
                {
                    cAngleDatas[index].StartAngle = endAngle + 360.0;
                    cAngleDatas[index].EndAngle = endAngle + 360.0;
                }
            }
            else if (cAngleDatas[index].IsArc)
            {
                double reverseSweep = cAngleDatas[index].StartAngle - cAngleDatas[index].EndAngle;
                cAngleDatas[index].EndAngle = endAngle - 360.0;
                cAngleDatas[index].StartAngle = endAngle - 360.0 + reverseSweep;
            }
            else
            {
                cAngleDatas[index].StartAngle = endAngle - 360.0;
                cAngleDatas[index].EndAngle = endAngle - 360.0;
            }
            cAngleDatas[index].IsChanged = true;
        }
    }
}
