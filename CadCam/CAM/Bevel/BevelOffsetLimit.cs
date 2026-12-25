using SteelsFab.CadCam.Shared.ShapeHelpers;
using System;
using System.Globalization;
using SteelsFab.CadCam.Shared.Commands;

namespace SteelsFab.CadCam.CAM.Bevel
{
    /// <summary>
    /// The intersection tests treat outlines closer than <see cref="CommonConstants.LineIntersectionTestTolerance"/>
    /// as touching, so a bevel whose horizontal offset is smaller than that cannot be validated.
    /// </summary>
    internal static class BevelOffsetLimit
    {
        /// <summary>
        /// Returns the user message when the horizontal offset (height × tan(angle)) of the given bevel side is
        /// positive but below the smallest offset the toolpath checks can resolve; otherwise null.
        /// </summary>
        public static string? GetTooSmallOffsetMessage(BevelCuttingType side, double height, double angleDegrees)
        {
            double offset = height * Math.Tan(ConversionHelper.DegressToRadians(angleDegrees));
            double minimum = CommonConstants.LineIntersectionTestTolerance;
            if (!(offset > 0.0) || offset >= minimum)
            {
                return null;
            }

            string key = side == BevelCuttingType.Bottom ? "BOTTOM_BEVEL_OFFSET_TOO_SMALL" : "TOP_BEVEL_OFFSET_TOO_SMALL";
            return string.Format(CultureInfo.CurrentCulture, CommonFunction.GetUIMessage(key), minimum.ToString("0.######", CultureInfo.CurrentCulture));
        }
    }
}
