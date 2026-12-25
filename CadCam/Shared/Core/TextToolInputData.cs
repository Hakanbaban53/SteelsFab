using SteelsFab.CadCam.Shared.ShapeHelpers;
using System.ComponentModel;
using SteelsFab.CadCam.CAD.Commands;

namespace SteelsFab.CadCam.Shared.Core
{
    [Description("Expand to see the Text String")]
    [TypeConverter(typeof(OrderedPropertyObjectConverter))]
    internal class TextToolInputData
    {
        [PropertyOrderAttribute(0)]
        [TypeConverter(typeof(TextStringConverter))]
        [LocalizedDisplayName("EnterText")]
        [LocalizedDescription("SELECT_TEXT_FONT_SETTINGS")]
        [LocCategory("EnterText")]
        public string? Text { get; set; }

        [LocalizedDisplayName("TEXT_HEIGHT")]
        [LocalizedDescription("SELECT_TEXT_FONT_SETTINGS")]
        [PropertyOrderAttribute(1)]
        public double FontSize { get; set; }

        [PropertyOrderAttribute(2)]
        [LocalizedDisplayName("TEXT_WIDTH")]
        [LocalizedDescription("SELECT_TEXT_FONT_SETTINGS")]
        public double TextWidth { get; set; }

        [LocalizedDisplayName("SLANT")]
        [LocalizedDescription("SELECT_TEXT_FONT_SETTINGS")]
        [PropertyOrderAttribute(3)]
        public double SkewAngle { get; set; }

        [LocalizedDescription("SELECT_TEXT_FONT_SETTINGS")]
        [LocalizedDisplayName("TEXT_STYLE")]
        [PropertyOrderAttribute(4)]
        public CadFontStyle FontStyle { get; set; }

        [LocalizedDescription("SELECT_TEXT_FONT_SETTINGS")]
        [ReadOnly(true)]
        [PropertyOrderAttribute(5)]
        [LocalizedDisplayName("UNITS")]
        public CommonEnums.EMeasurementUnit Units { get; set; }

        [PropertyOrderAttribute(6)]
        [LocalizedDisplayName("TEXT_FONT")]
        [LocalizedDescription("SELECT_TEXT_FONT_SETTINGS")]
        public CadFont Font { get; set; }

        public string FontFamily { get; set; }

        public double FontAngle { get; set; }

        public VectorTextParam.VectorType VectorTextType { get; set; }

        public bool IsContinuousDrawing => VectorTextType == VectorTextParam.VectorType.Continue;

        public bool IsVector { get; set; }

        public bool IsForCam { get; set; }

        public double XLocation { get; set; }

        public double YLocation { get; set; }

        public bool IsPickLocationPoint { get; set; }

        public bool IsForRemnantMarking { get; set; }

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
