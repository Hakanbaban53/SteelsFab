using SteelsFab.CadCam.Shared.ShapeHelpers;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using SteelsFab.CadCam.CAD.Commands;

namespace SteelsFab.CadCam.Shared.Core
{
    [Description("Expand to see the Text String")]
    [TypeConverter(typeof(OrderedPropertyObjectConverter))]
    internal class TextToolInputData
    {
        [field: CompilerGenerated]
        [Attribute0(0)]
        [TypeConverter(typeof(TextStringConvertor))]
        [LocalizedDisplayName("EnterText")]
        [LocalizedDescription("SELECT_TEXT_FONT_SETTINGS")]
        [LocCategory("EnterText")]
        public string? Text
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        [LocalizedDisplayName("TEXT_HEIGHT")]
        [LocalizedDescription("SELECT_TEXT_FONT_SETTINGS")]
        [Attribute0(1)]
        public double FontSize
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        [Attribute0(2)]
        [LocalizedDisplayName("TEXT_WIDTH")]
        [LocalizedDescription("SELECT_TEXT_FONT_SETTINGS")]
        public double TextWidth
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        [LocalizedDisplayName("SLANT")]
        [LocalizedDescription("SELECT_TEXT_FONT_SETTINGS")]
        [Attribute0(3)]
        public double SkewAngle
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        [LocalizedDescription("SELECT_TEXT_FONT_SETTINGS")]
        [LocalizedDisplayName("TEXT_STYLE")]
        [Attribute0(4)]
        public CadFontStyle FontStyle
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        [LocalizedDescription("SELECT_TEXT_FONT_SETTINGS")]
        [ReadOnly(true)]
        [Attribute0(5)]
        [LocalizedDisplayName("UNITS")]
        public CommonEnums.EMeasurementUnit Units
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        [Attribute0(6)]
        [LocalizedDisplayName("TEXT_FONT")]
        [LocalizedDescription("SELECT_TEXT_FONT_SETTINGS")]
        public CadFont Font
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        public string FontFamily
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        public double FontAngle
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        public VectorTextParam.VectorType VectorTextType
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        public bool IsContinuousDrawing => VectorTextType == VectorTextParam.VectorType.Continue;

        [field: CompilerGenerated]
        public bool IsVector
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        public bool IsForCam
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        public double XLocation
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        public double YLocation
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        public bool IsPickLocationPoint
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        public bool IsForRemnantMarking
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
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
