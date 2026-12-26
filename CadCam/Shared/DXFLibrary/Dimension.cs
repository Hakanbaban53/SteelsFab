using SteelsFab.CadCam.Shared.Core;
using System;
using System.Globalization;

namespace SteelsFab.CadCam.Shared.DXFLibrary
{
    internal partial class Dimension : Entity
    {
        private static readonly int[] ExtendedGroupCodes =
        [
            39, 10, 20, 30, 11, 21, 31, 13, 23, 33,
            14, 24, 34, 15, 25, 16, 26, 50, 3, 1,
            2, 70
        ];
        private static readonly int[] SupportedGroupCodes =
        [
            39, 10, 20, 30, 11, 21, 31, 13, 23, 33,
            14, 24, 34, 50, 3, 1, 2
        ];

        internal UnitPoint DefinitionPoint { get; private set; }
        internal UnitPoint FirstReferencePoint { get; private set; }
        internal UnitPoint SecondReferencePoint { get; private set; }
        internal bool CanScaleLinearDimension { get; private set; }
        internal string UserText { get; private set; } = string.Empty;
        internal bool UsesAutomaticText => string.IsNullOrEmpty(UserText) || UserText.Trim() == "<>";
        internal double LabelHorizontalAlignment { get; set; }

        private System.Drawing.PointF pointF2;

        private System.Drawing.PointF pointF3;

        private System.Drawing.PointF pointF4;

        private System.Drawing.PointF pointF5;
        private System.Drawing.PointF pointF6;

        private System.Drawing.PointF pointF7;

        private System.Drawing.PointF pointF8;

        private Graphics.Geometry.PointF pointF9;

        private Graphics.Geometry.PointF pointF17;

        private Graphics.Geometry.PointF pointF18;

        public short Color { get; set; }

        public string BlockName { get; set; } = string.Empty;

        public System.Drawing.PointF DimensionReferencePoint1
        {
            get => pointF2;
            set => pointF2 = value;
        }

        public System.Drawing.PointF DimensionReferencePoint2
        {
            get => pointF3;
            set => pointF3 = value;
        }

        public System.Drawing.PointF DimensionLocationPoint
        {
            get => pointF4;
            set => pointF4 = value;
        }

        public System.Drawing.PointF DimensionTextMidPoint
        {
            get => pointF5;
            set => pointF5 = value;
        }

        public CommonEnums.DimensionType DimensionType { get; set; }

        public string DimensionText { get; set; } = string.Empty;

        public bool SuppressText { get; set; }

        public double ExtrusionX { get; set; }

        public double ExtrusionY { get; set; }

        public double ExtrusionZ { get; set; } = 1.0;

        public System.Drawing.PointF Step1Point
        {
            get => pointF6;
            set => pointF6 = value;
        }

        public System.Drawing.PointF Step2Point
        {
            get => pointF7;
            set => pointF7 = value;
        }

        public System.Drawing.PointF Step3Point
        {
            get => pointF8;
            set => pointF8 = value;
        }

        public Graphics.Geometry.PointF ArcDefinitionPoint
        {
            get => pointF9;
            set => pointF9 = value;
        }

        public Graphics.Geometry.PointF CircumferencePoint
        {
            get => pointF17;
            set => pointF17 = value;
        }

        public Graphics.Geometry.PointF OppositeCircumferencePoint
        {
            get => pointF18;
            set => pointF18 = value;
        }

        public Dimension(string sectionName, string blockName, System.Drawing.PointF pointF10, System.Drawing.PointF pointF11, System.Drawing.PointF pointF12, System.Drawing.PointF pointF13, CommonEnums.DimensionType dimensionType1, short short1, string dimensionText, bool suppressText)
            : base(CommonEnums.EDXFSections.DIMENSION.ToString(), sectionName)
        {
            AcceptedGroupCodes.UnionWith(ExtendedGroupCodes);
            InsertGroup(0, new DxfGroup(5, "0"));
            AddReplace(8, "Dimensions");
            AddReplace(2, blockName);
            AddReplace(10, pointF12.X);
            AddReplace(20, pointF12.Y);
            AddReplace(11, pointF13.X);
            AddReplace(21, pointF13.Y);
            AddReplace(13, pointF10.X);
            AddReplace(23, pointF10.Y);
            AddReplace(14, pointF11.X);
            AddReplace(24, pointF11.Y);
            switch (dimensionType1)
            {
                case CommonEnums.DimensionType.Vertical:
                    AddReplace(50, 90.0);
                    AddReplace(70, (short)0);
                    break;
                case CommonEnums.DimensionType.Horizontal:
                    AddReplace(70, (short)0);
                    break;
                case CommonEnums.DimensionType.Angular:
                    AddReplace(70, (short)2);
                    break;
                case CommonEnums.DimensionType.Diameter:
                    AddReplace(70, (short)3);
                    break;
                case CommonEnums.DimensionType.Radius:
                    AddReplace(70, (short)4);
                    break;
                case CommonEnums.DimensionType.Diagonal:
                case CommonEnums.DimensionType.Align:
                    AddReplace(70, (short)1);
                    break;
                default:
                    break;
            }
            AddReplace(62, short1);
            AddReplace(1, suppressText ? string.Empty : dimensionText);
        }

