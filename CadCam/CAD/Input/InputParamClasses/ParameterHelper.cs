namespace SteelsCAM.CadCam.DrawingHelperForms.InputParamClasses
{
    public class ParameterHelper
    {
        public static bool IsValidStartEndPoint(double xs, double ys, double xe, double ye)
        {
            if (IsValidStartPoint(xs, ys))
            {
                return IsValidEndPoint(xe, ye);
            }
            return false;
        }

        public static bool IsValidStartPoint(double xs, double ys)
        {
            if (IsValidValue(xs))
            {
                return IsValidValue(ys);
            }
            return false;
        }

        public static bool IsValidUnitPoint(UnitPoint up)
        {
            if (IsValidValue(up.X) && IsValidValue(up.Y))
            {
                return !up.IsNullOrEmpty();
            }
            return false;
        }

        public static bool IsValidEndPoint(double xe, double ye)
        {
            if (IsValidValue(xe))
            {
                return IsValidValue(ye);
            }
            return false;
        }

        public static bool IsValidValue(double valueTocheck)
        {
            if (!double.IsNaN(valueTocheck))
            {
                return !double.IsInfinity(valueTocheck);
            }
            return false;
        }

        public static bool IsNegative(double number)
        {
            return number < 0.0;
        }
    }
}
