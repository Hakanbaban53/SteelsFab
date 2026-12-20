using System;
using System.Globalization;
using SteelsCAM.CadCam.ShapeHelpers;

namespace SteelsCAM.CadCam
{
    public static partial class TypeExtensions
    {
        public static bool IsNull(this double double_1)
        {
            return double.IsPositiveInfinity(double_1);
        }

        public static double Null(this double double_1)
        {
            return double.PositiveInfinity;
        }

        public static bool EqualsInPrecision4Rounded(this double double_1, double double_2)
        {
            return Math.Round(double_1).AngleEqualsInPrecision4(Math.Round(double_2));
        }

        public static bool EqualsInPrecision4(this double double_1, double double_2)
        {
            return Math.Abs(double_1 - double_2) <= 0.001;
        }

        public static bool EqualsInPrecision4(this UnitPoint unitPoint_0, UnitPoint unitPoint_1)
        {
            return PointHelper.Distance(unitPoint_0, unitPoint_1) <= 0.001;
        }

        public static bool EqualsInPrecision(this UnitPoint unitPoint_0, UnitPoint unitPoint_1, double double_1)
        {
            return PointHelper.Distance(unitPoint_0, unitPoint_1) <= double_1;
        }

        public static bool EqualsInPrecision(this double double_1, double double_2, double double_3)
        {
            return Math.Abs(double_1 - double_2) <= double_3;
        }

        public static bool GreaterOrEqualsInPrecision(this double double_1, double double_2, double double_3)
        {
            if (!(double_1 > double_2))
            {
                return double_1.EqualsInPrecision(double_2, double_3);
            }
            return true;
        }

        public static bool LessOrEqualsInPrecision(this double double_1, double double_2, double double_3)
        {
            if (!(double_1 < double_2))
            {
                return double_1.EqualsInPrecision(double_2, double_3);
            }
            return true;
        }

        public static bool GreaterOrEqualsInPrecision4(this double double_1, double double_2)
        {
            if (!(double_1 > double_2))
            {
                return double_1.EqualsInPrecision4(double_2);
            }
            return true;
        }

        public static bool GreaterThanInP4(this double double_1, double double_2)
        {
            return Math.Round(double_1, 4) > Math.Round(double_2, 4);
        }

        public static bool LessThanInP4(this double double_1, double double_2)
        {
            return Math.Round(double_1, 4) < Math.Round(double_2, 4);
        }

        public static bool GreaterThanInPrecision(this double double_1, double double_2, int int_0)
        {
            return Math.Round(double_1, int_0) > Math.Round(double_2, int_0);
        }

        public static bool LessThanInPrecision(this double double_1, double double_2, int int_0)
        {
            return Math.Round(double_1, int_0) < Math.Round(double_2, int_0);
        }

        public static bool LessOrEqualsInPrecision4(this double double_1, double double_2)
        {
            if (!(double_1 < double_2))
            {
                return double_1.EqualsInPrecision4(double_2);
            }
            return true;
        }

        public static bool AbsoluteEqualsInPrecision(this double double_1, double double_2, double double_3)
        {
            return Math.Abs(double_1 - double_2) <= double_3;
        }

        public static bool AngleEqualsInPrecision4(this double double_1, double double_2)
        {
            if (double_1.EqualsInPrecision4(double_2))
            {
                return true;
            }
            double_1 %= 360.0;
            double_2 %= 360.0;
            if (double_1.EqualsInPrecision4(double_2))
            {
                return true;
            }
            if (double_1.EqualsInPrecision4(360.0))
            {
                return 0.0.EqualsInPrecision4(double_2);
            }
            if (double_2.EqualsInPrecision4(360.0))
            {
                return 0.0.EqualsInPrecision4(double_1);
            }
            return false;
        }

        public static double ConvertToDouble(this float float_0)
        {
            return smethod_0(float_0.ToString());
        }

        private static double smethod_0(string string_0)
        {
            if (double.TryParse(string_0, NumberStyles.Any, CultureInfo.GetCultureInfo("en-US"), out double result))
            {
                return result;
            }
            return Convert.ToDouble(string_0, CultureInfo.CurrentUICulture);
        }

