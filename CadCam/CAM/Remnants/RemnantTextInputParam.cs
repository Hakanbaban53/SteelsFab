using SteelsCAM.CadCam.Shared.Core;
using System;
using ProtoBuf;
using SteelsCAM.CadCam.CAD.Commands;

namespace SteelsCAM.CadCam.CAM.Remnants
{
    [Serializable]
    [ProtoContract(SkipConstructor = true)]
    internal class RemnantTextInputParam
    {
        [ProtoMember(1)]
        private string? _markingText;

        [ProtoMember(2)]
        private double _fontHeight;

        [ProtoMember(3)]
        private double _textWidth;

        [ProtoMember(4)]
        private double _skewAngle;

        [ProtoMember(5)]
        private double _fontAngle;

        [ProtoMember(6)]
        private VectorTextParam.VectorType _vectorTextType;

        [ProtoMember(7)]
        private CommonEnums.EMeasurementUnit _units;

        public string? Text
        {
            get => _markingText; set => _markingText = value;
        }

        public double FontHeight
        {
            get => _fontHeight; set => _fontHeight = value;
        }

        public double TextWidth
        {
            get => _textWidth; set => _textWidth = value;
        }

        public double SkewAngle
        {
            get => _skewAngle; set => _skewAngle = value;
        }

        public double FontAngle
        {
            get => _fontAngle; set => _fontAngle = value;
        }

        public VectorTextParam.VectorType VectorTextType
        {
            get => _vectorTextType; set => _vectorTextType = value;
        }

        public CommonEnums.EMeasurementUnit Units
        {
            get => _units; set => _units = value;
        }

        public bool IsContinuousDrawing => VectorTextType == VectorTextParam.VectorType.Continue;

        public RemnantTextInputParam()
        {
            FontHeight = 10.0;
            FontAngle = 0.0;
            Units = Configuration.GetConfiguration().MeasurementUnit;
        }
    }
}
