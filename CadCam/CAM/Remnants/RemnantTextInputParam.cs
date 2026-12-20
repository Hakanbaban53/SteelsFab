using System;
using SteelsCAM.CadCam.Command.CommandParameter;
using ProtoBuf;

namespace SteelsCAM.CadCam
{
    [Serializable]
    [ProtoContract(SkipConstructor = true)]
    public class RemnantTextInputParam
    {
        [ProtoMember(1)]
        private string _markingText;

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
        private CommonEnums.eMeasurementUnit _units;

        public string Text
        {
            get
            {
                return _markingText;
            }
            set
            {
                _markingText = value;
            }
        }

        public double FontHeight
        {
            get
            {
                return _fontHeight;
            }
            set
            {
                _fontHeight = value;
            }
        }

        public double TextWidth
        {
            get
            {
                return _textWidth;
            }
            set
            {
                _textWidth = value;
            }
        }

        public double SkewAngle
        {
            get
            {
                return _skewAngle;
            }
            set
            {
                _skewAngle = value;
            }
        }

        public double FontAngle
        {
            get
            {
                return _fontAngle;
            }
            set
            {
                _fontAngle = value;
            }
        }

        public VectorTextParam.VectorType VectorTextType
        {
            get
            {
                return _vectorTextType;
            }
            set
            {
                _vectorTextType = value;
            }
        }

        public CommonEnums.eMeasurementUnit Units
        {
            get
            {
                return _units;
            }
            set
            {
                _units = value;
            }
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
