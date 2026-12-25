using SteelsFab.CadCam.CAM.Parts;
using SteelsFab.CadCam.Shared.Core;
using System.Collections.Generic;

namespace SteelsFab.CadCam.Shared.ShapeHelpers
{
    internal static class CommonConstants
    {
        public static class NestedJobSubDirectories
        {
            public const string PDF = "PDF";

            public const string DXF = "DXF";

            public const string MPG = "MPG";
        }

        public static class FileExtension
        {
            public const string DXF = ".DXF";

            public const string ESSI = ".MPG";

            public const string PDF = ".PDF";

            public const string GCODE = ".CAM";

            public const string XyGCode = ".gcode";

            public const string CAM = ".CCM";

            public const string EXCEL = ".XLSX";

            public const string CCA = ".CCA";

            public const string NEST = ".NEST";

            public const string SSH = ".SSH";

            public const string PART = ".PART";

            public const string PIPE = ".PIPE";

            public const string NC = ".NC";

            public const string LXD = ".LXD";

            public static IReadOnlyList<string> GetAllExtensions()
            {
                List<string> list =
                [
                    ".DXF",
                    ".MPG",
                    ".PDF",
                    ".CAM",
                    XyGCode,
                    ".CCM",
                    ".XLSX",
                    ".CCA",
                    ".NEST",
                    ".jpg",
                    ".gif",
                    ".png",
                    ".bmp",
                    ".PIPE",
                    ".NC",
                    ".LXD",
                ];
                return list;
            }
        }

        public class DevelopementFlags
        {
        }

        public static class MachineTypes
        {
            public const string Plasma = "PLASMA";

            public const string Grating = "GRATING";

            public const string Oxygen = "OXYGEN";

            public const string FIB210 = "FIB210";

            public const string FIB3000 = "FIB3000";

            public static bool IsLaserMachine(string? string0)
            {
                return !string.IsNullOrEmpty(string0) && string0.ToUpperInvariant() switch
                {
                    "FIB210" or "FIB3000" => true,
                    _ => false,
                };
            }
        }

        public const string G21 = "G21";

        public const string G90 = "G90";

        public const string G41 = "G41";

        public const string M03 = "M03";

        public const string M05 = "M05";

        public const string M07 = "M07";

        public const string M08 = "M08";

        public const string M09 = "M09";

        public const string M10 = "M10";

        public const string G03 = "G03";

        public const string G00 = "G00";

        public const string G01 = "G01";

        public const string G02 = "G02";

        public const int PolygonSides = 6;

        public const string MarkGroupId = "MarkGroupId";

        public const string MILDSTEEL = "MILDSTEEL";

        public const string STAINLESS = "STAINLESSSTEEL";

        public const string ALUMINUM = "ALUMINUM";

        public static bool IsRulerVisibleOnStartup { get; private set; } = Configuration.GetConfiguration().IsRulerVisible;

        public static CommonEnums.EMeasurementUnit CurrentMeasurementUnit { get; internal set; } = CommonEnums.EMeasurementUnit.MM;

        public static double MMScan { get; internal set; } = 1.0;

        public const int DefaultCommonCutGroupId = CAMShapeTool.DefaultCommonCutGroupId;

        public static double InsideTestDistance { get; internal set; } = DefaultInsideTestDistance();

        public static double InsideTestDistancePointFive { get; internal set; } = DefaultInsideTestDistancePointFive();

        public static readonly double MaximumSheetLength = GetMaximumSheetLength();

        public static readonly double MaximumSheetHeight = GetMaximumSheetHeight();

        public static readonly double DefaultSheetLength = (Configuration.GetConfiguration().MeasurementUnit == CommonEnums.EMeasurementUnit.MM) ? 3000.0 : 118.11000000000001;

        public static readonly double DefaultSheetHeight = (Configuration.GetConfiguration().MeasurementUnit == CommonEnums.EMeasurementUnit.MM) ? 1500.0 : 59.05500000000001;

        public static double ArrangeTolerance { get; internal set; } = 0.5;

        public static double MeetTolerance { get; internal set; } = 0.1;

        public static double PointTolerance { get; internal set; }

        public static double ResolveTolerance { get; internal set; }

        public static double CheckCloseShapeTolerance { get; internal set; } = 0.5;

        public static double CamCorrectCountourTolerance { get; internal set; } = 0.1;

