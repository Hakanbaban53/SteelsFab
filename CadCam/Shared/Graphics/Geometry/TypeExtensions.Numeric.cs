using System;
using System.Globalization;
using SteelsCAM.CadCam.ShapeHelpers;

namespace SteelsCAM.CadCam
{
    public static partial class TypeExtensions
    {
        public static bool IsNull(this double double1)
        {
            return double.IsPositiveInfinity(double1);
        }

        public static double Null(this double double1)
        {
            return double.PositiveInfinity;
        }

        public static bool EqualsInPrecision4Rounded(this double double1, double double2)
        {
            return Math.Round(double1).AngleEqualsInPrecision4(Math.Round(double2));
        }

        public static bool EqualsInPrecision4(this double double1, double double2)
        {
            return Math.Abs(double1 - double2) <= 0.001;
        }

        public static bool EqualsInPrecision4(this UnitPoint unitPoint0, UnitPoint unitPoint1)
        {
            return PointHelper.Distance(unitPoint0, unitPoint1) <= 0.001;
        }

        public static bool EqualsInPrecision(this UnitPoint unitPoint0, UnitPoint unitPoint1, double double1)
        {
            return PointHelper.Distance(unitPoint0, unitPoint1) <= double1;
        }

        public static bool EqualsInPrecision(this double double1, double double2, double double3)
        {
            return Math.Abs(double1 - double2) <= double3;
        }

        public static bool GreaterOrEqualsInPrecision(this double double1, double double2, double double3)
        {
            return double1 > double2 || double1.EqualsInPrecision(double2, double3);
        }

        public static bool LessOrEqualsInPrecision(this double double1, double double2, double double3)
        {
            return double1 < double2 || double1.EqualsInPrecision(double2, double3);
        }

        public static bool GreaterOrEqualsInPrecision4(this double double1, double double2)
        {
            return double1 > double2 || double1.EqualsInPrecision4(double2);
        }

        public static bool GreaterThanInP4(this double double1, double double2)
        {
            return Math.Round(double1, 4) > Math.Round(double2, 4);
        }

        public static bool LessThanInP4(this double double1, double double2)
        {
            return Math.Round(double1, 4) < Math.Round(double2, 4);
        }

        public static bool GreaterThanInPrecision(this double double1, double double2, int int0)
        {
            return Math.Round(double1, int0) > Math.Round(double2, int0);
        }

        public static bool LessThanInPrecision(this double double1, double double2, int int0)
        {
            return Math.Round(double1, int0) < Math.Round(double2, int0);
        }

        public static bool LessOrEqualsInPrecision4(this double double1, double double2)
        {
            return double1 < double2 || double1.EqualsInPrecision4(double2);
        }

        public static bool AbsoluteEqualsInPrecision(this double double1, double double2, double double3)
        {
            return Math.Abs(double1 - double2) <= double3;
        }

        public static bool AngleEqualsInPrecision4(this double double1, double double2)
        {
            if (double1.EqualsInPrecision4(double2))
            {
                return true;
            }
            double1 %= 360.0;
            double2 %= 360.0;
            return double1.EqualsInPrecision4(double2) || (double1.EqualsInPrecision4(360.0)
                ? 0.0.EqualsInPrecision4(double2)
                : double2.EqualsInPrecision4(360.0) && 0.0.EqualsInPrecision4(double1));
        }

        public static double ConvertToDouble(this float float0)
        {
            return Smethod0(float0.ToString(CultureInfo.CurrentCulture));
        }

        private static double Smethod0(string string_0)
        {
            return double.TryParse(string_0, NumberStyles.Any, CultureInfo.GetCultureInfo("en-US"), out double result)
                ? result
                : Convert.ToDouble(string_0, CultureInfo.CurrentUICulture.NumberFormat);
        }

