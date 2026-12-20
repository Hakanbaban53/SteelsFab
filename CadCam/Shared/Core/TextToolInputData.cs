using System.ComponentModel;
using System.Runtime.CompilerServices;
using SteelsCAM.CadCam.Command.CommandParameter;
using SteelsCAM.CadCam.ShapeHelpers;

namespace SteelsCAM.CadCam
{
    [Description("Expand to see the Text String")]
    [TypeConverter(typeof(OrderedPropertyObjectConverter))]
    public class TextToolInputData
    {
        [CompilerGenerated]
        private string string_0;

        [CompilerGenerated]
        private double double_0;

        [CompilerGenerated]
        private double double_1;

        [CompilerGenerated]
        private double double_2;

        [CompilerGenerated]
        private CadFontStyle fontStyle_0;

        [CompilerGenerated]
        private CommonEnums.eMeasurementUnit eMeasurementUnit_0;

        [CompilerGenerated]
        private CadFont font_0;

        [CompilerGenerated]
        private string fontFamily_0;

        [CompilerGenerated]
        private double double_3;

        [CompilerGenerated]
        private VectorTextParam.VectorType vectorType_0;

        [CompilerGenerated]
        private bool bool_0;

        [CompilerGenerated]
        private bool bool_1;

        [CompilerGenerated]
        private double double_4;

        [CompilerGenerated]
        private double double_5;

        [CompilerGenerated]
        private bool bool_2;

        [CompilerGenerated]
        private bool bool_3;

        [Attribute0(0)]
        [TypeConverter(typeof(TextStringConvertor))]
        [LocalizedDisplayName("EnterText")]
        [LocalizedDescription("SELECT_TEXT_FONT_SETTINGS")]
        [LocCategory("EnterText")]
        public string Text
        {
            [CompilerGenerated]
            get
            {
                return string_0;
            }
            [CompilerGenerated]
            set
            {
                string_0 = value;
            }
        }

        [LocalizedDisplayName("TEXT_HEIGHT")]
        [LocalizedDescription("SELECT_TEXT_FONT_SETTINGS")]
        [Attribute0(1)]
        public double FontSize
        {
            [CompilerGenerated]
            get
            {
                return double_0;
            }
            [CompilerGenerated]
            set
            {
                double_0 = value;
            }
        }

        [Attribute0(2)]
        [LocalizedDisplayName("TEXT_WIDTH")]
        [LocalizedDescription("SELECT_TEXT_FONT_SETTINGS")]
        public double TextWidth
        {
            [CompilerGenerated]
            get
            {
                return double_1;
            }
            [CompilerGenerated]
            set
            {
                double_1 = value;
            }
        }

        [LocalizedDisplayName("SLANT")]
        [LocalizedDescription("SELECT_TEXT_FONT_SETTINGS")]
        [Attribute0(3)]
        public double SkewAngle
        {
            [CompilerGenerated]
            get
            {
                return double_2;
            }
            [CompilerGenerated]
            set
            {
                double_2 = value;
            }
        }

        [LocalizedDescription("SELECT_TEXT_FONT_SETTINGS")]
        [LocalizedDisplayName("TEXT_STYLE")]
        [Attribute0(4)]
        public CadFontStyle FontStyle
        {
            [CompilerGenerated]
            get
            {
                return fontStyle_0;
            }
            [CompilerGenerated]
            set
            {
                fontStyle_0 = value;
            }
        }

        [LocalizedDescription("SELECT_TEXT_FONT_SETTINGS")]
        [ReadOnly(true)]
        [Attribute0(5)]
        [LocalizedDisplayName("UNITS")]
        public CommonEnums.eMeasurementUnit Units
        {
            [CompilerGenerated]
            get
            {
                return eMeasurementUnit_0;
            }
            [CompilerGenerated]
            set
            {
                eMeasurementUnit_0 = value;
            }
        }

        [Attribute0(6)]
        [LocalizedDisplayName("TEXT_FONT")]
        [LocalizedDescription("SELECT_TEXT_FONT_SETTINGS")]
        public CadFont Font
        {
            [CompilerGenerated]
            get
            {
                return font_0;
            }
            [CompilerGenerated]
            set
            {
                font_0 = value;
            }
        }

        public string FontFamily
        {
            [CompilerGenerated]
            get
            {
                return fontFamily_0;
            }
            [CompilerGenerated]
            set
            {
                fontFamily_0 = value;
            }
        }

        public double FontAngle
        {
            [CompilerGenerated]
            get
            {
                return double_3;
            }
            [CompilerGenerated]
            set
            {
                double_3 = value;
            }
        }

        public VectorTextParam.VectorType VectorTextType
        {
            [CompilerGenerated]
            get
            {
                return vectorType_0;
            }
            [CompilerGenerated]
            set
            {
                vectorType_0 = value;
            }
        }

        public bool IsContinuousDrawing => VectorTextType == VectorTextParam.VectorType.Continue;

        public bool IsVector
        {
            [CompilerGenerated]
            get
            {
                return bool_0;
            }
            [CompilerGenerated]
            set
            {
                bool_0 = value;
            }
        }

        public bool IsForCam
        {
            [CompilerGenerated]
            get
            {
                return bool_1;
            }
            [CompilerGenerated]
            set
            {
                bool_1 = value;
            }
        }

        public double XLocation
        {
            [CompilerGenerated]
            get
            {
                return double_4;
            }
            [CompilerGenerated]
            set
            {
                double_4 = value;
            }
        }

        public double YLocation
        {
            [CompilerGenerated]
            get
            {
                return double_5;
            }
            [CompilerGenerated]
            set
            {
                double_5 = value;
            }
        }

        public bool IsPickLocationPoint
        {
            [CompilerGenerated]
            get
            {
                return bool_2;
            }
            [CompilerGenerated]
            set
            {
                bool_2 = value;
            }
        }

        public bool IsForRemnantMarking
        {
            [CompilerGenerated]
            get
            {
                return bool_3;
            }
            [CompilerGenerated]
            set
            {
                bool_3 = value;
            }
        }

        public TextToolInputData()
        {
            Font = TextHelper.DefaultFont();
            FontStyle = CadFontStyle.Regular;
            FontSize = CommonConstants.MMScan * 10.0;
            Units = Configuration.GetConfiguration().MeasurementUnit;
            TextWidth = 0.0;
            FontFamily = Font.FamilyName;
        }
    }
}
