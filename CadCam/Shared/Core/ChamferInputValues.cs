using System;
using ProtoBuf;

namespace SteelsCAM.CadCam.Shared.Core
{
    [Serializable]
    [ProtoContract]
    internal class ChamferInputValues
    {
        [ProtoMember(1)]
        [NonZeroPositiveDoubleIndicator]
        [LocalizedDescription("Chamfer_Description")]
        [LocalizedDisplayName("First_Distance")]
        public double XDim { get; set; }

        [NonZeroPositiveDoubleIndicator]
        [ProtoMember(2)]
        [LocalizedDisplayName("Second_Distance")]
        [LocalizedDescription("Chamfer_Description")]
        public double YDim { get; set; }

        private ChamferInputValues()
        {
            XDim = 5.0;
            YDim = 5.0;
        }

        public static ChamferInputValues DefaultSetting()
        {
            return new ChamferInputValues();
        }
    }
}