        public static double ConvertToDoubleSafe(this string? string0)
        {
            return double.TryParse(string0, NumberStyles.Any, CultureInfo.GetCultureInfo("en-US"), out double result)
                || double.TryParse(string0, NumberStyles.Float | NumberStyles.AllowThousands, CultureInfo.CurrentUICulture.NumberFormat, out result)
                ? result
                : 0.0;
        }

        public static double ConvertToDoubleSafe(this object? object0)
        {
            if (object0 == null)
            {
                return 0.0;
            }
            if (double.TryParse(Convert.ToString(object0, CultureInfo.InvariantCulture), NumberStyles.Any, CultureInfo.InvariantCulture, out double result))
            {
                return result;
            }
            try
            {
                return Convert.ToDouble(object0, CultureInfo.InvariantCulture);
            }
            catch (Exception exception) when (exception is FormatException or InvalidCastException or OverflowException)
            {
                return 0.0;
            }
        }

        public static float ConvertToSingleSafe(this object? object0)
        {
            if (object0 == null)
            {
                return 0f;
            }
            if (float.TryParse(object0.ToString(), NumberStyles.Any, CultureInfo.GetCultureInfo("en-US"), out float result))
            {
                return result;
            }
            try
            {
                return Convert.ToSingle(object0, CultureInfo.CurrentUICulture.NumberFormat);
            }
            catch (Exception exception) when (exception is FormatException or InvalidCastException or OverflowException)
            {
                return 0f;
            }
        }

        public static int ConvertToInt32Safe(this string? string0)
        {
            return int.TryParse(string0, NumberStyles.Any, CultureInfo.GetCultureInfo("en-US"), out int result)
                || int.TryParse(string0, NumberStyles.Integer, CultureInfo.CurrentUICulture.NumberFormat, out result)
                ? result
                : 0;
        }

        public static int ConvertToInt32Safe(this object? object0)
        {
            if (object0 == null)
            {
                return 0;
            }
            if (int.TryParse(object0.ToString(), NumberStyles.Any, CultureInfo.GetCultureInfo("en-US"), out int result))
            {
                return result;
            }
            try
            {
                return Convert.ToInt32(object0, CultureInfo.CurrentUICulture.NumberFormat);
            }
            catch (Exception exception) when (exception is FormatException or InvalidCastException or OverflowException)
            {
                return 0;
            }
        }

        public static short ConvertToInt16Safe(this object? object0)
        {
            if (object0 == null)
            {
                return 0;
            }
            if (short.TryParse(object0.ToString(), NumberStyles.Any, CultureInfo.GetCultureInfo("en-US"), out short result))
            {
                return result;
            }
            try
            {
                return Convert.ToInt16(object0, CultureInfo.CurrentUICulture.NumberFormat);
            }
            catch (Exception exception) when (exception is FormatException or InvalidCastException or OverflowException)
            {
                return 0;
            }
        }

        public static double RoundToSystemPrecision(this double double1)
        {
            return Math.Round(double1, 6);
        }

        public static double RoundToSmallPrecision(this double double1)
        {
            return Math.Round(double1, 4);
        }

        public static double RoundToThreePrecision(this double double1)
        {
            return Math.Round(double1, 3);
        }

        public static double RoundUsingMidpointRounding(this double double1, MidpointRounding midpointRounding0)
        {
            return Math.Round(double1, midpointRounding0);
        }

        public static double Round(this double double1)
        {
            return Math.Round(double1);
        }

        public static double Round(this double double1, int int0)
        {
            return Math.Round(double1, int0);
        }

        public static bool GreaterThanInPrecision(this float float0, float float1, float float2)
        {
            float num = Math.Abs(float0);
            return float0 - float1 > ((num < float1) ? float1 : num) * float2;
        }

        public static bool LessThanInPrecision(this float float0, float float1, float float2)
        {
            float num = Math.Abs(float0);
            return float1 - float0 > ((num < float1) ? float1 : num) * float2;
        }

        public static string DecimalPlaceNoRounding(this double double1, int int0)
        {
            return $"{double1:0.#####}";
        }
    }
}
