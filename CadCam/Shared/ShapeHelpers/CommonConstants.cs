using SteelsFab.CadCam.CAM.Parts;
using SteelsFab.CadCam.Shared.Core;
using System.Collections.Generic;

namespace SteelsFab.CadCam.Shared.ShapeHelpers
{
    internal static class CommonConstants
    {
        public static class FileExtension
        {
            public const string GCODE = ".CAM";

            public const string XyGCode = ".gcode";

            public const string CAM = ".CCM";

            public const string NC = ".NC";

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

        public static class MachineTypes
        {
            public const string Oxygen = "OXYGEN";

            public static bool IsLaserMachine(string? machineType)
            {
                return !string.IsNullOrEmpty(machineType) && machineType.ToUpperInvariant() switch
                {
                    "FIB210" or "FIB3000" => true,
                    _ => false,
                };
            }
        }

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

        // Coordinates and angles saved with three decimals leave gaps of a few thousandths of a millimetre.
        public const double RoundingGapMillimetres = 0.005;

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

        public static void SetMMScan(CommonEnums.EMeasurementUnit measurementUnit)
        {
            MMScan = (measurementUnit == CommonEnums.EMeasurementUnit.MM) ? 1.0 : 0.03937;
        }

        public static void Initialize()
        {
            IsRulerVisibleOnStartup = Configuration.GetConfiguration().IsRulerVisible;
        }

        public static void Update(CommonEnums.EMeasurementUnit measurementUnit)
        {
            if (measurementUnit == CommonEnums.EMeasurementUnit.INCH)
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
