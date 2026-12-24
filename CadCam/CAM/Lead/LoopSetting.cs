using SteelsCAM.CadCam.Shared.ImportExport;
using ProtoBuf;

namespace SteelsCAM.CadCam.CAM.Lead
{
    [ProtoContract]
    internal class LoopSetting
    {
        [ProtoMember(1)]
        private double _radius = 5.0;

        public double Radius
        {
            get => _radius; set => _radius = (value == 0.0) ? 5.0 : value;
        }

        [field: ProtoMember(2)]
        [LegacyName("_isArc")]
        public bool IsArc { get; set; }

        public static LoopSetting DefaultSetting()
        {
            LoopSetting loopSetting = new()
            {
                IsArc = false
            };
            return loopSetting;
        }
    }
}
