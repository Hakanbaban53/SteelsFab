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
            double angleStep = absoluteSweep / samplePoints * (Math.PI / 180.0);
            if (angleStep < 0.0)
            {
                angleStep = Math.PI / 180.0;
            }
            int pointLimit = samplePoints - 2;
            double startRadians = num * (Math.PI / 180.0);
            double endRadians = endAngle * (Math.PI / 180.0);
            if (clockwise)
            {
                if (num < endAngle)
                {
                    double loweringRadians = startRadians - angleStep;
                    while (loweringRadians >= 0.0 && list.Count != pointLimit)
                    {
                        UnitPoint item = new()
                        {
                            X = (Math.Cos(loweringRadians) * radius) + xWhole,
                            Y = (Math.Sin(loweringRadians) * radius) + yWhole
                        };
                        list.Add(item);
                        loweringRadians -= angleStep;
                    }
                    double topRadians = (Math.PI * 2.0) - angleStep;
                    while (topRadians > endRadians && list.Count != pointLimit)
                    {
                        UnitPoint unitPoint = new()
                        {
                            X = (Math.Cos(topRadians) * radius) + xWhole,
                            Y = (Math.Sin(topRadians) * radius) + yWhole
                        };
                        list.Add(unitPoint);
                        topRadians -= angleStep;
                    }
                }
                else
                {
                    double downRadians = startRadians - angleStep;
                    while (downRadians > endRadians && list.Count != pointLimit)
                    {
                        UnitPoint otherUnitPoint = new()
                        {
                            X = (Math.Cos(downRadians) * radius) + xWhole,
                            Y = (Math.Sin(downRadians) * radius) + yWhole
                        };
                        list.Add(otherUnitPoint);
                        downRadians -= angleStep;
                    }
                }
            }
            else if (num > endAngle)
            {
                for (double upperRadians = startRadians + angleStep; upperRadians <= Math.PI * 2.0; upperRadians += angleStep)
                {
                    if (list.Count == pointLimit)
                    {
                        break;
                    }
                    UnitPoint thirdUnitPoint = new()
                    {
                        X = (Math.Cos(upperRadians) * radius) + xWhole,
                        Y = (Math.Sin(upperRadians) * radius) + yWhole
                    };
                    list.Add(thirdUnitPoint);
                }
                for (double lowerRadians = angleStep; lowerRadians < endRadians; lowerRadians += angleStep)
                {
                    if (list.Count == pointLimit)
                    {
                        break;
                    }
                    UnitPoint fourthUnitPoint = new()
                    {
                        X = (Math.Cos(lowerRadians) * radius) + xWhole,
                        Y = (Math.Sin(lowerRadians) * radius) + yWhole
                    };
                    list.Add(fourthUnitPoint);
                }
            }
            else
            {
                for (double spanRadians = startRadians + angleStep; spanRadians < endRadians; spanRadians += angleStep)
                {
                    if (list.Count == pointLimit)
                    {
                        break;
                    }
                    UnitPoint sample = new()
                    {
                        X = (Math.Cos(spanRadians) * radius) + xWhole,
                        Y = (Math.Sin(spanRadians) * radius) + yWhole
                    };
                    list.Add(sample);
                }
            }
            list.Insert(0, start);
            list.Add(end);
            return [.. list];
        }
    }
}