        public const double ConnectionTolerance = 0.0001;

        public static double EssiPrecision { get; internal set; } = 0.015 * MMScan;

        public const double EssiPrecisionMM = 0.01;

        public const double EssiPrecisionInch = 0.001;

        public const double ExtensionObjectHitwidth = 5.0;

        public static double IntersectionTestTolerance { get; internal set; } = 0.01;

        public static float LineIntersectionTestTolerance { get; internal set; } = 0.1f;

        public static float LineIntersectionTolerance { get; internal set; } = 0.001f;

        public static float CloseShapeLineIntersectionTestTolerance { get; internal set; } = 0.01f;

        public static double DigitOneTolerance { get; internal set; } = 1.0;

        public const string GuideObject = "ReferenceObject";

        public const string ReferenceLineId = "RefLine1";

        public static readonly double IntersectionRemovalVerticalDistance = (Configuration.GetConfiguration().MeasurementUnit == CommonEnums.EMeasurementUnit.MM) ? 0.03 : 0.0394;

        private static double DefaultInsideTestDistance()
        {
            return Configuration.GetConfiguration().MeasurementUnit != CommonEnums.EMeasurementUnit.MM ? 0.03937 : 0.1;
        }

        private static double DefaultInsideTestDistancePointFive()
        {
            return Configuration.GetConfiguration().MeasurementUnit != CommonEnums.EMeasurementUnit.MM ? 0.019685 : 0.5;
        }

        public static double GetMaximumSheetLength()
        {
            return Configuration.GetConfiguration().MeasurementUnit != CommonEnums.EMeasurementUnit.MM ? 984.25 : 25000.0;
        }

        public static double GetMaximumSheetHeight()
        {
            return Configuration.GetConfiguration().MeasurementUnit != CommonEnums.EMeasurementUnit.MM ? 984.25 : 25000.0;
        }

        public static void SetMMScan(CommonEnums.EMeasurementUnit eMeasurementUnit0)
        {
            MMScan = (eMeasurementUnit0 == CommonEnums.EMeasurementUnit.MM) ? 1.0 : 0.03937;
        }

        public static void Initialize()
        {
            IsRulerVisibleOnStartup = Configuration.GetConfiguration().IsRulerVisible;
        }

        public static void Update(CommonEnums.EMeasurementUnit eMeasurementUnit0)
        {
            if (eMeasurementUnit0 == CommonEnums.EMeasurementUnit.INCH)
            {
                UseInchTolerances();
            }
            else
            {
                UseMillimeterTolerances();
            }
        }

        private static void UseInchTolerances()
        {
            CurrentMeasurementUnit = CommonEnums.EMeasurementUnit.INCH;
            MMScan = 0.03937;
            InsideTestDistance = 0.03937;
            InsideTestDistancePointFive = 0.019685;
            MeetTolerance = 0.003937;
            PointTolerance = 0.0;
            ResolveTolerance = 0.0;
            ArrangeTolerance = 0.019685;
            CheckCloseShapeTolerance = 0.019685;
            CamCorrectCountourTolerance = 0.003937;
            EssiPrecision = EssiPrecisionInch;
            IntersectionTestTolerance = 0.0003937;
            LineIntersectionTestTolerance = 0.003937f;
            LineIntersectionTolerance = 0.00003937f;
            CloseShapeLineIntersectionTestTolerance = 0.0003937f;
            DigitOneTolerance = 0.03937;
        }

        private static void UseMillimeterTolerances()
        {
            CurrentMeasurementUnit = CommonEnums.EMeasurementUnit.MM;
            MMScan = 1.0;
            InsideTestDistance = 0.1;
            InsideTestDistancePointFive = 0.5;
            MeetTolerance = 0.1;
            PointTolerance = 0.0;
            ResolveTolerance = 0.0;
            ArrangeTolerance = 0.5;
            CheckCloseShapeTolerance = 0.5;
            CamCorrectCountourTolerance = 0.1;
            EssiPrecision = EssiPrecisionMM;
            IntersectionTestTolerance = 0.01;
            LineIntersectionTestTolerance = 0.1f;
            LineIntersectionTolerance = 0.001f;
            CloseShapeLineIntersectionTestTolerance = 0.01f;
            DigitOneTolerance = 1.0;
        }
    }
}
