using System;
using ProtoBuf;

namespace SteelsCAM.CadCam
{
    [Serializable]
    [ProtoContract]
    public class LoopSetting
    {
        [ProtoMember(1)]
        private double _radius = 5.0;

        [ProtoMember(2)]
        private bool _isArc;

        public double Radius
        {
            get
            {
                return _radius;
            }
            set
            {
                _radius = (value == 0.0) ? 5.0 : value;
            }
        }

        public bool IsArc
        {
            get
            {
                return _isArc;
            }
            set
            {
                _isArc = value;
            }
        }

        public static LoopSetting DefaultSetting()
        {
            LoopSetting loopSetting = new();
            loopSetting.IsArc = false;
            return loopSetting;
        }
    }
}