        public Dimension(string blockName, System.Drawing.PointF pointF10, System.Drawing.PointF pointF11, System.Drawing.PointF pointF12, System.Drawing.PointF pointF13, System.Drawing.PointF pointF14, System.Drawing.PointF pointF15, System.Drawing.PointF pointF16, CommonEnums.DimensionType dimensionType1, short short1, string dimensionText, bool suppressText)
        {
            BlockName = blockName;
            DimensionReferencePoint1 = pointF10;
            DimensionReferencePoint2 = pointF11;
            DimensionLocationPoint = pointF12;
            DimensionTextMidPoint = pointF13;
            DimensionType = dimensionType1;
            Color = short1;
            DimensionText = dimensionText;
            SuppressText = suppressText;
            Step1Point = pointF14;
            Step2Point = pointF15;
            Step3Point = pointF16;
        }

        public Dimension(string sectionName, string blockName, System.Drawing.PointF pointF10, System.Drawing.PointF pointF11, System.Drawing.PointF pointF12, CommonEnums.DimensionType dimensionType1, short short1)
            : base(CommonEnums.EDXFSections.DIMENSION.ToString(), sectionName)
        {
            System.Drawing.PointF pointF = default;
            double num = 0.0;
            switch (dimensionType1)
            {
                case CommonEnums.DimensionType.Vertical:
                    num = 90.0;
                    break;
                case CommonEnums.DimensionType.Horizontal:
                case CommonEnums.DimensionType.Diagonal:
                case CommonEnums.DimensionType.Align:
                case CommonEnums.DimensionType.Angular:
                case CommonEnums.DimensionType.Diameter:
                case CommonEnums.DimensionType.Radius:
                default:
                    break;
            }
            AcceptedGroupCodes.UnionWith(SupportedGroupCodes);
            InsertGroup(0, new DxfGroup(5, "0"));
            InsertGroup(1, new DxfGroup(100, "AcDbEntity"));
            AddReplace(8, "Dimensions");
            AddData(100, "AcDbDimension");
            AddReplace(2, blockName);
            AddReplace(10, pointF12.X);
            AddReplace(20, pointF12.Y);
            AddReplace(11, pointF.X);
            AddReplace(21, pointF.Y);
            AddData(100, "AcDbAlignedDimension");
            AddReplace(13, pointF10.X);
            AddReplace(23, pointF10.Y);
            AddReplace(14, pointF11.X);
            AddReplace(24, pointF11.Y);
            AddReplace(50, num);
            AddReplace(62, short1);
        }

