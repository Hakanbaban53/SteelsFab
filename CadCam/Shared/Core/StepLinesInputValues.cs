using System;
using ProtoBuf;

namespace SteelsCAM.CadCam.Shared.Core
{
    [Serializable]
    [ProtoContract]
    internal class StepLinesInputValues
    {
        [LocalizedDisplayName("First_Distance")]
        [NonZeroPositiveDoubleIndicator]
        [ProtoMember(1)]
        [LocalizedDescription("Stepline_Description")]
        public double XDim { get; set; }

        [LocalizedDescription("Stepline_Description")]
        [NonZeroPositiveDoubleIndicator]
        [ProtoMember(2)]
        [LocalizedDisplayName("Second_Distance")]
        public double YDim { get; set; }

        private StepLinesInputValues()
        {
            XDim = 5.0;
            YDim = 5.0;
        }

        public static StepLinesInputValues DefaultSetting()
        {
            return new StepLinesInputValues();
        }
    }
}
