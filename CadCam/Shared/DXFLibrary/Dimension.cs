using SteelsCAM.CadCam.Shared.Core;
using System;
using System.Globalization;
using System.Runtime.CompilerServices;

namespace SteelsCAM.CadCam.Shared.DXFLibrary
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

        [CompilerGenerated]
        private System.Drawing.PointF pointF_0;

        [CompilerGenerated]
        private System.Drawing.PointF pointF_1;

        [CompilerGenerated]
        private System.Drawing.PointF pointF_2;

        [CompilerGenerated]
        private System.Drawing.PointF pointF_3;
        [CompilerGenerated]
        private System.Drawing.PointF pointF_4;

        [CompilerGenerated]
        private System.Drawing.PointF pointF_5;

        [CompilerGenerated]
        private System.Drawing.PointF pointF_6;

        [CompilerGenerated]
        private SteelsCAM.CadCam.Shared.Graphics.Geometry.PointF pointF_7;

        [CompilerGenerated]
        private SteelsCAM.CadCam.Shared.Graphics.Geometry.PointF pointF_8;

        [CompilerGenerated]
        private SteelsCAM.CadCam.Shared.Graphics.Geometry.PointF pointF_9;

        [field: CompilerGenerated]
        public short Color
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        public string BlockName
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        } = string.Empty;

        public System.Drawing.PointF DimensionReferencePoint1
        {
            [CompilerGenerated]
            get => pointF_0; [CompilerGenerated]
            set => pointF_0 = value;
        }

        public System.Drawing.PointF DimensionReferencePoint2
        {
            [CompilerGenerated]
            get => pointF_1; [CompilerGenerated]
            set => pointF_1 = value;
        }

        public System.Drawing.PointF DimensionLocationPoint
        {
            [CompilerGenerated]
            get => pointF_2; [CompilerGenerated]
            set => pointF_2 = value;
        }

        public System.Drawing.PointF DimensionTextMidPoint
        {
            [CompilerGenerated]
            get => pointF_3; [CompilerGenerated]
            set => pointF_3 = value;
        }

        [field: CompilerGenerated]
        public CommonEnums.DimensionType DimensionType
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        public string DimensionText
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        } = string.Empty;

        [field: CompilerGenerated]
        public bool SuppressText
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        public double ExtrusionX
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        public double ExtrusionY
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        public double ExtrusionZ { get; set; } = 1.0;

        public System.Drawing.PointF Step1Point
        {
            [CompilerGenerated]
            get => pointF_4; [CompilerGenerated]
            set => pointF_4 = value;
        }

        public System.Drawing.PointF Step2Point
        {
            [CompilerGenerated]
            get => pointF_5; [CompilerGenerated]
            set => pointF_5 = value;
        }

        public System.Drawing.PointF Step3Point
        {
            [CompilerGenerated]
            get => pointF_6; [CompilerGenerated]
            set => pointF_6 = value;
        }

        public SteelsCAM.CadCam.Shared.Graphics.Geometry.PointF ArcDefinitionPoint
        {
            [CompilerGenerated]
            get => pointF_7; [CompilerGenerated]
            set => pointF_7 = value;
        }

        public SteelsCAM.CadCam.Shared.Graphics.Geometry.PointF CircumferencePoint
        {
            [CompilerGenerated]
            get => pointF_8; [CompilerGenerated]
            set => pointF_8 = value;
        }

        public SteelsCAM.CadCam.Shared.Graphics.Geometry.PointF OppositeCircumferencePoint
        {
            [CompilerGenerated]
            get => pointF_9; [CompilerGenerated]
            set => pointF_9 = value;
        }

        public Dimension(string string5, string string6, System.Drawing.PointF pointF10, System.Drawing.PointF pointF11, System.Drawing.PointF pointF12, System.Drawing.PointF pointF13, CommonEnums.DimensionType dimensionType1, short short1, string string7, bool bool1)
            : base(CommonEnums.eDXFSections.DIMENSION.ToString(), string5)
        {
            AcceptedGroupCodes.UnionWith(ExtendedGroupCodes);
            InsertGroup(0, new DxfGroup(5, "0"));
            AddReplace(8, "Dimensions");
            AddReplace(2, string6);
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
            AddReplace(1, bool1 ? string.Empty : string7);
        }

        public Dimension(string string5, System.Drawing.PointF pointF10, System.Drawing.PointF pointF11, System.Drawing.PointF pointF12, System.Drawing.PointF pointF13, System.Drawing.PointF pointF14, System.Drawing.PointF pointF15, System.Drawing.PointF pointF16, CommonEnums.DimensionType dimensionType1, short short1, string string6, bool bool1)
        {
            BlockName = string5;
            DimensionReferencePoint1 = pointF10;
            DimensionReferencePoint2 = pointF11;
            DimensionLocationPoint = pointF12;
            DimensionTextMidPoint = pointF13;
            DimensionType = dimensionType1;
            Color = short1;
            DimensionText = string6;
            SuppressText = bool1;
            Step1Point = pointF14;
            Step2Point = pointF15;
            Step3Point = pointF16;
        }

        public Dimension(string string5, string string6, System.Drawing.PointF pointF10, System.Drawing.PointF pointF11, System.Drawing.PointF pointF12, CommonEnums.DimensionType dimensionType1, short short1)
            : base(CommonEnums.eDXFSections.DIMENSION.ToString(), string5)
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
            AddReplace(2, string6);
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
            Dimension dimension = Smethod1(blockName, LegacyPoint(first), LegacyPoint(second), LegacyPoint(definition), LegacyPoint(textMidpoint),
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

        private static Dimension Smethod1(string string_5, System.Drawing.PointF pointF_10, System.Drawing.PointF pointF_11, System.Drawing.PointF pointF_12, System.Drawing.PointF pointF_13, System.Drawing.PointF pointF_14, System.Drawing.PointF pointF_15, System.Drawing.PointF pointF_16, CommonEnums.DimensionType dimensionType_1, short short_1, string string_6)
        {
            bool bool_ = false;
            if (string_6 == " ")
            {
                bool_ = true;
            }
            string_6 = string_6.Trim();
            if (string_6.Equals("null", StringComparison.OrdinalIgnoreCase) || string_6 == "<>")
            {
                string_6 = Smethod2(pointF_10, pointF_11, dimensionType_1);
            }
            return new Dimension(string_5, pointF_10, pointF_11, pointF_12, pointF_13, pointF_14, pointF_15, pointF_16, dimensionType_1, short_1, string_6, bool_);
        }

        private static string Smethod2(System.Drawing.PointF pointF_10, System.Drawing.PointF pointF_11, CommonEnums.DimensionType dimensionType_1)
        {
            return Math.Abs((dimensionType_1 == CommonEnums.DimensionType.Horizontal) ? (pointF_10.X - pointF_11.X) : (pointF_10.Y - pointF_11.Y)).ToString(CultureInfo.CurrentCulture);
        }
    }
}
