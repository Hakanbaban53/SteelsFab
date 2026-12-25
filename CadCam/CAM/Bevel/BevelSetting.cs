using SteelsFab.CadCam.Shared.ImportExport;
using System.Collections.Generic;
using ProtoBuf;

namespace SteelsFab.CadCam.CAM.Bevel
{
    [ProtoContract]
    internal class BevelSetting
    {
        [field: ProtoMember(1)]
        [LegacyName("_WorkDistance")]
        public double WorkDistance { get; set; } = 3.0;

        [field: ProtoMember(2)]
        [LegacyName("_CuttingAmperage")]
        public double CuttingAmperage { get; set; }

        [field: ProtoMember(3)]
        [LegacyName("_HeightControl")]
        public bool HeightControl { get; set; } = true;

        [field: ProtoMember(4, OverwriteList = true)]
        [LegacyName("mBevelCuttingSequence")]
        public List<BevelCuttingType> BevelCuttingSequence { get; set; } = [
            BevelCuttingType.Bottom,
            BevelCuttingType.Side,
            BevelCuttingType.Top
        ];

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
