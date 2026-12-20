using System;
using ProtoBuf;

namespace SteelsCAM.CadCam
{
    [Serializable]
    [ProtoContract]
    public class RoundCornerLinesInputValues
    {
        [NonZeroPositiveDoubleIndicator]
        [ProtoMember(1)]
        [LocalizedDisplayName("Radius")]
        [LocalizedDescription("Radius_RoundCorner")]
        public double Radius { get; set; }

        private RoundCornerLinesInputValues()
        {
            Radius = 5.0;
        }

        public static RoundCornerLinesInputValues DefaultSetting()
        {
            return new RoundCornerLinesInputValues();
        }
    }
}
