using SteelsCAM.CadCam.Shared.Core;
using System.ComponentModel;

namespace SteelsCAM.CadCam.CAD.Commands
{
    [Description("Expand to see the Text String")]
    [TypeConverter(typeof(OrderedPropertyObjectConverter))]
    internal class VectorTextParam
    {
        public enum VectorType
        {
            Standard,
            Continue
        }

        [LocCategory("EnterText")]
        [TypeConverter(typeof(TextStringConvertor))]
        [Attribute0(0)]
        [LocalizedDisplayName("EnterText")]
        [LocalizedDescription("SELECT_TEXT_FONT_SETTINGS")]
        public string? Text { get; set; } = string.Empty;

        [Attribute0(1)]
        [LocalizedDisplayName("TEXT_HEIGHT")]
        [LocalizedDescription("SELECT_TEXT_FONT_SETTINGS")]
        public double FontHeight { get; set; }

        [LocalizedDisplayName("TEXT_WIDTH")]
        [LocalizedDescription("SELECT_TEXT_FONT_SETTINGS")]
        [Attribute0(2)]
        public double TextWidth { get; set; }

        [LocalizedDisplayName("SLANT")]
        [LocalizedDescription("SELECT_TEXT_FONT_SETTINGS")]
        [Attribute0(3)]
        public double SkewAngle { get; set; }

        [LocalizedDisplayName("TEXT_ANGLE")]
        [Attribute0(4)]
        [LocalizedDescription("SELECT_TEXT_FONT_SETTINGS")]
        public double FontAngle { get; set; }

        [Attribute0(5)]
        [LocalizedDisplayName("TEXT_FONT")]
        [LocalizedDescription("SELECT_TEXT_FONT_SETTINGS")]
        public VectorType VectorTextType { get; set; }

        [LocalizedDescription("SELECT_TEXT_FONT_SETTINGS")]
        [ReadOnly(true)]
        [Attribute0(6)]
        [LocalizedDisplayName("UNITS")]
        public CommonEnums.eMeasurementUnit Units { get; set; }

        [Browsable(false)]
        public bool IsContinuousDrawing => VectorTextType == VectorType.Continue;

        public VectorTextParam()
        {
            FontHeight = 10.0;
            FontAngle = 0.0;
            Units = Configuration.GetConfiguration().MeasurementUnit;
        }
    }
}
