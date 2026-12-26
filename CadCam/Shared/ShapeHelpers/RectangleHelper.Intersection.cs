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

        public static bool IntersectsWith(RectangleF first, RectangleF second)
        {
            return IsNotClearlyGreater(second.X, first.X + first.Width) && IsNotClearlyGreater(first.X, second.X + second.Width) && IsNotClearlyGreater(second.Y, first.Y + first.Height) && IsNotClearlyGreater(first.Y, second.Y + second.Height);
        }

        private static bool IsNotClearlyGreater(double first, double second)
        {
            double num = 0.0001;
            double firstSteps = Math.Floor(first / num);
            double secondSteps = Math.Floor(second / num);
            return !(firstSteps - secondSteps > 1.0);
        }
    }
}
