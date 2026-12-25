using SteelsFab.CadCam.CAM.Bevel;
using SteelsFab.CadCam.CAM.ImportExport;
using SteelsFab.CadCam.Shared.Core;
using System;
using System.Globalization;
using SteelsFab.CadCam.CAM.Lead;

namespace SteelsFab.CadCam.CAM.Toolpaths
{
    internal static class EssiHelper
    {
        private const string StationaryMove = "+0+0";

        internal static string FormatAngles(double azimuth, double tilt)
        {
            return "#" + ESSIImportExport.GetFormattedStringV1(azimuth, tilt, string.Empty);
        }

        internal static string FormatBevel(IBevel? bevel, double azimuth, BevelCuttingType cut,
            string fallback, bool limitTilt = false)
        {
            if (bevel == null || cut == BevelCuttingType.Side)
            {
                return fallback;
            }

            double tilt = GetTilt(bevel, cut, limitTilt);
            return tilt == 0 ? fallback : FormatAngles(azimuth, tilt);
        }

        internal static string FormatStationaryBevel(IBevel? bevel, double azimuth, BevelCuttingType cut,
            string fallback, bool limitTilt = false)
        {
            return bevel == null || cut == BevelCuttingType.Side
                ? string.Empty : WithStationaryMove(FormatBevel(bevel, azimuth, cut, fallback, limitTilt));
        }

        internal static string FormatTransition(IBevel? bevel, double azimuth, string fallback, bool limitTilt = false)
        {
            return bevel == null ? fallback : IsLevel(bevel) ? FormatLevelTransition(azimuth)
                : FormatBevel(bevel, azimuth, LeadPoint.GetTransitType(bevel), fallback, limitTilt);
        }

        internal static string FormatStationaryTransition(IBevel? bevel, double azimuth, string fallback,
            bool includeZeroTilt, bool limitTilt = false)
        {
            if (bevel == null)
            {
                return string.Empty;
            }
            if (IsLevel(bevel))
            {
                return StationaryMove + FormatLevelTransition(azimuth);
            }

            BevelCuttingType cut = LeadPoint.GetTransitType(bevel);
            return cut == BevelCuttingType.Side ? StationaryMove + fallback : includeZeroTilt
                ? StationaryMove + FormatAngles(azimuth, GetTilt(bevel, cut, limitTilt))
                : WithStationaryMove(FormatBevel(bevel, azimuth, cut, fallback, limitTilt));
        }

        internal static string WithStationaryMove(string suffix)
        {
            return suffix.Length == 0 ? string.Empty : StationaryMove + suffix;
        }

        internal static double GetTilt(IBevel bevel, BevelCuttingType cut, bool limitTilt)
        {
            double tilt = cut == BevelCuttingType.Top ? bevel.TopAngle : bevel.BottomAngle;
            return limitTilt ? BevelDAngleRange.ValidateDAngle(tilt) : tilt;
        }

        internal static IBevel RequireBevel(IDrawObject? edge)
        {
            return edge?.ShapeParam.Bevel ?? throw new InvalidOperationException();
        }

        internal static CommonEnums.EArc3PDirection GetLeadArcDirection(IDrawObject? edge)
        {
            return edge?.ShapeParam is ArcParameter arc ? arc.Direction : throw new InvalidOperationException();
        }

        private static bool IsLevel(IBevel bevel)
        {
            return bevel is { TopAngle: 0, TopHeight: 0, BottomAngle: 0, BottomHeight: 0 };
        }

        private static string FormatLevelTransition(double azimuth)
        {
            // Level transitions historically use a literal plus before the azimuth.
            return "#+" + azimuth.ToString(CultureInfo.CurrentCulture) + "+0";
        }
    }
}
