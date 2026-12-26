using SteelsFab.CadCam.Shared.ShapeHelpers;
using System;
using System.Globalization;

namespace SteelsFab.CadCam.Shared.Core
{
    internal static partial class TypeExtensions
    {
        public static bool IsNull(this double value)
        {
            return double.IsPositiveInfinity(value);
        }

        public static bool EqualsInPrecision4Rounded(this double value, double rotation)
        {
            return Math.Round(value).AngleEqualsInPrecision4(Math.Round(rotation));
        }

        public static bool EqualsInPrecision4(this double value, double other)
        {
            return Math.Abs(value - other) <= 0.001;
        }

        public static bool EqualsInPrecision4(this UnitPoint firstUnitPoint, UnitPoint secondUnitPoint)
        {
            return PointHelper.Distance(firstUnitPoint, secondUnitPoint) <= 0.001;
        }

        public static bool EqualsInPrecision(this UnitPoint firstUnitPoint, UnitPoint secondUnitPoint, double tolerance)
        {
            return PointHelper.Distance(firstUnitPoint, secondUnitPoint) <= tolerance;
        }

        public static bool EqualsInPrecision(this double value, double other, double tolerance)
        {
            return Math.Abs(value - other) <= tolerance;
        }

        public static bool GreaterOrEqualsInPrecision(this double value, double num, double tolerance)
        {
            return value > num || value.EqualsInPrecision(num, tolerance);
        }

        public static bool LessOrEqualsInPrecision(this double value, double other, double tolerance)
        {
            return value < other || value.EqualsInPrecision(other, tolerance);
        }

        public static bool GreaterOrEqualsInPrecision4(this double value, double num)
        {
            return value > num || value.EqualsInPrecision4(num);
        }

        public static bool GreaterThanInP4(this double value, double other)
        {
            return Math.Round(value, 4) > Math.Round(other, 4);
        }

        public static bool LessThanInP4(this double value, double other)
        {
            return Math.Round(value, 4) < Math.Round(other, 4);
        }

        public static bool GreaterThanInPrecision(this double value, double other, int precision)
        {
            return Math.Round(value, precision) > Math.Round(other, precision);
        }

        public static bool LessThanInPrecision(this double value, double other, int precision)
        {
            return Math.Round(value, precision) < Math.Round(other, precision);
        }

        public static bool LessOrEqualsInPrecision4(this double value, double other)
        {
            return value < other || value.EqualsInPrecision4(other);
        }

        public static bool AbsoluteEqualsInPrecision(this double value, double other, double intersectionTestTolerance)
        {
            return Math.Abs(value - other) <= intersectionTestTolerance;
        }

        public static bool AngleEqualsInPrecision4(this double value, double other)
        {
            if (value.EqualsInPrecision4(other))
            {
                return true;
            }
            value %= 360.0;
            other %= 360.0;
            return value.EqualsInPrecision4(other) || (value.EqualsInPrecision4(360.0)
                ? 0.0.EqualsInPrecision4(other)
                : other.EqualsInPrecision4(360.0) && 0.0.EqualsInPrecision4(value));
        }

        public static double ConvertToDouble(this float value)
        {
            return ParseDouble(value.ToString(CultureInfo.CurrentCulture));
        }

        private static double ParseDouble(string text)
        {
            return double.TryParse(text, NumberStyles.Any, CultureInfo.GetCultureInfo("en-US"), out double result)
                ? result
                : Convert.ToDouble(text, CultureInfo.CurrentUICulture.NumberFormat);
        }

        public static double ConvertToDoubleSafe(this string? text)
        {
            return double.TryParse(text, NumberStyles.Any, CultureInfo.GetCultureInfo("en-US"), out double result)
                || double.TryParse(text, NumberStyles.Float | NumberStyles.AllowThousands, CultureInfo.CurrentUICulture.NumberFormat, out result)
                ? result
                : 0.0;
        }

        public static double ConvertToDoubleSafe(this object? value)
        {
            if (value == null)
            {
                return 0.0;
            }
            if (double.TryParse(Convert.ToString(value, CultureInfo.InvariantCulture), NumberStyles.Any, CultureInfo.InvariantCulture, out double result))
            {
                return result;
            }
            try
            {
                return Convert.ToDouble(value, CultureInfo.InvariantCulture);
            }
            catch (Exception exception) when (exception is FormatException or InvalidCastException or OverflowException)
            {
                return 0.0;
            }
        }

        public static float ConvertToSingleSafe(this object? value)
        {
            if (value == null)
            {
                return 0f;
            }
            if (float.TryParse(value.ToString(), NumberStyles.Any, CultureInfo.GetCultureInfo("en-US"), out float result))
            {
                return result;
            }
            try
            {
                return Convert.ToSingle(value, CultureInfo.CurrentUICulture.NumberFormat);
            }
            catch (Exception exception) when (exception is FormatException or InvalidCastException or OverflowException)
            {
                return 0f;
            }
        }

        public static int ConvertToInt32Safe(this string? text)
        {
            return int.TryParse(text, NumberStyles.Any, CultureInfo.GetCultureInfo("en-US"), out int result)
                || int.TryParse(text, NumberStyles.Integer, CultureInfo.CurrentUICulture.NumberFormat, out result)
                ? result
                : 0;
        }

        public static int ConvertToInt32Safe(this object? value)
        {
            if (value == null)
            {
                return 0;
            }
            if (int.TryParse(value.ToString(), NumberStyles.Any, CultureInfo.GetCultureInfo("en-US"), out int result))
            {
                return result;
            }
            try
            {
                return Convert.ToInt32(value, CultureInfo.CurrentUICulture.NumberFormat);
            }
            catch (Exception exception) when (exception is FormatException or InvalidCastException or OverflowException)
            {
                return 0;
            }
        }

        public static short ConvertToInt16Safe(this object? value)
        {
            if (value == null)
            {
                return 0;
            }
            if (short.TryParse(value.ToString(), NumberStyles.Any, CultureInfo.GetCultureInfo("en-US"), out short result))
            {
                return result;
            }
            try
            {
                return Convert.ToInt16(value, CultureInfo.CurrentUICulture.NumberFormat);
            }
            catch (Exception exception) when (exception is FormatException or InvalidCastException or OverflowException)
            {
                return 0;
            }
        }

        public static double RoundToSystemPrecision(this double value)
        {
            return Math.Round(value, 6);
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

        public static double Round(this double double1, int num)
        {
            return Math.Round(double1, num);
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

        public static string DecimalPlaceNoRounding(this double double1)
        {
            return $"{double1:0.#####}";
        }
    }
}