        public static double ConvertToDoubleSafe(this string string_0)
        {
            if (double.TryParse(string_0, NumberStyles.Any, CultureInfo.GetCultureInfo("en-US"), out double result))
            {
                return result;
            }
            try
            {
                return Convert.ToDouble(string_0, CultureInfo.CurrentUICulture);
            }
            catch (Exception)
            {
                return 0.0;
            }
        }

        public static double ConvertToDoubleSafe(this object object_0)
        {
            if (object_0 == null)
            {
                return 0.0;
            }
            if (double.TryParse(Convert.ToString(object_0, CultureInfo.InvariantCulture), NumberStyles.Any, CultureInfo.InvariantCulture, out double result))
            {
                return result;
            }
            try
            {
                return Convert.ToDouble(object_0, CultureInfo.InvariantCulture);
            }
            catch (Exception)
            {
                return 0.0;
            }
        }

        public static float ConvertToSingleSafe(this object object_0)
        {
            if (object_0 == null)
            {
                return 0f;
            }
            if (float.TryParse(object_0.ToString(), NumberStyles.Any, CultureInfo.GetCultureInfo("en-US"), out float result))
            {
                return result;
            }
            try
            {
                return Convert.ToSingle(object_0, CultureInfo.CurrentUICulture);
            }
            catch (Exception)
            {
                return 0f;
            }
        }

        public static int ConvertToInt32Safe(this string string_0)
        {
            if (int.TryParse(string_0, NumberStyles.Any, CultureInfo.GetCultureInfo("en-US"), out int result))
            {
                return result;
            }
            try
            {
                return Convert.ToInt32(string_0, CultureInfo.CurrentUICulture);
            }
            catch (Exception)
            {
                return 0;
            }
        }

        public static int ConvertToInt32Safe(this object object_0)
        {
            if (object_0 == null)
            {
                return 0;
            }
            if (int.TryParse(object_0.ToString(), NumberStyles.Any, CultureInfo.GetCultureInfo("en-US"), out int result))
            {
                return result;
            }
            try
            {
                return Convert.ToInt32(object_0, CultureInfo.CurrentUICulture);
            }
            catch (Exception)
            {
                return 0;
            }
        }

        public static short ConvertToInt16Safe(this object object_0)
        {
            if (object_0 == null)
            {
                return 0;
            }
            if (short.TryParse(object_0.ToString(), NumberStyles.Any, CultureInfo.GetCultureInfo("en-US"), out short result))
            {
                return result;
            }
            try
            {
                return Convert.ToInt16(object_0, CultureInfo.CurrentUICulture);
            }
            catch (Exception)
            {
                return 0;
            }
        }

        public static double RoundToSystemPrecision(this double double_1)
        {
            return Math.Round(double_1, 6);
        }

        public static double RoundToSmallPrecision(this double double_1)
        {
            return Math.Round(double_1, 4);
        }

        public static double RoundToThreePrecision(this double double_1)
        {
            return Math.Round(double_1, 3);
        }

        public static double RoundUsingMidpointRounding(this double double_1, MidpointRounding midpointRounding_0)
        {
            return Math.Round(double_1, midpointRounding_0);
        }

        public static double Round(this double double_1)
        {
            return Math.Round(double_1);
        }

        public static double Round(this double double_1, int int_0)
        {
            return Math.Round(double_1, int_0);
        }

        public static bool GreaterThanInPrecision(this float float_0, float float_1, float float_2)
        {
            float num = Math.Abs(float_0);
            return float_0 - float_1 > ((num < float_1) ? float_1 : num) * float_2;
        }

        public static bool LessThanInPrecision(this float float_0, float float_1, float float_2)
        {
            float num = Math.Abs(float_0);
            return float_1 - float_0 > ((num < float_1) ? float_1 : num) * float_2;
        }

        public static string DecimalPlaceNoRounding(this double double_1, int int_0)
        {
            return $"{double_1:0.#####}";
        }
    }
}