        public static Dimension DxfDimensionRead(Reader reader)
        {
            string blockName = string.Empty;
            string text = string.Empty;
            short color = 0;
            short flags = 0;
            double rotation = 0;
            (double? X, double? Y, double? Z)[] coordinates = new (double?, double?, double?)[4];
            System.Drawing.PointF step1 = default, step2 = default, step3 = default;
            ArgumentNullException.ThrowIfNull(reader);
            while (!reader.IsStartElement())
            {
                reader.ThrowExceptionIfEOFBeforeExpected();
                string value = reader.ReadNextLine();
                if (int.TryParse(reader.ReadCurrentLine(), NumberStyles.Integer, CultureInfo.InvariantCulture, out int group))
                {
                    switch (group)
                    {
                        case 2:
                            blockName = value.Trim();
                            break;
                        case 1:
                            text = value;
                            break;
                        case 62:
                            _ = short.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out color);
                            break;
                        case 70:
                            _ = short.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out flags);
                            break;
                        case 50:
                            rotation = ReadCoordinate(value);
                            break;
                        case 999:
                            Reader.GetPointsFromComment(value, out step1, out step2, out step3);
                            break;
                        case 10 or 11 or 13 or 14 or 20 or 21 or 23 or 24 or 30 or 31 or 33 or 34:
                            int point = (group % 10) switch { 0 => 0, 1 => 1, 3 => 2, _ => 3 };
                            double coordinate = ReadCoordinate(value);
                            switch (group / 10)
                            {
                                case 1: coordinates[point].X = coordinate; break;
                                case 2: coordinates[point].Y = coordinate; break;
                                case 3: coordinates[point].Z = coordinate; break;
                                default: break;
                            }
                            break;
                        default:
                            break;
                    }
                }
                reader.IncreaseCurrentLineNumberBy2();
            }

            rotation = netDxf.MathHelper.NormalizeAngle(rotation);
            int kind = flags & 7;
            CommonEnums.DimensionType type = kind switch
            {
                1 => CommonEnums.DimensionType.Align,
                2 => CommonEnums.DimensionType.Angular,
                3 => CommonEnums.DimensionType.Diameter,
                4 => CommonEnums.DimensionType.Radius,
                _ => rotation is 0 or 180 ? CommonEnums.DimensionType.Horizontal : CommonEnums.DimensionType.Vertical
            };
            UnitPoint definition = PointAt(0);
            UnitPoint textMidpoint = PointAt(1);
            UnitPoint first = PointAt(2);
            UnitPoint second = PointAt(3);
            Dimension dimension = CreateDimension(blockName, LegacyPoint(first), LegacyPoint(second), LegacyPoint(definition), LegacyPoint(textMidpoint),
                step1, step2, step3, type, color, text);
            dimension.DefinitionPoint = definition;
            dimension.FirstReferencePoint = first;
            dimension.SecondReferencePoint = second;
            dimension.CanScaleLinearDimension = (kind == 1 || (kind == 0 && rotation is 0 or 90 or 180 or 270)) &&
                IsPlanar(0) && IsPlanar(2) && IsPlanar(3);
            dimension.UserText = text;
            return dimension;

            UnitPoint PointAt(int point)
            {
                return new(coordinates[point].X ?? 0, coordinates[point].Y ?? 0);
            }

            bool IsPlanar(int point)
            {
                (double? x, double? y, double? z) = coordinates[point];
                return double.IsFinite(x ?? double.NaN) && double.IsFinite(y ?? double.NaN) && (z ?? 0) == 0;
            }

            static System.Drawing.PointF LegacyPoint(UnitPoint point)
            {
                return new((float)point.XWhole, (float)point.YWhole);
            }

            static double ReadCoordinate(string value)
            {
                return Reader.TryReadDouble(value, out double coordinate) && double.IsFinite(coordinate) ? coordinate : double.NaN;
            }
        }

        private static Dimension CreateDimension(string blockName, System.Drawing.PointF pointF, System.Drawing.PointF pointF10, System.Drawing.PointF pointF11, System.Drawing.PointF pointF12, System.Drawing.PointF pointF13, System.Drawing.PointF pointF14, System.Drawing.PointF pointF15, CommonEnums.DimensionType dimensionType, short color, string dimensionText)
        {
            bool isTextSuppressed = false;
            if (dimensionText == " ")
            {
                isTextSuppressed = true;
            }
            dimensionText = dimensionText.Trim();
            if (dimensionText.Equals("null", StringComparison.OrdinalIgnoreCase) || dimensionText == "<>")
            {
                dimensionText = MeasureText(pointF, pointF10, dimensionType);
            }
            return new Dimension(blockName, pointF, pointF10, pointF11, pointF12, pointF13, pointF14, pointF15, dimensionType, color, dimensionText, isTextSuppressed);
        }

        private static string MeasureText(System.Drawing.PointF firstPointF, System.Drawing.PointF secondPointF, CommonEnums.DimensionType dimensionType)
        {
            return Math.Abs((dimensionType == CommonEnums.DimensionType.Horizontal) ? (firstPointF.X - secondPointF.X) : (firstPointF.Y - secondPointF.Y)).ToString(CultureInfo.CurrentCulture);
        }
    }
}
