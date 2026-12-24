using System;
using System.Collections.Generic;
using ProtoBuf;

namespace SteelsCAM.CadCam.CAM.Bevel
{
    [Serializable]
    [ProtoContract]
    internal class BevelSetting
    {
        [ProtoMember(1)]
        private double _WorkDistance = 3.0;

        [ProtoMember(2)]
        private double _CuttingAmperage;

        [ProtoMember(3)]
        private bool _HeightControl = true;

        [ProtoMember(4, OverwriteList = true)]
        private List<BevelCuttingType> mBevelCuttingSequence =
        [
            BevelCuttingType.Bottom,
            BevelCuttingType.Side,
            BevelCuttingType.Top
        ];

        public double WorkDistance
        {
            get => _WorkDistance; set => _WorkDistance = value;
        }

        public double CuttingAmperage
        {
            get => _CuttingAmperage; set => _CuttingAmperage = value;
        }

        public bool HeightControl
        {
            get => _HeightControl; set => _HeightControl = value;
        }

        public List<BevelCuttingType> BevelCuttingSequence
        {
            get => mBevelCuttingSequence; set => mBevelCuttingSequence = value;
        }

        public static BevelSetting DefaultSetting()
        {
            BevelSetting bevelSetting = new()
            {
                WorkDistance = 3.0,
                CuttingAmperage = 0.0,
                HeightControl = true
            };
            return bevelSetting;
        }
    }
}
