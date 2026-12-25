using SteelsFab.CadCam.Shared.ImportExport;
using SteelsFab.CadCam.Shared.Core;
using ProtoBuf;
using SteelsFab.CadCam.CAD.Commands;

namespace SteelsFab.CadCam.CAM.Remnants
{
    [ProtoContract(SkipConstructor = true)]
    internal class RemnantTextInputParam
    {
        [field: ProtoMember(1)]
        [LegacyName("_markingText")]
        public string? Text { get; set; }

        [field: ProtoMember(2)]
        [LegacyName("_fontHeight")]
        public double FontHeight { get; set; }

        [field: ProtoMember(3)]
        [LegacyName("_textWidth")]
        public double TextWidth { get; set; }

        [field: ProtoMember(4)]
        [LegacyName("_skewAngle")]
        public double SkewAngle { get; set; }

        [field: ProtoMember(5)]
        [LegacyName("_fontAngle")]
        public double FontAngle { get; set; }

        [field: ProtoMember(6)]
        [LegacyName("_vectorTextType")]
        public VectorTextParam.VectorType VectorTextType { get; set; }

        [field: ProtoMember(7)]
        [LegacyName("_units")]
        public CommonEnums.EMeasurementUnit Units { get; set; }

        public bool IsContinuousDrawing => VectorTextType == VectorTextParam.VectorType.Continue;

        public RemnantTextInputParam()
        {
            FontHeight = 10.0;
            FontAngle = 0.0;
            Units = Configuration.GetConfiguration().MeasurementUnit;
        }
    }
}
