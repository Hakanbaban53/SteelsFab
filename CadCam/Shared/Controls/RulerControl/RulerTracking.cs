using System;
using Avalonia;
using SteelsCAM.CadCam.Controls.RulerControl;

namespace SteelsCAM.CadCam.Shared.Controls.RulerControl
{
    internal static class RulerTracking
    {
        internal static Rect GetBand(Rect bounds, RulerOrientation orientation, double origin, double pointer)
        {
            if (bounds.Width <= 0 || bounds.Height <= 0 || !double.IsFinite(origin) || !double.IsFinite(pointer))
            {
                return default;
            }

            bool horizontal = orientation == RulerOrientation.orHorizontal;
            double minimum = horizontal ? bounds.Left : bounds.Top;
            double maximum = horizontal ? bounds.Right : bounds.Bottom;
            double start = Math.Max(minimum, Math.Min(origin, pointer));
            double end = Math.Min(maximum, Math.Max(origin, pointer));
            return end <= start
                ? default
                : horizontal
                ? new Rect(start, bounds.Top, end - start, bounds.Height)
                : new Rect(bounds.Left, start, bounds.Width, end - start);
        }
    }
}
