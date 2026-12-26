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

        private System.Drawing.PointF otherPointF;

        private System.Drawing.PointF thirdPointF;

        private System.Drawing.PointF fourthPointF;

        private System.Drawing.PointF fifthPointF;
        private System.Drawing.PointF sixthPointF;

        private System.Drawing.PointF seventhPointF;

        private System.Drawing.PointF eighthPointF;

        private Graphics.Geometry.PointF ninthPointF;

        private Graphics.Geometry.PointF tenthPointF;

        private Graphics.Geometry.PointF eleventhPointF;

        public short Color { get; set; }

        public string BlockName { get; set; } = string.Empty;

        public System.Drawing.PointF DimensionReferencePoint1
        {
            get => otherPointF;
            set => otherPointF = value;
        }

        public System.Drawing.PointF DimensionReferencePoint2
        {
            get => thirdPointF;
            set => thirdPointF = value;
        }

        public System.Drawing.PointF DimensionLocationPoint
        {
            get => fourthPointF;
            set => fourthPointF = value;
        }

        public System.Drawing.PointF DimensionTextMidPoint
        {
            get => fifthPointF;
            set => fifthPointF = value;
        }

        public CommonEnums.DimensionType DimensionType { get; set; }

        public string DimensionText { get; set; } = string.Empty;

        public bool SuppressText { get; set; }

        public double ExtrusionX { get; set; }

        public double ExtrusionY { get; set; }

        public double ExtrusionZ { get; set; } = 1.0;

        public System.Drawing.PointF Step1Point
        {
            get => sixthPointF;
            set => sixthPointF = value;
        }

        public System.Drawing.PointF Step2Point
        {
            get => seventhPointF;
            set => seventhPointF = value;
        }

        public System.Drawing.PointF Step3Point
        {
            get => eighthPointF;
            set => eighthPointF = value;
        }

        public Graphics.Geometry.PointF ArcDefinitionPoint
        {
            get => ninthPointF;
            set => ninthPointF = value;
        }

        public Graphics.Geometry.PointF CircumferencePoint
        {
            get => tenthPointF;
            set => tenthPointF = value;
        }

        public Graphics.Geometry.PointF OppositeCircumferencePoint
        {
            get => eleventhPointF;
            set => eleventhPointF = value;
        }

        public Dimension(string sectionName, string blockName, System.Drawing.PointF pointF, System.Drawing.PointF otherPointF, System.Drawing.PointF secondPointF, System.Drawing.PointF thirdPointF, CommonEnums.DimensionType dimensionType, short short1, string dimensionText, bool suppressText)
            : base(CommonEnums.EDXFSections.DIMENSION.ToString(), sectionName)
        {
            AcceptedGroupCodes.UnionWith(ExtendedGroupCodes);
            InsertGroup(0, new DxfGroup(5, "0"));
            AddReplace(8, "Dimensions");
            AddReplace(2, blockName);
            AddReplace(10, secondPointF.X);
            AddReplace(20, secondPointF.Y);
            AddReplace(11, thirdPointF.X);
            AddReplace(21, thirdPointF.Y);
            AddReplace(13, pointF.X);
            AddReplace(23, pointF.Y);
            AddReplace(14, otherPointF.X);
            AddReplace(24, otherPointF.Y);
            switch (dimensionType)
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

        public Dimension(string blockName, System.Drawing.PointF pointF, System.Drawing.PointF otherPointF, System.Drawing.PointF secondPointF, System.Drawing.PointF thirdPointF, System.Drawing.PointF fourthPointF, System.Drawing.PointF fifthPointF, System.Drawing.PointF sixthPointF, CommonEnums.DimensionType dimensionType, short short1, string dimensionText, bool suppressText)
        {
            BlockName = blockName;
            DimensionReferencePoint1 = pointF;
            DimensionReferencePoint2 = otherPointF;
            DimensionLocationPoint = secondPointF;
            DimensionTextMidPoint = thirdPointF;
            DimensionType = dimensionType;
            Color = short1;
            DimensionText = dimensionText;
            SuppressText = suppressText;
            Step1Point = fourthPointF;
            Step2Point = fifthPointF;
            Step3Point = sixthPointF;
        }

        public Dimension(string sectionName, string blockName, System.Drawing.PointF otherPointF, System.Drawing.PointF secondPointF, System.Drawing.PointF thirdPointF, CommonEnums.DimensionType dimensionType, short short1)
            : base(CommonEnums.EDXFSections.DIMENSION.ToString(), sectionName)
        {
            System.Drawing.PointF pointF = default;
            double num = 0.0;
            switch (dimensionType)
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
            AddReplace(10, thirdPointF.X);
            AddReplace(20, thirdPointF.Y);
            AddReplace(11, pointF.X);
            AddReplace(21, pointF.Y);
            AddData(100, "AcDbAlignedDimension");
            AddReplace(13, otherPointF.X);
            AddReplace(23, otherPointF.Y);
            AddReplace(14, secondPointF.X);
            AddReplace(24, secondPointF.Y);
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
            System.Drawing.PointF step = default, otherStep = default, secondStep = default;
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
                            Reader.GetPointsFromComment(value, out step, out otherStep, out secondStep);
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
                step, otherStep, secondStep, type, color, text);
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

        private static Dimension CreateDimension(string blockName, System.Drawing.PointF pointF, System.Drawing.PointF otherPointF, System.Drawing.PointF secondPointF, System.Drawing.PointF thirdPointF, System.Drawing.PointF fourthPointF, System.Drawing.PointF fifthPointF, System.Drawing.PointF sixthPointF, CommonEnums.DimensionType dimensionType, short color, string dimensionText)
        {
            bool isTextSuppressed = false;
            if (dimensionText == " ")
            {
                isTextSuppressed = true;
            }
            dimensionText = dimensionText.Trim();
            if (dimensionText.Equals("null", StringComparison.OrdinalIgnoreCase) || dimensionText == "<>")
            {
                dimensionText = MeasureText(pointF, otherPointF, dimensionType);
            }
            return new Dimension(blockName, pointF, otherPointF, secondPointF, thirdPointF, fourthPointF, fifthPointF, sixthPointF, dimensionType, color, dimensionText, isTextSuppressed);
        }

        private static string MeasureText(System.Drawing.PointF firstPointF, System.Drawing.PointF secondPointF, CommonEnums.DimensionType dimensionType)
        {
            return Math.Abs((dimensionType == CommonEnums.DimensionType.Horizontal) ? (firstPointF.X - secondPointF.X) : (firstPointF.Y - secondPointF.Y)).ToString(CultureInfo.CurrentCulture);
        }
    }
}
