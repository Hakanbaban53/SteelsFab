using System;
using System.Collections.Generic;
using ProtoBuf;

namespace SteelsCAM.CadCam
{
    [Serializable]
    [ProtoContract]
    public class BevelSetting
    {
        [ProtoMember(1)]
        private double _WorkDistance = 3.0;

        [ProtoMember(2)]
        private double _CuttingAmperage;

        [ProtoMember(3)]
        private bool _HeightControl = true;

        [ProtoMember(4, OverwriteList = true)]
        private List<BevelCuttingType> mBevelCuttingSequence = new()
        {
            BevelCuttingType.Bottom,
            BevelCuttingType.Side,
            BevelCuttingType.Top
        };

        public double WorkDistance
        {
            get
            {
                return _WorkDistance;
            }
            set
            {
                _WorkDistance = value;
            }
        }

        public double CuttingAmperage
        {
            get
            {
                return _CuttingAmperage;
            }
            set
            {
                _CuttingAmperage = value;
            }
        }

        public bool HeightControl
        {
            get
            {
                return _HeightControl;
            }
            set
            {
                _HeightControl = value;
            }
        }

        public List<BevelCuttingType> BevelCuttingSequence
        {
            get
            {
                return mBevelCuttingSequence;
            }
            set
            {
                mBevelCuttingSequence = value;
            }
        }

        public static BevelSetting DefaultSetting()
        {
            BevelSetting bevelSetting = new();
            bevelSetting.WorkDistance = 3.0;
            bevelSetting.CuttingAmperage = 0.0;
            bevelSetting.HeightControl = true;
            return bevelSetting;
        }
    }
}
