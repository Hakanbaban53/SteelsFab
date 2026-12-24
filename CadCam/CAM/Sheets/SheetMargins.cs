using SteelsCAM.CadCam.Shared.Core;
using System;
using ProtoBuf;

namespace SteelsCAM.CadCam.CAM.Sheets
{
    [Serializable]
    [ProtoContract]
    internal class SheetMargins
    {
        [LocalizedDescription("ENTER_TOP_MARGIN")]
        [LocalizedDisplayName("Top")]
        [ProtoMember(1)]
        [LocCategory("Margin")]
        public double Top { get; set; }

        [LocalizedDisplayName("Bottom")]
        [LocalizedDescription("ENTER_BOTTOM_MARGIN")]
        [ProtoMember(2)]
        [LocCategory("Margin")]
        public double Bottom { get; set; }

        [LocalizedDescription("ENTER_LEFT_MARGIN")]
        [ProtoMember(3)]
        [LocCategory("Margin")]
        [LocalizedDisplayName("Left")]
        public double Left { get; set; }

        [ProtoMember(4)]
        [LocCategory("Margin")]
        [LocalizedDisplayName("Right")]
        [LocalizedDescription("ENTER_RIGHT_MARGIN")]
        public double Right { get; set; }
    }
}
