using SteelsFab.CadCam.Shared.Core;
using System;
using System.Collections.Generic;

namespace SteelsFab.CadCam.Shared.ShapeHelpers
{
    internal partial class ArcHelper
    {
        internal static UnitPoint[] SampleCurve(UnitPoint center, double radius, UnitPoint start, UnitPoint end,
            double num, double endAngle, double sweep, bool clockwise, int samplePoints)
        {
            double xWhole = center.XWhole;
            double yWhole = center.YWhole;
            if (num < 0.0)
            {
                num += 360.0;
            }
            if (endAngle < 0.0)
            {
                endAngle += 360.0;
            }
            num %= 360.0;
            endAngle %= 360.0;
            List<UnitPoint> list = [];
            double absoluteSweep = Math.Abs(sweep);
            double num4 = absoluteSweep / samplePoints * (Math.PI / 180.0);
            if (num4 < 0.0)
            {
                num4 = Math.PI / 180.0;
            }
            int num5 = samplePoints - 2;
            double num6 = num * (Math.PI / 180.0);
            double num7 = endAngle * (Math.PI / 180.0);
            if (clockwise)
            {
                if (num < endAngle)
                {
                    double num8 = num6 - num4;
                    while (num8 >= 0.0 && list.Count != num5)
                    {
                        UnitPoint item = new()
                        {
                            X = (Math.Cos(num8) * radius) + xWhole,
                            Y = (Math.Sin(num8) * radius) + yWhole
                        };
                        list.Add(item);
                        num8 -= num4;
                    }
                    double num9 = (Math.PI * 2.0) - num4;
                    while (num9 > num7 && list.Count != num5)
                    {
                        UnitPoint unitPoint = new()
                        {
                            X = (Math.Cos(num9) * radius) + xWhole,
                            Y = (Math.Sin(num9) * radius) + yWhole
                        };
                        list.Add(unitPoint);
                        num9 -= num4;
                    }
                }
                else
                {
                    double num10 = num6 - num4;
                    while (num10 > num7 && list.Count != num5)
                    {
                        UnitPoint otherUnitPoint = new()
                        {
                            X = (Math.Cos(num10) * radius) + xWhole,
                            Y = (Math.Sin(num10) * radius) + yWhole
                        };
                        list.Add(otherUnitPoint);
                        num10 -= num4;
                    }
                }
            }
            else if (num > endAngle)
            {
                for (double num11 = num6 + num4; num11 <= Math.PI * 2.0; num11 += num4)
                {
                    if (list.Count == num5)
                    {
                        break;
                    }
                    UnitPoint thirdUnitPoint = new()
                    {
                        X = (Math.Cos(num11) * radius) + xWhole,
                        Y = (Math.Sin(num11) * radius) + yWhole
                    };
                    list.Add(thirdUnitPoint);
                }
                for (double num12 = num4; num12 < num7; num12 += num4)
                {
                    if (list.Count == num5)
                    {
                        break;
                    }
                    UnitPoint fourthUnitPoint = new()
                    {
                        X = (Math.Cos(num12) * radius) + xWhole,
                        Y = (Math.Sin(num12) * radius) + yWhole
                    };
                    list.Add(fourthUnitPoint);
                }
            }
            else
            {
                for (double num13 = num6 + num4; num13 < num7; num13 += num4)
                {
                    if (list.Count == num5)
                    {
                        break;
                    }
                    UnitPoint item6 = new()
                    {
                        X = (Math.Cos(num13) * radius) + xWhole,
                        Y = (Math.Sin(num13) * radius) + yWhole
                    };
                    list.Add(item6);
                }
            }
            list.Insert(0, start);
            list.Add(end);
            return [.. list];
        }
    }
}
