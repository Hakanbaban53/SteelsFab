using SteelsFab.CadCam.CAM.Connections;
using SteelsFab.CadCam.Shared.Controls.RulerControl;
using SteelsFab.CadCam.Shared.Core;
using System;
using SkiaSharp;

namespace SteelsFab.CadCam.Shared.ShapeHelpers
{
    internal static class CommonDimensionHelper
    {
        private const double value = 2.5;

        public const double ArrowAngle = 30.0;

        private const double textOffsetUnits = 10.0;

        private const double gapUnits = 10.0;

        private const double extensionUnits = 5.0;

        public static bool GetMousePointDirection(LineTool line, UnitPoint unitPoint)
        {
            ArgumentNullException.ThrowIfNull(line);
            double degree = (line.LineParam.Angle > 90.0) ? (0.0 - (line.LineParam.Angle - 90.0)) : (90.0 - line.LineParam.Angle);
            UnitPoint startPoint = line.LineParam.StartPoint;
            line.RotateShape(degree, startPoint);
            unitPoint = PointHelper.GetRotatedPoint(unitPoint, startPoint, degree);
            return unitPoint.XWhole > startPoint.XWhole;
        }

        public static UnitPoint GetDimensionLineEP(UnitPoint firstUnitPoint, UnitPoint secondUnitPoint, double num, double offsetBy, CommonEnums.DimensionType dimensionType0)
        {
            UnitPoint result = UnitPoint.Null;
            switch (dimensionType0)
            {
                case CommonEnums.DimensionType.Horizontal:
                    result = new UnitPoint(firstUnitPoint.X, secondUnitPoint.Y);
                    break;
                case CommonEnums.DimensionType.Vertical:
                    result = new UnitPoint(secondUnitPoint.X, firstUnitPoint.Y);
                    break;
                case CommonEnums.DimensionType.Align:
                    result = HitUtil.LineEndpoint(firstUnitPoint, num, offsetBy, isRounded: false);
                    break;
                case CommonEnums.DimensionType.Diagonal:
                case CommonEnums.DimensionType.Angular:
                case CommonEnums.DimensionType.Diameter:
                case CommonEnums.DimensionType.Radius:
                default:
                    break;
            }
            return result;
        }

        public static string GetDimensionValue(UnitPoint firstUnitPoint, UnitPoint secondUnitPoint, CommonEnums.DimensionType dimensionType0)
        {
            double num = 0.0;
            switch (dimensionType0)
            {
                case CommonEnums.DimensionType.Horizontal:
                    num = Math.Round(Math.Abs(firstUnitPoint.XWhole - secondUnitPoint.XWhole), 4);
                    break;
                case CommonEnums.DimensionType.Vertical:
                    num = Math.Round(Math.Abs(firstUnitPoint.YWhole - secondUnitPoint.YWhole), 4);
                    break;
                case CommonEnums.DimensionType.Align:
                    num = Math.Round(Math.Abs(PointHelper.Distance(firstUnitPoint, secondUnitPoint)), 4);
                    break;
                case CommonEnums.DimensionType.Diagonal:
                case CommonEnums.DimensionType.Angular:
                case CommonEnums.DimensionType.Diameter:
                case CommonEnums.DimensionType.Radius:
                default:
                    break;
            }
            return num.ToString(System.Globalization.CultureInfo.CurrentCulture);
        }

        internal static Avalonia.Size GetTextSize(string text, double height)
        {
            using SKPath outline = TextHelper.GetOutline(text, CadFont.DefaultFamily, DipHelper.PtToDip(1.0), CadFontStyle.Regular);
            SKRect bounds = outline.TightBounds;
            return bounds.Height <= 0 || !double.IsFinite(height) || height <= 0
                ? default
                : new Avalonia.Size(bounds.Width * (height / bounds.Height), height);
        }

        public static TextParameter GetTextParameter(UnitPoint StartPoint, string Text, double FontSize)
        {
            TextParameter textParameter = new(StartPoint, Text)
            {
                FillText = true,
                FontSize = FontSize,
                TextWidth = 0.0
            };
            return textParameter;
        }

        public static LineTool GetArrowLine(UnitPoint unitPoint, double angle, double arrowAngle, double num)
        {
            UnitPoint p = HitUtil.LineEndpoint(unitPoint, ConversionHelper.DegressToRadians(angle + arrowAngle), num, isRounded: false);
            LineParameter lineParameter = new(unitPoint, p);
            return LineTool.GetLine(lineParameter);
        }

        public static LineTool GetDimensionLine(UnitPoint firstUnitPoint, UnitPoint secondUnitPoint, double num, double offsetBy, CommonEnums.DimensionType dimensionType0)
        {
            UnitPoint dimensionLineEP = GetDimensionLineEP(firstUnitPoint, secondUnitPoint, num, offsetBy, dimensionType0);
            LineParameter lineParameter = new(firstUnitPoint, dimensionLineEP);
            return LineTool.GetLine(lineParameter);
        }

        public static ConnectingLineDetails GetConnectingLine(UnitPoint firstUnitPoint, UnitPoint secondUnitPoint)
        {
            LineTool line = LineTool.GetLine(new LineParameter(firstUnitPoint, secondUnitPoint));
            return new ConnectingLineDetails { Line = line, MidPoint = line.GetCenterPoint() };
        }

        public static LineTool GetBrokenConnectingLine(UnitPoint firstUnitPoint, UnitPoint secondUnitPoint, double offsetBy)
        {
            double num = LineHelper.LineAngle(firstUnitPoint, secondUnitPoint);
            UnitPoint p = HitUtil.LineEndpoint(firstUnitPoint, ConversionHelper.DegressToRadians(num), offsetBy, isRounded: false);
            return LineTool.GetLine(new LineParameter(secondUnitPoint, p));
        }

        public static void DecideLineStartPointEndPoint(ref UnitPoint firstUnitPoint, ref UnitPoint secondUnitPoint)
        {
            if (firstUnitPoint.YWhole > secondUnitPoint.YWhole)
            {
                (secondUnitPoint, firstUnitPoint) = (firstUnitPoint, secondUnitPoint);
            }
        }

        public static double GetDimensionTextSize()
        {
            double num = textOffsetUnits * CommonConstants.MMScan;
            return DipHelper.PtToDip(num);
        }

        public static double GetDimensionArrowLength()
        {
            return value * CommonConstants.MMScan;
        }

        public static double GetConnectingLineMinLength()
        {
            return gapUnits * CommonConstants.MMScan;
        }

        public static double GetDimensionTextGuideLineLength()
        {
            return extensionUnits * CommonConstants.MMScan;
        }

    }
}
