using SteelsFab.CadCam.Shared.Core;
using System;
using System.Collections.Generic;

namespace SteelsFab.CadCam.Shared.ShapeHelpers
{
    internal partial class CircleHelper
    {
        internal static UnitPoint[] SampleCircle(UnitPoint center, double radius, int samplePoints)
        {
            double x = center.X;
            double y = center.Y;
            List<UnitPoint> list = [];
            if (radius == 0.0)
            {
                return [center];
            }
            int num = 360 / samplePoints;
            for (int i = 0; i < 360; i += num)
            {
                double angle = i * (Math.PI / 180.0);
                UnitPoint item = new()
                {
                    X = (Math.Cos(angle) * radius) + x,
                    Y = (Math.Sin(angle) * radius) + y
                };
                list.Add(item);
            }
            return [.. list];
        }
    }
}
