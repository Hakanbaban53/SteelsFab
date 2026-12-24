using SteelsCAM.CadCam.Shared.Core;

namespace SteelsCAM.CadCam.CAD.Input.InputParamClasses
{
    internal static class ParameterHelper
    {
        public static bool IsValidStartEndPoint(double xs, double ys, double xe, double ye)
        {
            return IsValidStartPoint(xs, ys) && IsValidEndPoint(xe, ye);
        }

        public static bool IsValidStartPoint(double xs, double ys)
        {
            return IsValidValue(xs) && IsValidValue(ys);
        }

        public static bool IsValidUnitPoint(UnitPoint up)
        {
            return IsValidValue(up.X) && IsValidValue(up.Y) && !up.IsNullOrEmpty();
        }

        public static bool IsValidEndPoint(double xe, double ye)
        {
            return IsValidValue(xe) && IsValidValue(ye);
        }

        public static bool IsValidValue(double valueTocheck)
        {
            return !double.IsNaN(valueTocheck) && !double.IsInfinity(valueTocheck);
        }

        public static bool IsNegative(double number)
        {
            return number < 0.0;
        }
    }
}
