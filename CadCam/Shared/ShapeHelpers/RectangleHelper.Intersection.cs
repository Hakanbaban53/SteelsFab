using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.Graphics.Geometry;
using System;

namespace SteelsFab.CadCam.Shared.ShapeHelpers
{
    internal static partial class RectangleHelper
    {
        public static UnitPoint RectangleCenterPoint(RectangleF rectangle)
        {
            return new UnitPoint(rectangle.Left + (rectangle.Width / 2.0), rectangle.Top + (rectangle.Height / 2.0));
        }

        public static bool IntersectsWith(RectangleF rectangleF0, RectangleF rectangleF1)
        {
            return IsNotClearlyGreater(rectangleF1.X, rectangleF0.X + rectangleF0.Width) && IsNotClearlyGreater(rectangleF0.X, rectangleF1.X + rectangleF1.Width) && IsNotClearlyGreater(rectangleF1.Y, rectangleF0.Y + rectangleF0.Height) && IsNotClearlyGreater(rectangleF0.Y, rectangleF1.Y + rectangleF1.Height);
        }

        private static bool IsNotClearlyGreater(double double_0, double double_1)
        {
            double num = 0.0001;
            double num2 = Math.Floor(double_0 / num);
            double num3 = Math.Floor(double_1 / num);
            return !(num2 - num3 > 1.0);
        }
    }
}
